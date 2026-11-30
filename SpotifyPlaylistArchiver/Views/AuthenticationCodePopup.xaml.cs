using CommunityToolkit.Maui.Views;
using SpotifyPlaylistArchiver.ViewModels;

namespace SpotifyPlaylistArchiver.Views;

public partial class AuthenticationCodePopup : Popup
{
    public AuthenticationCodePopup(AuthenticationCodeViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}