using System.Windows;

namespace Vova1.Views
{
    public partial class RegisterWindow : Window
    {
        private readonly Users.UserRepository _userRepository;

        public RegisterWindow(Users.UserRepository userRepository)
        {
            InitializeComponent();
            _userRepository = userRepository;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }


            if (_userRepository._users.Any(u => u.Login == login))
            {
                MessageBox.Show("Такой логин уже существует!");
                return;
            }

            _userRepository._users.Add(new Users.User
            {
                Login = login,
                Password = password
            });

            MessageBox.Show("Пользователь зарегистрирован!");
            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

    }
}
