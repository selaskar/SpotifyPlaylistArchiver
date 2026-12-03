namespace SpotifyPlaylistArchiver.Models.Trakt;

public class TraktUser
{
    public required MediaId Id { get; set; }

    public required string Username { get; set; }
}