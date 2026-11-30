using System.ComponentModel.DataAnnotations;

namespace SpotifyPlaylistArchiver.Repository.Entities;

internal class User : TrackedEntity
{
    [StringLength(250)]
    public required string Username { get; set; }
}
