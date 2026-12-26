using PreganaPOS.Desktop.Views.UserControlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PreganaPOS.Desktop.Views
{
    /// <summary>
    /// Logique d'interaction pour PosView.xaml
    /// </summary>
    public partial class PosView : Window
    {
        public PosView()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UCPosShop main_UserControl = new UCPosShop();
            Panel_Sell.Child = main_UserControl;
        }
    }
}
