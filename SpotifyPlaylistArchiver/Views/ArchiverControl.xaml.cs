namespace SpotifyPlaylistArchiver.Views;

public partial class ArchiverControl :ContentView
{
	public ArchiverControl()
	{
		InitializeComponent();
    }

    public static readonly BindableProperty TitleTextProperty =
            BindableProperty.Create(nameof(TitleText), typeof(string), typeof(ArchiverControl), null);

    public required string TitleText
    {
        get => (string)GetValue(TitleTextProperty); 
        set => SetValue(TitleTextProperty, value);
    }
}