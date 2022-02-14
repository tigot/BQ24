using BQ24.ViewModels;
using System.ComponentModel;
using Xamarin.Forms;

namespace BQ24.Views
{
    public partial class ItemDetailPage : ContentPage
    {
        public ItemDetailPage()
        {
            InitializeComponent();
            BindingContext = new ItemDetailViewModel();
        }
    }
}