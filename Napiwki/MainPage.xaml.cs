namespace Napiwki
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            AktualizujEtykieteProcentuNapiwku(ProcentNapiwkuSlider.Value);
        }


        private void ObliczButton_Clicked(object sender, EventArgs e)
        {
            if (double.TryParse(KwotaRachunkuEntry.Text, out double kwotaRachunku))
            {

                double procentNapiwku = ProcentNapiwkuSlider.Value;


                double kwotaNapiwku = kwotaRachunku * (procentNapiwku / 100.0);


                double kwotaCalkowita = kwotaRachunku + kwotaNapiwku;


                KwotaNapiwkuLabel.Text = kwotaNapiwku.ToString("C");
                KwotaCalkowitaLabel.Text = kwotaCalkowita.ToString("C");
            }
            else
            {

                DisplayAlert("Błąd", "Wprowadź poprawną kwotę rachunku.", "OK");

                KwotaNapiwkuLabel.Text = "0.00";
                KwotaCalkowitaLabel.Text = "0.00";
            }
        }


        private void ProcentNapiwkuSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {

            AktualizujEtykieteProcentuNapiwku(e.NewValue);
        }

        private void AktualizujEtykieteProcentuNapiwku(double procent)
        {

            ProcentNapiwkuLabel.Text = $"Napiwek: {Math.Round(procent)}%";
        }


        private void WyczyscButton_Clicked(object sender, EventArgs e)
        {

            KwotaRachunkuEntry.Text = string.Empty;


            ProcentNapiwkuSlider.Value = 15;

            KwotaNapiwkuLabel.Text = "0.00";
            KwotaCalkowitaLabel.Text = "0.00";
        }
    }
}