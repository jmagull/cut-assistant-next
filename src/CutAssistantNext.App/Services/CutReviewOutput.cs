using System.IO;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Media.Analysis;

namespace CutAssistantNext.App.Services;

// Capture at technical success, never at the time of personal approval.
internal static class CutReviewOutput
{
    internal static async Task<CutOutputIdentity?> CaptureAsync(CutResult result, string expectedPath)
    {
        if (!string.Equals(result.OutputFilePath, expectedPath, StringComparison.OrdinalIgnoreCase))
            return null;
        if (result.Timeline.Identity is { } known) return known;
        try
        {
            var identity = await CutOutputIdentityVerifier.ReadAsync(result.OutputFilePath).ConfigureAwait(false);
            return identity.Length > 0 ? identity : null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Technical success remains distinct from an unavailable personal approval.
            return null;
        }
    }

    internal static async Task<bool> ApproveAsync(CutResult result, CutOutputIdentity? identity,
        Func<bool> isCurrent, Func<bool> commit, Action? additionalVerification = null)
    {
        if (!isCurrent()) return false;
        if (identity is null)
            throw new IOException("Die Identität der geschnittenen Datei konnte nicht gesichert werden. Keine persönliche Freigabe möglich.");

        // Keep a read-only, non-delete/non-write shared handle through the UI commit.
        // The entire file is hashed off the dispatcher, even if its metadata matches.
        using var lease = await OpenVerifiedAsync(result, identity, additionalVerification);
        return isCurrent() && commit();
    }

    internal static Task<FileStream> OpenVerifiedAsync(CutResult result, CutOutputIdentity identity,
        Action? additionalVerification = null, CancellationToken token = default) =>
        Task.Run(async () =>
        {
            var stream = new FileStream(result.OutputFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            try
            {
                await CutOutputIdentityVerifier.ValidateAsync(result.OutputFilePath, identity, true, token).ConfigureAwait(false);
                additionalVerification?.Invoke();
                return stream;
            }
            catch
            {
                stream.Dispose();
                throw;
            }
        }, token);
}
