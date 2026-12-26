using PreganaPOS.Desktop.ViewModels;
using System.Windows.Controls;

namespace PreganaPOS.Desktop.Views.UserControlers;

public partial class UCMain : UserControl
{
    public UCMain()
    {
        InitializeComponent();
        DataContext = new UCMainViewModel();
    }
}
