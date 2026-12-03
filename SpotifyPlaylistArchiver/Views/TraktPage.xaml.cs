using SpotifyPlaylistArchiver.ViewModels;

namespace SpotifyPlaylistArchiver.Views;

public partial class TraktPage : ContentPage
{
	public TraktPage(TraktViewModel viewModel)
	{
		InitializeComponent();

		BindingContext = viewModel;
	}
}