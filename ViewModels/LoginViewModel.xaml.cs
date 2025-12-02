using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;


namespace TheBattleship.ViewModels
{
    public partial class LoginViewModel : ContentPage, INotifyPropertyChanged
    {
        // Properties for binding
        public ICommand LoginCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        public string _nombreUsuario;
        public string NombreUsuario
        {
            get => _nombreUsuario;
            set
            {
                _nombreUsuario = value;
                OnPropertyChanged();
            }
        }
        public string _password;
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Constructor
        public LoginViewModel()
        {
            LoginCommand = new Command(async () => await OnLogin());
        }

        // Login logic
        private async Task OnLogin()
        {
            

            if (string.IsNullOrEmpty(NombreUsuario) || string.IsNullOrEmpty(Password))
            {
                await Application.Current.MainPage.DisplayAlert("Login Failed", "Please enter a username and password.", "OK");
                return;
            }
            
            if (NombreUsuario == "Slipknot2304" || NombreUsuario == "Fulanito1234") 
            {
                await Application.Current.MainPage.DisplayAlert("Login Successful", $"Welcome, {NombreUsuario}!", "OK");
                //await Shell.Current.GoToAsync("//MainPage");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Login Failed", "Invalid username. Please try again.", "OK");
            }

        }
    }
}
