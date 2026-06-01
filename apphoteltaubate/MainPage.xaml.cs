namespace apphoteltaubate
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Stepper_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            lblHospedes.Text =
                "Quantidade de Hóspedes: " + e.NewValue;
        }

        private async void Reservar_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert(
                "Reserva",
                "Reserva realizada com sucesso!",
                "OK");
        }

        private async void Sobre_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SobrePage());
        }
    }
}