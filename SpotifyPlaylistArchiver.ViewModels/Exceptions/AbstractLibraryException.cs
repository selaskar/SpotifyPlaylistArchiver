namespace SpotifyPlaylistArchiver.ViewModels.Exceptions;

//TODO: enum exception
public class AbstractLibraryException(string message, Exception? inner) : Exception(message, inner)
{
    public AbstractLibraryException(string message) : this(message, null)
    {
    }
}
