using System.ComponentModel.DataAnnotations;

namespace SpotifyPlaylistArchiver.Repository.Entities.Spotify;

internal class User : ExternalTrackedEntity
{
    [StringLength(250)]
    public required string Username { get; set; }
}
