namespace SpotifyPlaylistArchiver.Models.Trakt;

public class ListItem
{
    public required string Id { get; init; }

    public required string ListId { get; init; }

    public required MediaId MediaItemId { get; init; }

    public DateTimeOffset AddedAt { get; init; }
}
