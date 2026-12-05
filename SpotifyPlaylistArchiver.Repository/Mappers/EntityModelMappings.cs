using AutoMapper;
using SpotifyPlaylistArchiver.Repository.Entities.Spotify;

namespace SpotifyPlaylistArchiver.Repository.Mappers;

//TODO: ren file
internal sealed class SpotifyEntityModelMappings : Profile
{
    public SpotifyEntityModelMappings()
    {
        CreateMap<Models.Spotify.User, User>()
            .ForMember(x => x.ExternalId, x => x.MapFrom(y => y.SpotifyId))
            .ForMember(x => x.Username, x => x.MapFrom(y => y.Username))
            .ForMember(x => x.Id, x => x.MapFrom(y => Guid.NewGuid()))
            .ForMember(x => x.AddedAt, x => x.Ignore())
            .ForMember(x => x.RemovedAt, x => x.Ignore());

        CreateMap<Models.Spotify.Playlist, Playlist>()
            .ForMember(x => x.ExternalId, x => x.MapFrom(y => y.SpotifyId))
            .ForMember(x => x.Name, x => x.MapFrom(y => y.Name))
            .ForMember(x => x.Id, x => x.MapFrom(y => Guid.NewGuid()))
            .ForMember(x => x.Owner, x => x.Ignore())
            .ForMember(x => x.OwnerId, x => x.Ignore())
            .ForMember(x => x.Tracks, x => x.Ignore())
            .ForMember(x => x.AddedAt, x => x.Ignore())
            .ForMember(x => x.RemovedAt, x => x.Ignore());

        CreateMap<Models.Spotify.Track, Track>()
            .ForMember(x => x.Name, x => x.MapFrom(y => y.Name))
            .ForMember(x => x.ExternalId, x => x.MapFrom(y => y.SpotifyId))
            .ForMember(x => x.Id, x => x.MapFrom(y => Guid.NewGuid()))
            .ForMember(x => x.Album, x => x.Ignore())
            .ForMember(x => x.AlbumId, x => x.Ignore())
            .ForMember(x => x.Artists, x => x.Ignore())
            .ForMember(x => x.AddedAt, x => x.Ignore())
            .ForMember(x => x.RemovedAt, x => x.Ignore());

        CreateMap<Models.Spotify.Album, Album>()
            .ForMember(x => x.ExternalId, x => x.MapFrom(y => y.SpotifyId))
            .ForMember(x => x.Name, x => x.MapFrom(y => y.Name))
            .ForMember(x => x.Id, x => x.MapFrom(y => Guid.NewGuid()))
            .ForMember(x => x.Artists, x => x.Ignore())
            .ForMember(x => x.AddedAt, x => x.Ignore())
            .ForMember(x => x.RemovedAt, x => x.Ignore());

        CreateMap<Models.Spotify.Artist, Artist>()
            .ForMember(x => x.ExternalId, x => x.MapFrom(y => y.SpotifyId))
            .ForMember(x => x.Name, x => x.MapFrom(y => y.Name))
            .ForMember(x => x.Id, x => x.MapFrom(y => Guid.NewGuid()))
            .ForMember(x => x.AddedAt, x => x.Ignore())
            .ForMember(x => x.RemovedAt, x => x.Ignore());
    }
}
