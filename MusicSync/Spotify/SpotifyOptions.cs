using System.ComponentModel.DataAnnotations;

namespace MusicSync.Spotify;

public sealed record SpotifyOptions
{
    public const string SectionName = "Spotify";

    [Required]
    public required string AppUri { get; init; }

    [Required]
    public required string WebUri { get; init; }
}
