using Application.User;
using System;
using System.Windows;

namespace Desktop
{
    public partial class RegisterWindow : Window
    {
        IUserService _userService = null!;

        public RegisterWindow(IUserService userService)
        {
            _userService = userService;
            InitializeComponent();
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordInput.Password;
            string confirm = ConfirmPasswordInput.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Поля логин/пароль не должны быть пустыми", "Ошибка");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка");
                return;
            }

            try
            {
                if (!await _userService.CreateUser(username, password, false))
                {
                    MessageBox.Show("Не удалось зарегистрировать пользователя", "Ошибка");
                    return;
                }

                MessageBox.Show("Пользователь зарегистрирован", "Готово");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось зарегистрировать пользователя: {ex.Message}", "Ошибка");
            }
        }
    }
}
