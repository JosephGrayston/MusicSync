using MusicSync.Infrastructure.Shell;

namespace MusicSync.Spotify;

public sealed partial class SpotifyLauncher(IUriOpener uriOpener) : ISpotifyLauncher
{
    public SpotifyLaunchResult Open()
    {
        if (uriOpener.TryOpen("spotify:")) return SpotifyLaunchResult.OpenedApp;
        if (uriOpener.TryOpen("https://open.spotify.com/")) return SpotifyLaunchResult.OpenedWeb;

        return SpotifyLaunchResult.Failed;
    }
}

