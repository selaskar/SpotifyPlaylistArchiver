using System.ComponentModel.DataAnnotations;

namespace SpotifyPlaylistArchiver.Repository.Entities;

internal abstract class ExternalTrackedEntity : TrackedEntity
{
    [StringLength(25)]
    public required string SpotifyId { get; set; }
}