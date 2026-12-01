namespace SpotifyPlaylistArchiver.Repository.Entities;

internal abstract class TrackedEntity : BaseEntity
{
    public DateTimeOffset AddedAt { get; set; }

    public DateTimeOffset? RemovedAt { get; set; }
}
