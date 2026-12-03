using System.Windows;
using ServiceLib.Services;

namespace v2rayN.Views;

public partial class NetForgeLoginWindow : Window
{
    public bool Authenticated { get; private set; }

    public NetForgeLoginWindow()
    {
        InitializeComponent();
    }

    private async void BtnSignIn_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true);
        var (session, err) = await NetForgeAuthService.Instance.SignInAsync(txtEmail.Text, txtPassword.Password);
        SetBusy(false);

        if (session == null)
        {
            ShowError(err);
            return;
        }

        if (!string.Equals(session.OrderStatus, "approved", StringComparison.OrdinalIgnoreCase))
        {
            ShowError($"Signed in, but your NetForge order status is '{session.OrderStatus}'. Please approve or complete payment on the NetForge website.");
            return;
        }

        Authenticated = true;
        DialogResult = true;
        Close();
    }

    private async void BtnSignUp_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true);
        var (session, err) = await NetForgeAuthService.Instance.SignUpAsync(txtEmail.Text, txtPassword.Password);
        SetBusy(false);

        if (session == null)
        {
            ShowError(err);
            return;
        }

        ShowError("Account created! Complete your plan on the NetForge website, then Sign In.");
    }

    private void SetBusy(bool busy)
    {
        btnSignIn.IsEnabled = !busy;
        btnSignUp.IsEnabled = !busy;
        lblStatus.Visibility = Visibility.Collapsed;
    }

    private void ShowError(string message)
    {
        lblStatus.Text = message;
        lblStatus.Visibility = Visibility.Visible;
    }
}
