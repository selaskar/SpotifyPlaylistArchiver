using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace SpotifyPlaylistArchiver.Repository.Entities;

[Index(nameof(ExternalId), IsUnique = true)]
internal abstract class ExternalTrackedEntity : TrackedEntity
{
    [StringLength(25)]
    public required string ExternalId { get; set; }
}