using System.Runtime.CompilerServices;
using System.Text;
using Duende.IdentityModel.OidcClient;
using OnlineProfileArchiver.Common.Enums;
using OnlineProfileArchiver.Common.Enums.Errors;
using selaskar.Abstractions.Core.Exceptions;
using selaskar.Abstractions.Core.Extensions;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;
using SpotifyPlaylistArchiver.ViewModels.Resources;

namespace SpotifyPlaylistArchiver.ViewModels.Services;

internal sealed class AuthenticationClient(OidcClient client) : IAuthenticationClient
{
    private static readonly CompositeFormat InteractiveAuthenticationFailed = CompositeFormat.Parse(MessageStrings.InteractiveAuthenticationFailed);
    private static readonly CompositeFormat SilentAuthenticationFailed = CompositeFormat.Parse(MessageStrings.SilentAuthenticationFailed);
    private static readonly CompositeFormat AuthenticationFaulted = CompositeFormat.Parse(MessageStrings.AuthenticationFaulted);


    /// <inheritdoc/>
    public async Task<Result?> AcquireToken(string cacheFilePath, SupportedPlatforms platform, CancellationToken cancellationToken)
    {
        bool isFreshAttempt = !File.Exists(cacheFilePath);

        try
        {
            Result result;
            if (isFreshAttempt)
                result = await client.LoginAsync(cancellationToken: cancellationToken);
            else
            {
                string refresh = await File.ReadAllTextAsync(cacheFilePath, cancellationToken);
                result = await client.RefreshTokenAsync(refresh, cancellationToken: cancellationToken);
            }

            if (!result.IsError)
                return result;

            string authError = result.Error;

            if (!string.IsNullOrWhiteSpace(result.ErrorDescription))
                authError += $" - {result.ErrorDescription}";

            File.Delete(cacheFilePath);

            if (isFreshAttempt)
                throw new AuthenticationException(ExceptionSeverity.Information, AuthenticationErrors.InteractiveAuthenticationFailed, InteractiveAuthenticationFailed.FormatMessage(authError));
            else
                throw new AuthenticationException(ExceptionSeverity.Information, AuthenticationErrors.SilentAuthenticationFailed, SilentAuthenticationFailed.FormatMessage(authError));
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not AuthenticationException)
        {
            throw new BoundedException(AuthenticationFaulted.FormatMessage(platform), ex);
        }
    }
}
