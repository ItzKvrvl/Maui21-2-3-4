using System.Threading.Tasks;

namespace r21z2
{
    public partial class MainPage : ContentPage
    {
        bool IsSetMail = false;
        bool IsSetPassword = false;
        public MainPage()
        {
            InitializeComponent();
        }
        void AreBothSet()
        {
            if (IsSetMail == true && IsSetPassword == true) btn.IsEnabled = true;
            else btn.IsEnabled = false;
        }
        private async void Button_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Sukces","Zalogowano!","ok");
        }
        private void MailTextChanged(object sender, TextChangedEventArgs e)
        {
            if(mail.Text != "" && IsSetMail == false) IsSetMail = true;
            else if(mail.Text == "") IsSetMail = false;
                AreBothSet();
        }
        private void PassTextChanged(object sender, TextChangedEventArgs e)
        {
            if (pass.Text != "" && IsSetPassword == false) IsSetPassword = true;
            else if(pass.Text == "" ) IsSetPassword = false;
                AreBothSet();
        }
    }
}

/* 
****************************************
nazwa funkcji: AreBothSet
opis: funkcja sprawdza czy dane sa wpisane. jesli tak, umozliwia wcisniecie przycisku
parametry: brak
zwracany typ i opis: brak
autor: Karol Słotwiński
****************************************
*
*****************************************
nazwa funkcji: Button_Clicked
opis: wyswietla alert po klikneiciu przycisku
parametry: object sender, EventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
****************************************
*
*****************************************
nazwa funkcji: MailTextChanged
opis: funkcja sprawdza czy mail jest podany, jezeli pole jest puste/wypelnione to zmienia wartosc zmiennej potrzebnej w funkcji AreBothSet()
parametry: object sender, TextChangedEventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
****************************************
*
*****************************************
nazwa funkcji: PassTextChanged
opis: funkcja sprawdza czy haslo jest podane, jezeli pole jest puste/wypelnione to zmienia wartosc zmiennej potrzebnej w funkcji AreBothSet()
parametry: object sender, TextChangedEventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
****************************************
 */