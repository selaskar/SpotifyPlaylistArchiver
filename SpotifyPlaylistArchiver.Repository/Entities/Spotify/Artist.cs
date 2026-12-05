namespace SpotifyPlaylistArchiver.Repository.Entities.Spotify;

internal class Artist : NamedTrackedEntity
{
    public IList<AlbumArtist> Albums { get; set; } = [];
}
