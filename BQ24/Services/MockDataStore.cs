using System;
using BQ24.Views;
using BQ24.Models;
using System.Linq;
using BQ24.Helpers;
using Xamarin.Forms;
using System.Threading.Tasks;
using Firebase.Database.Query;
using System.Collections.Generic;

namespace BQ24.Services
{
    public class MockDataStore : IDataStore<Item>
    {
        string user = "Arman";
        string location = "Dom";
        string Date = DateTime.Now.ToString("dd:MM:yyyy");

        readonly List<Item> items;

        public MockDataStore()
        {
            Device.BeginInvokeOnMainThread(() => {
                FireBaseDB.FbConnect
                .Child(user)
                .Child(location)
                .Child(Date)
                .AsObservable<Item>()
                .Subscribe(async (dbevent) => {
                    if (dbevent.Object != null)
                    {
                        if (dbevent.EventType == Firebase.Database.Streaming.FirebaseEventType.InsertOrUpdate)
                        {
                            MessagingCenter.Send<Item>(dbevent.Object, "SubscribeItem");
                        }
                    //var res = Items.FirstOrDefault(x => x?.Id == dbevent.Object.Id);
                    //if (res != null)
                    //{
                    //    if (dbevent.Object.Id != res.Id)
                    //    {
                    //        if (dbevent.EventType == Firebase.Database.Streaming.FirebaseEventType.Delete)
                    //        {
                    //            Items.Remove(res);
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    if (dbevent.EventType == Firebase.Database.Streaming.FirebaseEventType.InsertOrUpdate)
                    //    {
                    //        Items.Add(dbevent.Object);
                    //        LocalNotify.SendNotify(dbevent.Object.Id, dbevent.Object.Text, dbevent.Object.Description, nameof(ItemDetailPage));
                    //    }
                    //}
                    //Items.Add(dbevent.Object);
                    //if (res != null)
                    //{
                    //    Items.Remove(res);
                    //    res.Text = dbevent.Object.Text;
                    //    res.Description = dbevent.Object.Description;
                    //    Items.Add(res);
                    //    LocalNotify.SendNotify(1, dbevent.Object.Text, dbevent.Object.Description, nameof(ItemDetailPage));
                    //}
                    //else
                    //{
                    //    Items.Add(dbevent.Object);
                    //    LocalNotify.SendNotify(1, dbevent.Object.Text, dbevent.Object.Description, nameof(ItemDetailPage));
                    //}
                }
                });

            });
        }

        public async Task<bool> AddItemAsync(Item item)
        {
            await FireBaseDB.FbConnect.Child(user).Child(location).Child(Date).PostAsync(item);
            return await Task.FromResult(true);
        }

        public async Task<bool> UpdateItemAsync(Item item)
        {
            var oldItem = items.Where((Item arg) => arg.Id == item.Id).FirstOrDefault();
            items.Remove(oldItem);
            items.Add(item);

            return await Task.FromResult(true);
        }

        public async Task<bool> DeleteItemAsync(string id)
        {
            var oldItem = items.Where((Item arg) => arg.Id == id).FirstOrDefault();
            items.Remove(oldItem);

            return await Task.FromResult(true);
        }

        public async Task<Item> GetItemAsync(string id)
        {
            return await Task.FromResult(GetItemsAsync().Result.FirstOrDefault(s => s.Id == id));
        }

        public async Task<IEnumerable<Item>> GetItemsAsync(bool forceRefresh = false)
        {
            try
            {
                var result = FireBaseDB.FbConnect.Child(user).Child(location).Child(Date).OnceAsync<Item>().Result.Select(x => x.Object).ToList();
                return await Task.FromResult(result);

            }
            catch (Exception ex)
            {

            }
            return null;
        }
    }
}