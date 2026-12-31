using System.IO;
using CutAssistantNext.App.Services.Cutting;

namespace CutAssistantNext.App.Tests.Services.Cutting;

public sealed class AutoBatchFolderScanTests
{
    [Fact]
    public void ScanUsesOnlyMp4AndAviAndRealModificationTimes()
    {
        var root = Directory.CreateTempSubdirectory("can-auto-scan-");
        try
        {
            string Make(string name, DateTime date)
            {
                var path = Path.Combine(root.FullName, name);
                File.WriteAllText(path, "source");
                File.SetLastWriteTimeUtc(path, date);
                return path;
            }

            var jan = new DateTime(2026, 1, 31, 12, 0, 0, DateTimeKind.Utc);
            var feb = new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc);
            var avi = Make("Film_26.12.31.AVI", jan);
            var mp4 = Make("Film_25.01.01.Mp4", feb);
            var otherMp4 = Make("Film_27.01.01.mp4", feb.AddHours(1));
            foreach (var name in new[] { "film.mkv", "film.WEBM", "film.mov", "film.mp4.cutlist", "film.ts" })
                Make(name, feb.AddDays(1));
            var sub = Directory.CreateDirectory(Path.Combine(root.FullName, "sub"));
            File.WriteAllText(Path.Combine(sub.FullName, "nested.mp4"), "source");
            Directory.CreateDirectory(Path.Combine(root.FullName, "folder.mp4"));

            var snapshot = AutoBatchFolderScan.Read(root.FullName, CancellationToken.None);
            Assert.Null(snapshot.Error);
            Assert.Equal(new[] { otherMp4, mp4, avi }, snapshot.Files.Select(file => file.Path));
            Assert.All(snapshot.Files, file => Assert.Equal(File.GetLastWriteTimeUtc(file.Path), file.LastWriteTimeUtc));
            Assert.Equal(new[] { feb.AddHours(1), feb, jan }, snapshot.Files.Select(file => file.LastWriteTimeUtc));
        }
        finally { root.Delete(true); }
    }
}
