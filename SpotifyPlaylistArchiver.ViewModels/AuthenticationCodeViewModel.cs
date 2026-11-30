using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel.DataTransfer;

namespace SpotifyPlaylistArchiver.ViewModels;

public sealed partial class AuthenticationCodeViewModel : ObservableObject, IDisposable
{
    private readonly IClipboard _clipboard;

    public AuthenticationCodeViewModel(AuthenticationCodeCarrier authenticationCodeCarrier, IClipboard clipboard)
    {
        CodeCarrier = authenticationCodeCarrier;
        CodeCarrier.PropertyChanged += AuthenticationCodeCarrier_PropertyChanged;

        _clipboard = clipboard;
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CopyToClipboardCommand))]
    [NotifyPropertyChangedFor(nameof(LocalExpiresAt))]
    public partial AuthenticationCodeCarrier CodeCarrier { get; set; }

    private void AuthenticationCodeCarrier_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not AuthenticationCodeCarrier)
            return;

        if (e.PropertyName == nameof(CodeCarrier.Code))
            CopyToClipboardCommand.NotifyCanExecuteChanged();

        if (e.PropertyName == nameof(CodeCarrier.ExpiresAt))
            OnPropertyChanged(nameof(LocalExpiresAt));
    }

    public DateTimeOffset? LocalExpiresAt => CodeCarrier.ExpiresAt?.ToLocalTime();

    private bool CanCopyToClipboard() => !string.IsNullOrWhiteSpace(CodeCarrier.Code);

    [RelayCommand(CanExecute = nameof(CanCopyToClipboard))]
    private async Task CopyToClipboard()
    {
        await _clipboard.SetTextAsync(CodeCarrier.Code);
    }


    public void Dispose()
    {
        CodeCarrier?.PropertyChanged -= AuthenticationCodeCarrier_PropertyChanged;
    }
}

public partial class AuthenticationCodeCarrier : ObservableObject
{
    [ObservableProperty]
    public partial string? Code { get; set; }

    [ObservableProperty]
    public partial string? Message { get; set; }

    [ObservableProperty]
    public partial DateTimeOffset? ExpiresAt { get; set; }
}