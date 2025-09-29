namespace FormularzLogowania
{
    public partial class MainPage : ContentPage
    {
        string password = "1234";


        public MainPage()
        {
            InitializeComponent();

            infoLabel.Text = "Autor: Paweł";
        }

        private void onLoginClicked(object? sender, EventArgs e)
        {
            string email = inputEmail.Text;
            string pass = inputPassword.Text;

            if(!email.Contains("@"))
            {
                infoLabel.Text = "Nieprawidłowy adres e-mail";
                return;
            }

            if(pass != password)
            {
                infoLabel.Text = "Hasła się różnią";
                return;
            }

            infoLabel.Text = "Witaj " + email;
        }
    }
}
