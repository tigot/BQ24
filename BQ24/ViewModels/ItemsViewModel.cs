using System;
using BQ24.Views;
using BQ24.Models;
using System.Linq;
using BQ24.Helpers;
using Xamarin.Forms;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace BQ24.ViewModels
{
    public class ItemsViewModel : BaseViewModel
    {

        string user = "Arman";
        string location = "Dom";
        string date = DateTime.Now.ToString("dd:MM:yyyy");


        private Item _selectedItem;

        public ObservableCollection<Item> Items { get; }
        public Command LoadItemsCommand { get; }
        public Command AddItemCommand { get; }
        public Command<Item> ItemTapped { get; }

        public ItemsViewModel()
        {
            Title = "ЗАЯВКИ";
            Items = new ObservableCollection<Item>();
            LoadItemsCommand = new Command(async () => ExecuteLoadItemsCommand());

            ItemTapped = new Command<Item>(OnItemSelected);

            AddItemCommand = new Command(OnAddItem);
            Items.Reverse();
        }

        private void PerformGetFB()
        {

            MessagingCenter.Subscribe<Item>(this, "SubscribeItem", (item) =>
            {
                IsBusy = true;
                Device.BeginInvokeOnMainThread(async () => {
                    string id = Items.FirstOrDefault(x => x.Id == item.Id)?.Id;
                    if (item.Id != id)
                    {
                        Items.Add(item);
                       LocalNotify.SendNotify(item.Id, item.Text, item.Description, nameof(ItemDetailPage));
                    }                    
                });
                IsBusy = false;

            });

        }

        void ExecuteLoadItemsCommand()
        {
            IsBusy = true;

            Device.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    Items.Clear();
                    var items = await DataStore.GetItemsAsync(true);
                    if (items != null)
                    {
                        foreach (var item in items)
                        {
                            Items.Add(item);
                        }
                    }


                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                }
                finally
                {
                    IsBusy = false;
                    if (App.subscription == false)
                    {
                        PerformGetFB();
                        App.subscription = true;
                    }
                }
            });
            IsBusy = false;
        }

        public void OnAppearing()
        {
            IsBusy = true;
            SelectedItem = null;
        }

        public Item SelectedItem
        {
            get => _selectedItem;
            set
            {
                SetProperty(ref _selectedItem, value);
                OnItemSelected(value);
            }
        }

        private async void OnAddItem(object obj)
        {
            await Shell.Current.GoToAsync(nameof(NewItemPage));
        }

        async void OnItemSelected(Item item)
        {
            if (item == null)
                return;
            // LocalNotify.SendNotify(item.Id, item.Text,  item.Description, nameof(ItemDetailPage));
            // This will push the ItemDetailPage onto the navigation stack
            await Shell.Current.GoToAsync($"{nameof(ItemDetailPage)}?{nameof(ItemDetailViewModel.ItemId)}={item.Id}");
        }
    }
}