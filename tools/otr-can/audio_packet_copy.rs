// SPDX-FileCopyrightText: 2026 Cut Assistant Next contributors
// SPDX-License-Identifier: MPL-2.0

//! Audio packet-copy mode for the common, frame-accurate CAN motor.
use super::{Metadata, compare_stream, gcd, probe, run, timescale};
use crate::cutting::interval::{Boundary, Frame, Interval};
use anyhow::{Context, ensure};
use serde_json::Value;
use std::{ffi::OsString, fs, path::Path};

#[derive(Clone, Copy, Debug)]
struct Keep {
    start_us: i64,
    end_us: i64,
    shift_us: i64,
}

#[derive(Clone, Copy, Debug)]
struct Clock {
    num: i64,
    den: i64,
}

impl Clock {
    fn read(stream: &Value) -> anyhow::Result<Self> {
        let (num, den) = stream["time_base"]
            .as_str()
            .and_then(|value| value.split_once('/'))
            .context("Missing MP4 stream time base")?;
        let clock = Self {
            num: num.parse()?,
            den: den.parse()?,
        };
        ensure!(clock.num > 0 && clock.den > 0, "Invalid stream time base");
        Ok(clock)
    }

    fn boundary(self, micros: i64) -> i128 {
        let n = i128::from(micros) * i128::from(self.den);
        let d = i128::from(self.num) * 1_000_000;
        -(-n).div_euclid(d)
    }

    fn seconds(self, ticks: i64) -> f64 {
        ticks as f64 * self.num as f64 / self.den as f64
    }
}

fn seconds(micros: i64) -> String {
    format!("{:.6}", micros as f64 / 1_000_000.0)
}

fn filter(keeps: &[Keep]) -> String {
    // Both filters use the time base of the packets at their input. FFmpeg may
    // rescale them from the container time base before applying a bitstream filter.
    let condition = |pts: &str, tb: &str, keep: &Keep| {
        format!(
            "gte({pts},ceil({}/{tb}-1e-7))*lt({pts},ceil({}/{tb}-1e-7))",
            seconds(keep.start_us),
            seconds(keep.end_us)
        )
    };
    let select = keeps
        .iter()
        .map(|keep| condition("pts", "tb", keep))
        .collect::<Vec<_>>()
        .join("+");
    let shift = keeps
        .iter()
        .map(|keep| {
            format!(
                "{}*round({}/TB)",
                condition("PTS", "TB", keep),
                seconds(keep.shift_us)
            )
        })
        .collect::<Vec<_>>()
        .join("+");
    format!("noise=amount=0:drop='not({select})',setts=pts='PTS+({shift})':dts='DTS+({shift})'")
}

fn packets(metadata: &Metadata, file: &Path) -> anyhow::Result<Value> {
    probe(
        metadata,
        file,
        &[
            "-select_streams".into(),
            "a".into(),
            "-show_packets".into(),
            "-show_entries".into(),
            "packet=stream_index,pts,dts,data_hash".into(),
            "-show_data_hash".into(),
            "SHA256".into(),
        ],
    )
}

fn timestamp(packet: &Value, field: &str) -> anyhow::Result<i64> {
    packet[field]
        .as_i64()
        .with_context(|| format!("Audio packet has no valid {field}"))
}

fn verify_audio(
    source_track: &Value,
    output_track: &Value,
    source_packets: &[Value],
    output_packets: &[Value],
    keeps: &[Keep],
) -> anyhow::Result<usize> {
    for field in [
        "codec_name",
        "profile",
        "sample_rate",
        "channels",
        "channel_layout",
        "disposition",
    ] {
        ensure!(
            source_track[field] == output_track[field],
            "Audio {field} changed during mux"
        );
    }
    for field in ["language", "title"] {
        let original = source_track["tags"][field].as_str();
        let final_value = output_track["tags"][field].as_str();
        ensure!(
            original == final_value
                || field == "language" && original.is_none() && final_value == Some("und"),
            "Audio {field} changed during mux"
        );
    }
    let source_clock = Clock::read(source_track)?;
    let output_clock = Clock::read(output_track)?;
    let ranges = keeps
        .iter()
        .map(|keep| {
            (
                source_clock.boundary(keep.start_us),
                source_clock.boundary(keep.end_us),
                keep.shift_us,
            )
        })
        .collect::<Vec<_>>();
    let mut output = output_packets
        .iter()
        .filter(|packet| packet["stream_index"] == output_track["index"]);
    let mut count = 0;
    let mut previous_dts = None;
    let mut range_index = 0;
    for original in source_packets
        .iter()
        .filter(|packet| packet["stream_index"] == source_track["index"])
    {
        let pts = i128::from(timestamp(original, "pts")?);
        while ranges
            .get(range_index)
            .is_some_and(|(_, end, _)| pts >= *end)
        {
            range_index += 1;
        }
        let Some((start, _, shift)) = ranges.get(range_index) else {
            break;
        };
        if pts < *start {
            continue;
        }
        let actual = output.next().context("An expected audio packet was lost")?;
        let hash = original["data_hash"]
            .as_str()
            .context("Audio packet hash unavailable")?;
        ensure!(actual["data_hash"] == hash, "Audio payload bytes changed");
        for field in ["pts", "dts"] {
            let expected =
                source_clock.seconds(timestamp(original, field)?) + *shift as f64 / 1_000_000.0;
            let actual_time = output_clock.seconds(timestamp(actual, field)?);
            // Independent one-clock-tick rounding for stream rescale and cut rebase.
            // This verifies the mux clock, with no tolerance on source audio gaps.
            let tick = output_clock.seconds(1).max(source_clock.seconds(1));
            ensure!(
                (expected - actual_time).abs() <= tick,
                "Audio {field} was not preserved on the output timeline: {actual_time:.9} instead of {expected:.9}"
            );
        }
        let dts = timestamp(actual, "dts")?;
        ensure!(
            previous_dts.is_none_or(|last| dts > last),
            "Non-monotonic output audio DTS"
        );
        previous_dts = Some(dts);
        count += 1;
    }
    ensure!(
        count > 0,
        "A selected audio track has no packets in the retained intervals"
    );
    ensure!(
        output.next().is_none(),
        "Unexpected or duplicated output audio packet"
    );
    Ok(count)
}

pub(super) fn mux<B: Boundary>(
    input: &Path,
    video: &Path,
    output: &Path,
    work: &Path,
    intervals: std::slice::Iter<'_, Interval<B>>,
    metadata: &Metadata,
) -> anyhow::Result<()> {
    let before = probe(
        metadata,
        input,
        &["-select_streams".into(), "a".into(), "-show_streams".into()],
    )?;
    let audio = before["streams"]
        .as_array()
        .context("Missing audio stream table")?;
    if audio.is_empty() {
        fs::rename(video, output)?;
        return Ok(());
    }
    let mut kept_us = 0;
    let mut keeps = Vec::new();
    for interval in intervals {
        let frames: Interval<Frame> = interval.to_frames(metadata)?;
        let times = frames.to_times(metadata)?;
        let start = (f64::from(times.from()) * 1_000_000.0).round() as i64;
        let end = (f64::from(times.to()) * 1_000_000.0).round() as i64;
        ensure!(end > start, "Keep range contains no video frames");
        keeps.push(Keep {
            start_us: start,
            end_us: end,
            shift_us: kept_us - start,
        });
        kept_us += end - start;
    }
    let plan = work.join("audio-packet-copy.bsf");
    fs::write(&plan, filter(&keeps))?;
    let video_info = probe(metadata, video, &["-show_streams".into()])?;
    let clock = Clock::read(&video_info["streams"][0])?;
    ensure!(clock.num == 1, "Unsupported MP4 video clock");
    let audio_scale = timescale(audio)?;
    let video_scale = clock.den as u64;
    let movie_scale = audio_scale * (video_scale / gcd(audio_scale, video_scale));
    ensure!(
        movie_scale <= i32::MAX as u64,
        "MP4 movie time base cannot represent all tracks"
    );
    let mut args: Vec<OsString> = vec![
        "-v".into(),
        "error".into(),
        "-xerror".into(),
        "-n".into(),
        "-copyts".into(),
        "-i".into(),
        video.into(),
        "-i".into(),
        input.into(),
        "-map".into(),
        "0:v:0".into(),
        "-map".into(),
        "1:a".into(),
        "-map_metadata".into(),
        "1".into(),
        "-map_chapters".into(),
        "-1".into(),
        "-c".into(),
        "copy".into(),
        "-/bsf:a".into(),
        plan.into(),
        "-avoid_negative_ts".into(),
        "disabled".into(),
        "-use_editlist".into(),
        "1".into(),
        "-movie_timescale".into(),
        movie_scale.to_string().into(),
        "-video_track_timescale".into(),
        clock.den.to_string().into(),
    ];
    for (index, track) in audio.iter().enumerate() {
        let flags = track["disposition"]
            .as_object()
            .context("Missing audio disposition")?
            .iter()
            .filter(|(_, value)| value.as_u64().unwrap_or(0) != 0)
            .map(|(name, _)| name.as_str())
            .collect::<Vec<_>>()
            .join("+");
        args.extend([
            format!("-disposition:a:{index}").into(),
            if flags.is_empty() {
                "0".into()
            } else {
                flags.into()
            },
        ]);
    }
    args.push(output.into());
    log::info!("Stage 2/3: muxing unchanged audio packets in otr-can Light");
    run(metadata, args)?;
    log::info!("Stage 3/3: verifying packet payloads, tracks and output timestamps");
    let after = probe(metadata, output, &["-show_streams".into()])?;
    let tracks = after["streams"]
        .as_array()
        .context("Missing output streams")?;
    ensure!(tracks.len() == audio.len() + 1, "MP4 stream count changed");
    for field in [
        "codec_name",
        "width",
        "height",
        "time_base",
        "start_pts",
        "duration_ts",
        "nb_frames",
    ] {
        ensure!(
            video_info["streams"][0][field] == tracks[0][field],
            "Video {field} changed during mux"
        );
    }
    compare_stream(metadata, video, output, "v:0")?;
    let original_packets = packets(metadata, input)?;
    let result_packets = packets(metadata, output)?;
    let original = original_packets["packets"]
        .as_array()
        .context("Missing input audio packets")?;
    let result = result_packets["packets"]
        .as_array()
        .context("Missing output audio packets")?;
    for (index, (before, after)) in audio.iter().zip(&tracks[1..]).enumerate() {
        let count = verify_audio(before, after, original, result, &keeps)
            .with_context(|| format!("otr-can Light audio track {}", index + 1))?;
        log::info!(
            "Verified {count} byte-identical audio packets for track {}",
            index + 1
        );
    }
    Ok(())
}

#[cfg(test)]
mod tests {
    use super::*;
    use serde_json::json;

    fn track(index: u32, clock: &str) -> Value {
        json!({"index":index,"time_base":clock,"codec_name":"aac","sample_rate":"48000",
            "channels":2,"tags":{"language":"deu"}})
    }

    fn packet(index: u32, time: i64, hash: &str) -> Value {
        json!({"stream_index":index,"pts":time,"dts":time,"data_hash":hash})
    }

    #[test]
    fn rebase_short_intervals_with_independent_clocks_and_late_track_start() {
        let keeps = [
            Keep {
                start_us: 0,
                end_us: 20_000,
                shift_us: 0,
            },
            Keep {
                start_us: 100_000,
                end_us: 120_000,
                shift_us: -80_000,
            },
        ];
        let original = [
            packet(2, 900, "a"),
            packet(2, 1800, "excluded-end"),
            packet(2, 8999, "excluded-before"),
            packet(2, 9000, "b"),
        ];
        let output = [packet(1, 480, "a"), packet(1, 960, "b")];
        assert_eq!(
            verify_audio(
                &track(2, "1/90000"),
                &track(1, "1/48000"),
                &original,
                &output,
                &keeps
            )
            .unwrap(),
            2
        );
        let modified = [packet(1, 480, "a"), packet(1, 960, "changed")];
        assert!(
            verify_audio(
                &track(2, "1/90000"),
                &track(1, "1/48000"),
                &original,
                &modified,
                &keeps
            )
            .is_err()
        );
        assert!(
            verify_audio(
                &track(2, "1/90000"),
                &track(1, "1/48000"),
                &original,
                &output[..1],
                &keeps
            )
            .is_err()
        );
    }

    #[test]
    fn many_intervals_do_not_require_a_long_windows_command_line() {
        let keeps = (0..400)
            .map(|i| Keep {
                start_us: i * 40_000,
                end_us: i * 40_000 + 20_000,
                shift_us: -i * 20_000,
            })
            .collect::<Vec<_>>();
        let plan = filter(&keeps);
        assert!(plan.len() > 32767);
        assert!(plan.starts_with("noise=amount=0:drop="));
        assert!(plan.contains("setts=pts="));
    }
}
