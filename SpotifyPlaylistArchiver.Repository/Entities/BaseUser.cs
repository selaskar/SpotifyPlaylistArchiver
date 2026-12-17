using System.ComponentModel.DataAnnotations;

namespace SpotifyPlaylistArchiver.Repository.Entities;

internal abstract class BaseUser : ExternalTrackedEntity
{
    // Should only be used for informational purposes.
    // A platform may not enforce uniqueness of this field.
    // Even if they do, they may allow re-use of old usernames.
    //
    // As long as all supported platforms have this field mandatory, it is pragmatical to keep this here.
    // If there will be an exception, it should be moved down to all the relevant platform-specific entities rather than coming up with an inter-layer.
    [StringLength(250)]
    public required string Username { get; set; }
}
