namespace SpotifyPlaylistArchiver.ViewModels.Exceptions;

public class MediaLibraryException(string message, Exception? inner) : AbstractLibraryException(message, inner)
{
    public MediaLibraryException(string message) : this(message, null)
    {
    }
}
