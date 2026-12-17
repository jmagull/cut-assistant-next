using System.Linq;
using System.Reflection;

namespace CutAssistantNext.App;

public static class ApplicationVersion
{
    private static readonly Version FileVersion = new(
        typeof(ApplicationVersion).Assembly
            .GetCustomAttribute<AssemblyFileVersionAttribute>()!.Version);

    private static readonly string? Candidate =
        typeof(ApplicationVersion).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "CanCandidate")
            ?.Value;

    public static string NumericVersion => FileVersion.ToString(3);
    public static string TechnicalVersion => FileVersion.ToString(4);
    public static string BuildLabel => FormatBuildLabel(FileVersion);
    internal static string FormatBuildLabel(Version fileVersion) => $"Build {fileVersion.Revision}";
    internal static string? CandidateName => Candidate;

    public static string DisplayName =>
        $"Cut Assistant Next · {FileVersion.ToString(FileVersion.Build == 0 ? 2 : 3)}" +
        (string.IsNullOrWhiteSpace(Candidate)
            ? string.Empty
            : $" · {Candidate}");
}
