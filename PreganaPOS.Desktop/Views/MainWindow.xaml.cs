using PreganaPOS.Desktop.Views.UserControlers;
using System.Windows;
using System.Windows.Controls;

namespace PreganaPOS.Desktop.Views;

public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Btn_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Welcome");
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        UCMain userControl = new UCMain();

        Main_panel.Children.Add(userControl);
    }

    private void Button_Settings(object sender, RoutedEventArgs e)
    {
        MenuView menu = new MenuView();
        menu.ShowDialog();
    }
}
