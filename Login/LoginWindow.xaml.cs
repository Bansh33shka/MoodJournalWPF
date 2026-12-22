using System.Windows;
using MoodJournalWpf.Services;

namespace MoodJournalWpf;

public partial class LoginWindow : Window
{
    private readonly AuthService _auth = new();

    public LoginWindow()
    {
        InitializeComponent();
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        if (_auth.Login(LoginBox.Text.Trim(), PasswordBox.Password))
        {
            DialogResult = true;
            Close();
        }
        else
        {
            ErrorText.Text = "Неверный логин или пароль";
        }
    }

    private void Register_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(LoginBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password))
        {
            ErrorText.Text = "Введите логин и пароль";
            return;
        }

        _auth.Register(LoginBox.Text.Trim(), PasswordBox.Password);
        ErrorText.Text = "Пользователь создан, войдите";
    }
}