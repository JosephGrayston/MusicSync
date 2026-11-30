using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MusicSync.Infrastructure;
using MusicSync.Playlists;
using MusicSync.Spotify;

namespace MusicSync;

public static class MusicSyncHost
{
    public static IHost Build(string[] args, ApplicationPaths paths)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = args,
            ContentRootPath = AppContext.BaseDirectory
        });

        builder.ConfigureContainer(new DefaultServiceProviderFactory(
            new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true }));

        builder.Services
            .AddSingleton(paths)
             .AddMusicSyncInfrastructure()
             .AddApplicationServices()
             .AddPlaylistServices()
             .AddSpotifyServices()
             .AddMusicSyncPersistence(paths)
             .AddMusicSyncLogging(builder.Configuration, paths);

        return builder.Build();
    }
}
