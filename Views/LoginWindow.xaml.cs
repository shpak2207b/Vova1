using System.Windows;

namespace Vova1.Views
{
    public partial class LoginWindow : Window
    {
        private readonly Users.UserRepository _userRepository;

        public LoginWindow()
        {
            InitializeComponent();
            _userRepository = new Users.UserRepository();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            if (_userRepository.ValidateCredentials(login, password))
            {
                MessageBox.Show("Успешный вход!");
                UserWindow mainWindow = new UserWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new RegisterWindow(_userRepository);
            bool? result = window.ShowDialog();

            if (result == true)
            {
                MessageBox.Show("Теперь вы можете войти с новым логином.");
            }
        }
    }
}
