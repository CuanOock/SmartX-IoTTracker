using System.Windows;
using SmartX.Dashboard.Services;

namespace SmartX.Dashboard;

public partial class LoginWindow : Window
{
    private readonly AuthService _authService;

    public LoginWindow()
    {
        InitializeComponent();
        _authService = new AuthService();
    }

    private async void Login_Click(object sender, RoutedEventArgs e)
    {
        var email = EmailBox.Text.Trim();
        var password = PasswordBox.Password;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ErrorText.Text = "Please enter both email and password.";
            return;
        }

        ErrorText.Text = "Authenticating...";

        try
        {
            var token = await _authService.LoginAsync(email, password);
            if (token != null)
            {
                SessionManager.AuthToken = token;
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                ErrorText.Text = "Login failed. Please check your credentials.";
            }
        }
        catch (System.Exception ex)
        {
            ErrorText.Text = $"Error: {ex.Message}";
        }
    }
}