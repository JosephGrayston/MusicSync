using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace MusicSync.Infrastructure.Shell;

public sealed partial class ProcessUriOpener(ILogger<ProcessUriOpener> logger) : IUriOpener
{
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
