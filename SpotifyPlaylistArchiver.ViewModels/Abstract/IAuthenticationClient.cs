using Duende.IdentityModel.OidcClient;
using OnlineProfileArchiver.Common.Enums;
using OnlineProfileArchiver.Common.Enums.Errors;
using selaskar.Abstractions.Core.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Abstract;

public interface IAuthenticationClient
{
    /// <exception cref="AuthenticationErrors" />
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException" />
    Task<Result?> AcquireToken(string cacheFilePath, SupportedPlatforms platform, CancellationToken cancellationToken);
}
