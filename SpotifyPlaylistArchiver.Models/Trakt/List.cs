namespace SpotifyPlaylistArchiver.Models.Trakt;

public class List
{
    public required string Id { get; init; }

    public required string OwnerId { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public required ListItem[] Items { get; set; }
}
