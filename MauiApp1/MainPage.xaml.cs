using System.Threading.Tasks;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            DisplayAlertAsync("Wiadomosc", "Zalogowano", "Ok");
        }
       private async void TextChanged(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Emaill?.Text) && !string.IsNullOrEmpty(Haslo?.Text))
            {
                LoginButton.IsVisible = true;
            }
            
        }
    }
}
