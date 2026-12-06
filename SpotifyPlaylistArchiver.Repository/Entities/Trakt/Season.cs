using System.ComponentModel.DataAnnotations.Schema;

namespace SpotifyPlaylistArchiver.Repository.Entities.Trakt;


internal class Season : MediaItem
{
    public Guid TvShowId { get; set; }

    [ForeignKey(nameof(TvShowId))]
    public TvShow? TvShow { get; set; }

    //TODO: season number, non-negative
}
