namespace SpotifyPlaylistArchiver.ViewModels.Exceptions;

public class MusicLibraryException(string message, Exception? inner) : AbstractLibraryException(message, inner)
{
    public MusicLibraryException(string message) : this(message, null)
    {
    }
}
