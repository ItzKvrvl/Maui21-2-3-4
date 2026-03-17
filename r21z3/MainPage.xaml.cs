using System.Threading.Tasks;

namespace r21z3
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if(CheckBx.IsChecked) btn.IsEnabled = true;
            else btn.IsEnabled = false;
        }

        private async void btn_Clicked(object sender, EventArgs e)
        {
            if (name.Text != "" && mail.Text != "" & gender.SelectedIndex != -1) await DisplayAlert("Rejestracja zatwierdzona", "twoje konto zostalo utoworzone pomyslnie", "ok");
            else await DisplayAlert("Rejestracja nie powiodla sie","wprowadz wszystkie wymagane dane","ok");
        }
    }
}

/* 
****************************************
nazwa funkcji: CheckBox_CheckedChanged
opis: funkcja sprawdza czy checkbox jest zaznaczony w innym wypadku uniemozliwia klikniecie przycisku
parametry: object sender, CheckedChangedEventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
****************************************
*
*****************************************
nazwa funkcji: btn_Clicked
opis: wyswietla odpowiedni alert po klikneiciu przycisku w zaleznosci czy dane w polach sa wypelnione
parametry: object sender, EventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
****************************************
*/