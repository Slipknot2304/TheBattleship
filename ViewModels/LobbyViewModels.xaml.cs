using System .Windows.Input;

namespace TheBattleship.ViewModels
{
    public partial class LobbyViewModels: ContentPage
    {
        public ICommand BattleCommand { get; }
        public ICommand VersusCommand { get; }

        public LobbyViewModels()
        {
            BattleCommand = new Command(async () => await OnBattle());
            VersusCommand = new Command(async () => await OnVersus());
        }

        private async Task OnBattle()
        {
            await Application.Current.MainPage.DisplayAlert("Battle", "You have chosen Battle mode!", "OK");
        }

        private async Task OnVersus()
        {
            await Application.Current.MainPage.DisplayAlert("Versus", "You have chosen Versus mode!", "OK");
        }
    }
}
