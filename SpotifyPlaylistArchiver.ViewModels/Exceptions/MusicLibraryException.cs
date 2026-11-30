namespace SpotifyPlaylistArchiver.ViewModels.Exceptions;

public class MusicLibraryException(string message, Exception? inner) : Exception(message, inner)
{
    public MusicLibraryException(string message) : this(message, null)
    {
    }
}
