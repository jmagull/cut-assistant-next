using CutAssistantNext.Core.Naming;

namespace CutAssistantNext.App.State;

public sealed class CutNamingState
{
    public CutNamingState(
        string nameTemplate,
        NameTemplateContext nameContext)
        : this(
            nameTemplate,
            nameContext,
            NameTemplateRenderer.Render(
                nameTemplate,
                nameContext))
    {
    }

    private CutNamingState(
        string nameTemplate,
        NameTemplateContext nameContext,
        string suggestedMovieName,
        bool preserveSuggestedMovieName = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            nameTemplate);

        ArgumentNullException.ThrowIfNull(
            nameContext);

        ArgumentException.ThrowIfNullOrWhiteSpace(
            suggestedMovieName);

        NameTemplate =
            nameTemplate;

        NameContext =
            nameContext;

        SuggestedMovieName =
            suggestedMovieName;

        PreserveSuggestedMovieName =
            preserveSuggestedMovieName;
    }

    public string NameTemplate { get; }

    public NameTemplateContext NameContext { get; }

    public string SuggestedMovieName { get; }

    public bool PreserveSuggestedMovieName { get; }

    // The editable output text may include an MP4 extension; the cutlist suggestion is the film name.
    public string? OutputMovieName { get; init; }

    internal CutNamingState UseConfirmedMovieName(string movieName, bool preserve)
    {
        var suggestion = movieName.Trim();
        if (suggestion.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
            suggestion = suggestion[..^4].TrimEnd();
        if (suggestion.Length == 0) return UseOutputMovieName(movieName);
        return new CutNamingState(NameTemplate, NameContext, suggestion, preserve)
        {
            OutputMovieName = movieName
        };
    }

    public CutNamingState UseOutputMovieName(string outputMovieName)
    {
        return new CutNamingState(NameTemplate, NameContext, SuggestedMovieName, PreserveSuggestedMovieName)
        {
            OutputMovieName = outputMovieName
        };
    }

    public CutNamingState UseSuggestedMovieName(
        string suggestedMovieName,
        bool preserveSuggestedMovieName = false)
    {
        return new CutNamingState(
            NameTemplate,
            NameContext,
            suggestedMovieName,
            preserveSuggestedMovieName || PreserveSuggestedMovieName)
        {
            OutputMovieName = OutputMovieName
        };
    }

    public CutNamingState UseNaming(
        string nameTemplate,
        NameTemplateContext nameContext)
    {
        return new CutNamingState(
            nameTemplate,
            nameContext);
    }
}
