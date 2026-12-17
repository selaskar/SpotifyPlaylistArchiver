using System.ComponentModel.DataAnnotations;

namespace SpotifyPlaylistArchiver.Repository.Options;

public abstract class PlatformOptions
{
    [Required]
    public required string ConnectionString { get; set; }
}