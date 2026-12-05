namespace SpotifyPlaylistArchiver.Repository.Entities.Trakt;

internal abstract class MediaItem : NamedTrackedEntity
{
    public int Year { get; set; }

    public IList<AdditionalExternalIdentifier> AdditionalExternalIdentifiers { get; set; } = [];
}
