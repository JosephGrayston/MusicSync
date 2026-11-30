using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MusicSync.Infrastructure.Persistence;
using MusicSync.Infrastructure.Shell;
using MusicSync.Infrastructure.Terminal;
using Serilog;
using Spectre.Console;
using System.Globalization;

namespace MusicSync.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddMusicSyncInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ConsoleBanner>();
        services.AddSingleton<DateTimeFormatter>();
        services.AddSingleton<IUriOpener, ProcessUriOpener>();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(AnsiConsole.Console);

        return services;
    }

    public static IServiceCollection AddMusicSyncPersistence(this IServiceCollection services, ApplicationPaths applicationPaths) => services.AddDbContext<MusicSyncDbContext>(x => x.UseSqlite(new SqliteConnectionStringBuilder() { DataSource = applicationPaths.DatabaseFile }.ToString()));

    public static IServiceCollection AddMusicSyncLogging(this IServiceCollection services, IConfiguration configuration, ApplicationPaths applicationPaths)
    {
        services.AddSerilog((provider, loggerConfiguration) =>
        {
            loggerConfiguration
                .ReadFrom.Configuration(configuration)
                .ReadFrom.Services(provider)
                .WriteTo.File(
                    Path.Combine(applicationPaths.LogDirectory, "musicsync-.log"),
                    formatProvider: CultureInfo.InvariantCulture,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7);
        });

        return services;
    }
}
