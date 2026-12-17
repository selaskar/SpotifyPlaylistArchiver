using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SpotifyPlaylistArchiver.Repository.Entities.Trakt;

[Index(nameof(MediaItemId), nameof(System), IsUnique = true)]
internal class AdditionalExternalIdentifier
{
    public Guid MediaItemId { get; set; }

    [ForeignKey(nameof(MediaItemId))]
    public MediaItem? MediaItem { get; set; }


    public ExternalSystem System { get; set; }

    [StringLength(25)]
    public required string Identifier { get; set; }
}

internal enum ExternalSystem
{
    Imdb = 0
}
