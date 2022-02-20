using BQ24.Views;
using Xamarin.Forms;
using Plugin.DeviceInfo;
using Plugin.LocalNotification;
using Plugin.LocalNotification.EventArgs;
using BQ24.Services;

namespace BQ24
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            DependencyService.Register<MockDataStore>();
            Routing.RegisterRoute("/login", typeof(LoginPage));
            Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
            Routing.RegisterRoute(nameof(NewItemPage), typeof(NewItemPage));
            if (CrossDeviceInfo.Current.Platform.ToString() != "Windows")
            {
                NotificationCenter.Current.NotificationTapped += OnLocalNotificationTapped;
            }
        }

        private async void OnLocalNotificationTapped(NotificationEventArgs e)
        {
            await Shell.Current.GoToAsync($"{e.Request.ReturningData}");
        }
    }    
}
