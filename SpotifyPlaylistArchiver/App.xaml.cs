namespace SpotifyPlaylistArchiver
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());

            if (DeviceInfo.Idiom == DeviceIdiom.Desktop)
            {
                window.Width = 500;
                window.Title = "Spotify Playlist Archiver";
            }

            return window;
        }
    }
}