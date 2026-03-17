using System.Threading.Tasks;

namespace r21z4
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnBtnClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Name.Text) ||
                string.IsNullOrWhiteSpace(Email.Text) ||
                PickerTemat.SelectedItem == null ||
                (PickerStan.IsEnabled && PickerStan.SelectedItem == null))
            {
                await DisplayAlert("Blad", "Prosze wypelnic wszystkie wymagane pola!", "OK");
                return;
            }

            await DisplayAlert("Formularz zostal przeslany",
                $"Imie: {Name.Text}\n" +
                $"Email: {Email.Text}\n" +
                $"Temat: {PickerTemat.SelectedItem}\n" +
                $"Priorytet: {PickerStan.SelectedItem ?? "Brak"}\n" +
                $"Kopia email: {(BoxCk.IsChecked ? "Tak" : "Nie")}", "OK");
        }
        private void PickerTematVoid(object sender, EventArgs e)
        {
            var pickerTyp = (Picker)sender;
            string wybranyTyp = pickerTyp.SelectedItem?.ToString();
            PickerStan.Items.Clear();
            PickerStan.IsEnabled = true;

            if (wybranyTyp == "Reklamacja")
            {
                PickerStan.Items.Add("Niski");
                PickerStan.Items.Add("Średni");
                PickerStan.Items.Add("Wysoki");
            }
            else if (wybranyTyp == "Pytanie")
            {
                PickerStan.Items.Add("Niski");
                PickerStan.Items.Add("Średni");
            }
            else
            {
                PickerStan.IsEnabled = false;
            }
        }
    }
}


/* 
****************************************
nazwa funkcji: OnBtnClicked
opis: funkcja wyswietla alert z podsumowaniem wybranych opcji
parametry: object? sender, EventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
****************************************
*
*****************************************
nazwa funkcji: PickerTematVoid
opis: sprawdza jaki typ wiadomosci jest wyslany i ustawia odpowiednie mozliwosci wyboru w picker priorytetu
parametry: object sender, EventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
****************************************
*/
