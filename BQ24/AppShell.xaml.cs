using BQ24.Views;
using Xamarin.Forms;
using Plugin.DeviceInfo;
using Plugin.LocalNotification;
using Plugin.LocalNotification.EventArgs;

namespace BQ24
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
            Routing.RegisterRoute(nameof(NewItemPage), typeof(NewItemPage));
            if (CrossDeviceInfo.Current.Platform.ToString() != "Windows")
            {
                NotificationCenter.Current.NotificationTapped += OnLocalNotificationTapped;
            }
        }

        private async void OnLocalNotificationTapped(NotificationEventArgs e)
        {
            await Shell.Current.GoToAsync($"{e.Request.ReturningData}?ItemId={e.Request.NotificationId}");
        }
    }    
}
