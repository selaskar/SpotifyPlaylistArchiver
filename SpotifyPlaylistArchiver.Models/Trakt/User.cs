namespace SpotifyPlaylistArchiver.Models.Trakt;

public class User
{
    public required string Id { get; set; }

    public required string Username { get; set; }

    public DateTimeOffset JoinedAt { get; set; }
}