using System.ComponentModel.DataAnnotations;

namespace SpotifyPlaylistArchiver.Repository.Entities;

internal abstract class NamedTrackedEntity : ExternalTrackedEntity
{
    [StringLength(250)]
    public required string Name { get; set; }
}