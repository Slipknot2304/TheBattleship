using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheBattleship.Views
{
    public partial class LobbyPage : ContentPage
    {
        public LobbyPage()
        {
            InitializeComponent();
            BindingContext = new ViewModels.LobbyViewModels();
        }
    }
}
