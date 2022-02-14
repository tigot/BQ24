using System;
using Xamarin.Forms;
using Plugin.DeviceInfo;
using System.Threading.Tasks;
using Plugin.LocalNotification;
using Plugin.LocalNotifications;

namespace BQ24.Helpers
{
    public static class LocalNotify
    {
        public static void SendNotify(string Id, string title, string description, string page)
        {
            Task.Run(async() =>
            {
                //Xam.Plugin.Notify не работае на UWP
                if (CrossDeviceInfo.Current.Platform.ToString() == "Windows")
                {
                    CrossLocalNotifications.Current.Show(title, description);
                }
                else
                {
                    var res = $"{page}?ItemId={Id}";
                    var notification = new NotificationRequest
                    {
                        NotificationId = new Random().Next(1,9999999),
                        Title = title,
                        Description = description,
                        ReturningData = res,
                        Schedule = { NotifyTime = DateTime.Now }
                    };
                    await NotificationCenter.Current.Show(notification);
                }
            });
        }
    }
}
