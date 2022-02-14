using System;
using Plugin.DeviceInfo;
using Plugin.LocalNotification;
using Plugin.LocalNotifications;

namespace BQ24.Helpers
{
    public static class LocalNotify
    {
        public async static void SendNotify(int notificationId, string title, string description, string page)
        {
            //Xam.Plugin.Notify не работае на UWP
            if (CrossDeviceInfo.Current.Platform.ToString() == "Windows")
            {
                CrossLocalNotifications.Current.Show(title, description);
            }
            else
            {
                var notification = new NotificationRequest
                {
                    NotificationId = notificationId,
                    Title = title,
                    Description = description,
                    ReturningData = page, 
                    Schedule ={NotifyTime = DateTime.Now}
                };
                await NotificationCenter.Current.Show(notification);
            }
        }
    }
}
