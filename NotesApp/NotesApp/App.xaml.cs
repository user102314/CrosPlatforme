namespace NotesApp
{
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; }

        public App(AppShell appShell, IServiceProvider serviceProvider) // Ajout de l'injection IServiceProvider
        {
            InitializeComponent();

            Services = serviceProvider;

            MainPage = appShell;
        }
    }
}