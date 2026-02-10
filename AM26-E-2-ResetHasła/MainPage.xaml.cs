namespace AM26_E_2_ResetHasła
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            MessageAreaLabel.Text = "06074142069";
        }

        private void ConfirmButton_Clicked(object sender, EventArgs e)
        {
            string email = EmailEntry.Text;
            string password = PasswordEntry.Text;
            string confirmPassword = ConfirmPasswordEntry.Text;

            List<char> emailChar = email.ToList();
            if (!emailChar.Contains('@'))
            {
                MessageAreaLabel.Text = "Nieprawidłowy adres e-mail";
            }
            else
            {
                if (password != confirmPassword)
                {
                    MessageAreaLabel.Text = "Hasła się różnią";
                }
                else
                {
                    MessageAreaLabel.Text = $"Witaj {email}";
                }
            }
        }
    }
}






























//Mango mango 67, i do pieca 😋