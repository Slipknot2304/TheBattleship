using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheBattleship
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void GetStarted(object? sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
