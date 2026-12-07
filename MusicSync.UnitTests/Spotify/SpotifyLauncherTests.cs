using Microsoft.Extensions.Options;
using MusicSync.Infrastructure.Shell;
using MusicSync.Spotify;
using NSubstitute;
using Shouldly;

namespace MusicSync.UnitTests.Spotify;

[TestClass]
public sealed class SpotifyLauncherTests
{
    [TestMethod]
    public void OpenSpotifyAppReturnsOpenedAppResult()
    {
        var uriOpener = Substitute.For<IUriOpener>();
        uriOpener.TryOpen(new Uri("spotify:")).Returns(true);

        var launcher = CreateSpotifyLauncher(uriOpener);

        var result = launcher.Open();

        result.ShouldBe(SpotifyLaunchResult.OpenedApp);
    }

    [TestMethod]
    public void OpenSpotifyWebReturnsOpenedWebResult()
    {
        var uriOpener = Substitute.For<IUriOpener>();

        uriOpener.TryOpen(new Uri("spotify:")).Returns(false);
        uriOpener.TryOpen(new Uri("https://open.spotify.com/")).Returns(true);

        var launcher = CreateSpotifyLauncher(uriOpener);

        var result = launcher.Open();

        result.ShouldBe(SpotifyLaunchResult.OpenedWeb);
    }

    [TestMethod]
    public void OpenFailureReturnsFailedResult()
    {
        var uriOpener = Substitute.For<IUriOpener>();

        uriOpener.TryOpen(new Uri("spotify:")).Returns(false);
        uriOpener.TryOpen(new Uri("https://open.spotify.com/")).Returns(false);

        var launcher = CreateSpotifyLauncher(uriOpener);

        var result = launcher.Open();

        result.ShouldBe(SpotifyLaunchResult.Failed);
    }

    private static SpotifyLauncher CreateSpotifyLauncher(IUriOpener opener)
    {
        return new(opener, Options.Create(new SpotifyOptions
        {
            AppUri = "spotify:",
            WebUri = "https://open.spotify.com/"
        }));
    }
}