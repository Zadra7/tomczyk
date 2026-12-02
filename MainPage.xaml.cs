namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        double kurs = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            if(!double.TryParse(entry.Text, out double kwota))
            {
                DisplayAlertAsync("Uwaga", "Podaj liczbe", "OK");
                return;
            }

            double wynik = kwota * kurs;
            WynikEntry.Text = $"{wynik:F2}";
            
        }

        private void euroRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            przeliczBtn.IsEnabled = true;
            kurslbl.Text = "kurs: " + 4.24;
            obrazekImg.Source = "euro.png";
            kurs = 4.24;
        }

        private void dolarRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            przeliczBtn.IsEnabled = true;
            kurslbl.Text = "kurs: " + 3.63;
            obrazekImg.Source = "dolar.png";
            kurs = 3.63;

        }

        private void funtRB_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            przeliczBtn.IsEnabled = true;
            kurslbl.Text = "kurs: " + 3.83;
            obrazekImg.Source = "funt.png";
            kurs = 3.83;
        }
    }
}
