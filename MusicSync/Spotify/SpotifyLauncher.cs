using Microsoft.Extensions.Options;
using MusicSync.Infrastructure.Shell;

namespace MusicSync.Spotify;

public sealed partial class SpotifyLauncher(IUriOpener uriOpener, IOptions<SpotifyOptions> options) : ISpotifyLauncher
{
    public SpotifyLaunchResult Open()
    {
        if (uriOpener.TryOpen(new Uri(options.Value.AppUri))) return SpotifyLaunchResult.OpenedApp;
        if (uriOpener.TryOpen(new Uri(options.Value.WebUri))) return SpotifyLaunchResult.OpenedWeb;

        return SpotifyLaunchResult.Failed;
    }
}