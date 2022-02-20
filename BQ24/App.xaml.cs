using BQ24.Services;
using BQ24.Views;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace BQ24
{
    public partial class App : Application
    {
        public static bool subscription = false;

        public App()
        {
            InitializeComponent();
            string access_token = "";
            if (App.Current.Properties.ContainsKey("access_token"))
            {
                access_token = App.Current.Properties["access_token"].ToString();
                if (access_token == "null")
                {
                    Device.BeginInvokeOnMainThread(async () => {
                       MainPage = new LoginPage();
                    });
                }
                else
                {
                    Device.BeginInvokeOnMainThread(async () => {
                        MainPage = new AppShell();
                    });
                }
            }
            else
            {
                App.Current.Properties.Add("access_token", "null");
                App.Current.SavePropertiesAsync();
                Device.BeginInvokeOnMainThread(async () => {
                    Application.Current.MainPage = new LoginPage();
                });
            }
            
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
