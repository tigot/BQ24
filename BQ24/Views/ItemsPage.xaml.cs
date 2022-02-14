using BQ24.Models;
using Xamarin.Forms;
using BQ24.ViewModels;

namespace BQ24.Views
{
    public partial class ItemsPage : ContentPage
    {
       readonly  ItemsViewModel _viewModel;

        public ItemsPage()
        {
            InitializeComponent();

            BindingContext = _viewModel = new ItemsViewModel();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.OnAppearing();
        }

        private void ItemsListView_Scrolled(object sender, ItemsViewScrolledEventArgs e)
        {

        }

        private void Button_Clicked(object sender, System.EventArgs e)
        {
            var button =  sender as Button;
            var item = button.BindingContext as Item;
            button.Text = "ЗАВЕРШИТЬ";
            button.BackgroundColor = Color.Brown;
            _viewModel.Items.Remove(item);
        }
    }
}