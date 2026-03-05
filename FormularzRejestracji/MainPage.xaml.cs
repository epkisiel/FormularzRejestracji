namespace FormularzRejestracji
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            /******************************
            nazwa funkcji: Button_Clicked
            opis funkcji: wyświetla alert z informacją
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ********************************/ 
            DisplayAlert("Zarejestrowano", "", "OK");
        }

        private void myCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            /******************************
            nazwa funkcji: myCheckBox_CheckedChanged
            opis funkcji: włącznie/wyłącznie przycisku
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ********************************/
            if (myCheckBox.IsChecked)
            {
                myButton.IsEnabled = true;
            }
            else
            {
                myButton.IsEnabled = false;
            }
        }
    }
}
