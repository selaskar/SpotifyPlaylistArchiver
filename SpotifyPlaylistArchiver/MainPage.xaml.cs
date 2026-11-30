using CommunityToolkit.Maui;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using SpotifyPlaylistArchiver.ViewModels;
using SpotifyPlaylistArchiver.Views;

namespace SpotifyPlaylistArchiver;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;
    private readonly AuthenticationCodeCarrier _authenticationCodeCarrier;
    private readonly IPopupService _popupService;
    private readonly ActiveDirectoryAuthenticationProvider _deviceFlowAuthenticationProvider;

    public MainPage(MainViewModel viewModel, AuthenticationCodeCarrier authenticationCodeCarrier, IPopupService popupService, ActiveDirectoryAuthenticationProvider deviceFlowAuthenticationProvider)
    {
        InitializeComponent();

        BindingContext = viewModel;
        
        _viewModel = viewModel;
        _authenticationCodeCarrier = authenticationCodeCarrier;
        _popupService = popupService;
        _deviceFlowAuthenticationProvider = deviceFlowAuthenticationProvider;

        _deviceFlowAuthenticationProvider.SetDeviceCodeFlowCallback(OnDeviceCodeFlowInitiated);
    }

    private async Task OnDeviceCodeFlowInitiated(DeviceCodeResult result)
    {
        _authenticationCodeCarrier.Code = result.UserCode;
        _authenticationCodeCarrier.Message = result.Message;
        _authenticationCodeCarrier.ExpiresAt = result.ExpiresOn;

        _viewModel.SetCooldown(DateTimeOffset.UtcNow.AddMinutes(3));

        await Dispatcher.DispatchAsync(async () =>
        {
            await _popupService.ShowPopupAsync<AuthenticationCodePopup>(Navigation);
        });
    }
}
