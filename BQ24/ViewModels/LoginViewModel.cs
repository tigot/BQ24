using BQ24.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;

namespace BQ24.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {


        public Command LoginCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new Command(OnLoginClicked);
        }

        private async void OnLoginClicked(object obj)
        {
            if (Login == "Arman" && Password == "Arman")
            {
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                await App.Current.MainPage.DisplayAlert("Ошибка", "Неверный логин или пароль", "OK");
            }
        }

        private string password;

        public string Password { get => password; set => SetProperty(ref password, value); }

        private string login;

        public string Login { get => login; set => SetProperty(ref login, value); }
    }
}
