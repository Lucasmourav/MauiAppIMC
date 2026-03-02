namespace MauiAppIMC
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            Double peso = Convert.ToDouble(Peso.Text);
            Double altura = Convert.ToDouble(Altura.Text);
            string Resultado = "";
            Double imc = peso / (altura * altura);

            if (imc < 18.5)
            {
                Resultado = "Abaixo do peso";
            }
            else if (imc >= 18.5 && imc < 25)
            {
                Resultado = "Peso normal";
            }
            else if (imc >= 25 && imc < 30)
            {
                Resultado = "Sobrepeso";
            }
            else
            {
                Resultado = "Obesidade";
            }   

            await DisplayAlertAsync("Resultado", $"Seu IMC é {imc:F2} - {Resultado}", "OK");
        }
    }
}
