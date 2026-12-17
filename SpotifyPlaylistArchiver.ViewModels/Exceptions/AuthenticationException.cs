using OnlineProfileArchiver.Common.Enums.Errors;
using selaskar.Abstractions.Core.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Exceptions;

public sealed class AuthenticationException(ExceptionSeverity severity, AuthenticationErrors error, string message, Exception? inner) : EnumException<AuthenticationErrors>(severity, error, message, inner)
{
    public AuthenticationException(ExceptionSeverity severity, AuthenticationErrors error, string message) : this(severity, error, message, null)
    {
    }
}
