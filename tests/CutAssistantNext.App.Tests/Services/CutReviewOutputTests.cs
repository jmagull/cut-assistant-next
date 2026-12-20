using System.IO;
using CutAssistantNext.App.Services;
using CutAssistantNext.Core.Cutting;

namespace CutAssistantNext.App.Tests.Services;

public sealed class CutReviewOutputTests
{
    [Theory]
    [InlineData("unchanged")]
    [InlineData("changed-same-metadata")]
    [InlineData("missing")]
    [InlineData("stale")]
    [InlineData("stale-during-validation")]
    [InlineData("no-identity")]
    public async Task OnlyCurrentByteIdenticalOutputCanBeApproved(string scenario)
    {
        var root = Directory.CreateTempSubdirectory("can-review-identity-").FullName;
        var path = Path.Combine(root, "film.mp4");
        try
        {
            await File.WriteAllTextAsync(path, "original");
            var result = CutResult.Planned(path, [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))]);
            var identity = await CutReviewOutput.CaptureAsync(result, path);
            Assert.NotNull(identity);
            Assert.Null(await CutReviewOutput.CaptureAsync(result, Path.Combine(root, "other.mp4")));
            var current = scenario != "stale";
            var commits = 0;
            if (scenario == "changed-same-metadata")
            {
                var stamp = File.GetLastWriteTimeUtc(path);
                await File.WriteAllTextAsync(path, "modified");
                File.SetLastWriteTimeUtc(path, stamp);
            }
            if (scenario == "missing") File.Delete(path);
            if (scenario == "no-identity") identity = null;
            Task<bool> Approve() => CutReviewOutput.ApproveAsync(result, identity, () => current, () =>
            {
                commits++;
                return true;
            }, () =>
            {
                if (scenario == "stale-during-validation") current = false;
            });
            if (scenario is "changed-same-metadata" or "missing" or "no-identity")
                await Assert.ThrowsAnyAsync<IOException>(() => Approve());
            else
                Assert.Equal(scenario == "unchanged", await Approve());
            Assert.Equal(scenario == "unchanged" ? 1 : 0, commits);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public async Task NoIdentityIsInventedForMissingOrEmptyResult()
    {
        var root = Directory.CreateTempSubdirectory("can-review-no-identity-").FullName;
        var path = Path.Combine(root, "film.mp4");
        try
        {
            var result = CutResult.Planned(path, [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))]);
            Assert.Null(await CutReviewOutput.CaptureAsync(result, path));
            await File.WriteAllBytesAsync(path, []);
            Assert.Null(await CutReviewOutput.CaptureAsync(result, path));
        }
        finally { Directory.Delete(root, recursive: true); }
    }
}
