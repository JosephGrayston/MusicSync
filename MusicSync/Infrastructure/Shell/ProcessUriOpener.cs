using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace MusicSync.Infrastructure.Shell;

public sealed partial class ProcessUriOpener(ILogger<ProcessUriOpener> logger) : IUriOpener
{
    private static readonly string[] _allowedSchemes = ["spotify", "https"];


    // This method will only support Windows, as it uses Process.Start with UseShellExecute = true to open the URI in the default application
    // To be fair while .NET is cross-platform, I have no intention of supporting other platforms, as this is a Windows-only application - see Readme for more information.
    public bool TryOpen(Uri target)
    {
        if (!_allowedSchemes.Contains(target.Scheme))
        {
            return false;
        }

        try
        {
            using var _ = Process.Start(new ProcessStartInfo(target.AbsoluteUri) { UseShellExecute = true });
            return true;
        }
        catch (Exception ex)
        {
            OpenFailedWarning(logger, ex, target.AbsoluteUri);
            return false;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Failed to open: {Target}")]
    private static partial void OpenFailedWarning(ILogger logger, Exception ex, string target);
}