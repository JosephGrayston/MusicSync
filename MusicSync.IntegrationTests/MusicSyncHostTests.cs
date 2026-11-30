using Microsoft.Extensions.DependencyInjection;
using MusicSync.Infrastructure;
using Shouldly;

namespace MusicSync.IntegrationTests;

[TestClass]
public class MusicSyncHostTests
{
    private string TempFolder { get; set; } = null!;

    [TestInitialize]
    public void Initialize()
    {
        TempFolder = Path.Join(Path.GetTempPath(), Guid.NewGuid().ToString());
    }

    [TestMethod]
    public void HostBuildsAndResolvesApplication()
    {
        var paths = new ApplicationPaths(TempFolder);
        paths.EnsureDirectoriesCreated();

        using var host = MusicSyncHost.Build([], paths);
        using var scope = host.Services.CreateScope();

        scope.ServiceProvider.GetRequiredService<Application>().ShouldNotBeNull();
    }

    [TestCleanup]
    public void Cleanup()
    {
        Directory.Delete(TempFolder, recursive: true);
    }
}
