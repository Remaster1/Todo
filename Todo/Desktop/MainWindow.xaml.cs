using Application.Auth;
using Application.Todo;
using Application.User;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Desktop
{
    public partial class MainWindow : Window
    {
        UserContext _userContext = null!;
        IUserService _userService = null!;
        ITodoService _todoService = null!;
        TodoDto? _selectedTodo;
        UserDto? _selectedUser;

        public MainWindow(IUserService userService, ITodoService todoService, UserContext userContext)
        {
            _userContext = userContext;
            _userService = userService;
            _todoService = todoService;
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                UserDto? user = await _userService.GetUserById(_userContext.Id);
                if (user == null)
                {
                    this.Close();
                    return;
                }

                DataContext = user;
                if (user.is_admin)
                {
                    UsersTab.Visibility = Visibility.Visible;
                    await LoadUsers();
                }

                await LoadTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить данные: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadTodos()
        {
            List<TodoDto> todos = await _todoService.GetTodos();
            TodoListBox.ItemsSource = todos;
        }

        private async Task LoadUsers()
        {
            List<UserDto> users = await _userService.GetUsers();
            UserListBox.ItemsSource = users;
        }

        private void TodoListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedTodo = TodoListBox.SelectedItem as TodoDto;
            if (_selectedTodo == null)
            {
                NameTextBox.Text = string.Empty;
                TextTextBox.Text = string.Empty;
                return;
            }

            NameTextBox.Text = _selectedTodo.name;
            TextTextBox.Text = _selectedTodo.text;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!await _todoService.CreateTodo(NameTextBox.Text, TextTextBox.Text))
                {
                    MessageBox.Show("Введите название задачи", "Ошибка");
                    return;
                }

                ClearForm();
                await LoadTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось добавить задачу: {ex.Message}", "Ошибка");
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTodo == null)
            {
                MessageBox.Show("Выберите задачу", "Ошибка");
                return;
            }

            try
            {
                if (!await _todoService.UpdateTodo(_selectedTodo.todo_id, NameTextBox.Text, TextTextBox.Text))
                {
                    MessageBox.Show("Введите название задачи", "Ошибка");
                    return;
                }

                ClearForm();
                await LoadTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить задачу: {ex.Message}", "Ошибка");
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTodo == null)
            {
                MessageBox.Show("Выберите задачу", "Ошибка");
                return;
            }

            try
            {
                if (!await _todoService.DeleteTodo(_selectedTodo.todo_id))
                {
                    MessageBox.Show("Не удалось удалить задачу", "Ошибка");
                    return;
                }

                ClearForm();
                await LoadTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось удалить задачу: {ex.Message}", "Ошибка");
            }
        }

        private void UserListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedUser = UserListBox.SelectedItem as UserDto;
            if (_selectedUser == null)
            {
                NewUsernameTextBox.Text = string.Empty;
                NewPasswordBox.Password = string.Empty;
                NewUserIsAdminCheckBox.IsChecked = false;
                return;
            }

            NewUsernameTextBox.Text = _selectedUser.username;
            NewPasswordBox.Password = string.Empty;
            NewUserIsAdminCheckBox.IsChecked = _selectedUser.is_admin;
        }

        private async void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            string username = NewUsernameTextBox.Text.Trim();
            string password = NewPasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Поля логин/пароль не должны быть пустыми", "Ошибка");
                return;
            }

            try
            {
                if (!await _userService.CreateUser(username, password, NewUserIsAdminCheckBox.IsChecked == true))
                {
                    MessageBox.Show("Не удалось добавить пользователя", "Ошибка");
                    return;
                }

                ClearUserForm();
                await LoadUsers();
                MessageBox.Show("Пользователь добавлен", "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось добавить пользователя: {ex.Message}", "Ошибка");
            }
        }

        private async void SaveUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка");
                return;
            }

            string username = NewUsernameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Введите логин", "Ошибка");
                return;
            }

            try
            {
                if (!await _userService.UpdateUser(_selectedUser.user_id, username, NewPasswordBox.Password, NewUserIsAdminCheckBox.IsChecked == true))
                {
                    MessageBox.Show("Не удалось сохранить пользователя", "Ошибка");
                    return;
                }

                ClearUserForm();
                await LoadUsers();
                MessageBox.Show("Пользователь сохранён", "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить пользователя: {ex.Message}", "Ошибка");
            }
        }

        private async void DeleteUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка");
                return;
            }

            try
            {
                if (!await _userService.DeleteUser(_selectedUser.user_id))
                {
                    MessageBox.Show("Не удалось удалить пользователя", "Ошибка");
                    return;
                }

                ClearUserForm();
                await LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось удалить пользователя: {ex.Message}", "Ошибка");
            }
        }

        private void ClearUserForm()
        {
            UserListBox.SelectedItem = null;
            _selectedUser = null;
            NewUsernameTextBox.Text = string.Empty;
            NewPasswordBox.Password = string.Empty;
            NewUserIsAdminCheckBox.IsChecked = false;
        }

        private void ClearForm()
        {
            TodoListBox.SelectedItem = null;
            _selectedTodo = null;
            NameTextBox.Text = string.Empty;
            TextTextBox.Text = string.Empty;
        }

        private void logoutButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
