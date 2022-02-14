using BQ24.Services;
using Xamarin.Forms;

namespace BQ24
{
    public partial class App : Application
    {
        public static bool subscription = false;

        public App()
        {
            InitializeComponent();

            DependencyService.Register<MockDataStore>();
            MainPage = new AppShell();
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
