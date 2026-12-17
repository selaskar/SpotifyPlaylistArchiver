using AutoMapper;
using Microsoft.EntityFrameworkCore;
using selaskar.Abstractions.Core.Exceptions;
using SpotifyPlaylistArchiver.Repository.Abstract;
using SpotifyPlaylistArchiver.Repository.DbContexts;
using SpotifyPlaylistArchiver.Repository.Entities.Trakt;
using SpotifyPlaylistArchiver.Repository.Exceptions;

namespace SpotifyPlaylistArchiver.Repository;

internal sealed class TraktCatalogRepository(TraktCatalogDbContext dbContext, IMapper mapper) : ITraktCatalogRepository
{
    /// <inheritdoc/>
    public async Task<Guid> SaveUser(Models.Trakt.User user, CancellationToken cancellationToken)
    {
        User userEntity = await AddOrUpdateUser(user, cancellationToken);
        return userEntity.Id;
    }

    /// <inheritdoc/>
    public async Task SaveMetadata(Models.Trakt.MediaMetadata metadata, CancellationToken cancellationToken)
    {

    }

    /// <inheritdoc/>
    public async Task SaveCatalog(Models.Trakt.MediaCatalog catalog, CancellationToken cancellationToken)
    {

    }

    //TODO: exceptions.
    private async Task<User> AddOrUpdateUser(Models.Trakt.User user, CancellationToken cancellationToken)
    {
        try
        {
            User? userEntity = await dbContext.Users.SingleOrDefaultAsync(u => u.ExternalId == user.Id, cancellationToken);

            if (userEntity != null)
            {
                userEntity.Username = user.Username;
                userEntity.RemovedAt = null;
            }
            else
            {
                userEntity = mapper.Map<User>(user);
                userEntity.AddedAt = DateTimeOffset.UtcNow;

                await dbContext.Users.AddAsync(userEntity, cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return userEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new BoundedException($"Failed to add/update user ({user.Id}, {user.Username}).", ex);
        }
    }
}