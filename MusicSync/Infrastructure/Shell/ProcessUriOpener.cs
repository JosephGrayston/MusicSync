using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace MusicSync.Infrastructure.Shell;

public sealed partial class ProcessUriOpener(ILogger<ProcessUriOpener> logger) : IUriOpener
{
    // This method will only support Windows, as it uses Process.Start with UseShellExecute = true to open the URI in the default application
    // To be fair while .NET is cross-platform, I have no intention of supporting other platforms, as this is a Windows-only application - see Readme for more information.
    public bool TryOpen(string target)
    {
        try
        {
            using var _ = Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            return true;
        }
        catch (Exception ex)
        {
            OpenFaliedWarning(logger, ex, target);
            return false;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Failed to open: {Target}")]
    private static partial void OpenFaliedWarning(ILogger logger, Exception ex, string target);
}
