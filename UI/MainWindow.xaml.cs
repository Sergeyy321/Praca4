using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        LoginButton.Click += LoginButton_Click;
        AddResourceButton.Click += AddResourceButton_Click;
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string username = Username.Text;
        string password = Password.Password;
        MessageBox.Show($"Login attempted for user: {username}");
    }

    private void AddResourceButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Add Resource button clicked.");
    }
}