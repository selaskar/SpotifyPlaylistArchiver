using System.ComponentModel.DataAnnotations;

namespace SpotifyPlaylistArchiver.Repository.Entities;

internal abstract class ExternalTrackedEntity : TrackedEntity
{
    //TODO: ren
    [StringLength(25)]
    public required string SpotifyId { get; set; }
}