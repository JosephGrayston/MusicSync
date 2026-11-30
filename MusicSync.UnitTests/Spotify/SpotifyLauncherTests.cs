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
        uriOpener.TryOpen("spotify:").Returns(true);

        var launcher = new SpotifyLauncher(uriOpener);

        var result = launcher.Open();

        result.ShouldBe(SpotifyLaunchResult.OpenedApp);
    }

    [TestMethod]
    public void OpenSpotifyWebpReturnsOpenedWebResult()
    {
        var uriOpener = Substitute.For<IUriOpener>();

        uriOpener.TryOpen("spotify:").Returns(false);
        uriOpener.TryOpen("https://open.spotify.com/").Returns(true);

        var launcher = new SpotifyLauncher(uriOpener);

        var result = launcher.Open();

        result.ShouldBe(SpotifyLaunchResult.OpenedWeb);
    }

    [TestMethod]
    public void OpenFailureReturnsFailedResult()
    {
        var uriOpener = Substitute.For<IUriOpener>();

        uriOpener.TryOpen("spotify:").Returns(false);
        uriOpener.TryOpen("https://open.spotify.com/").Returns(false);

        var launcher = new SpotifyLauncher(uriOpener);

        var result = launcher.Open();

        result.ShouldBe(SpotifyLaunchResult.Failed);
    }
}

