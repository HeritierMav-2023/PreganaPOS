using PreganaPOS.Desktop.Services;
using PreganaPOS.Desktop.ViewModels;
using PreganaPOS.Domain.Entities.Goods;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PreganaPOS.Desktop.Views.UserControlers
{
    /// <summary>
    /// Logique d'interaction pour UCPosShop.xaml
    /// </summary>
    public partial class UCPosShop : UserControl
    {
        private readonly UCPosShopViewModel _viewModel;

        public UCPosShop()
        {
            InitializeComponent();

            _viewModel = new UCPosShopViewModel(new GoodsServiceMock());
            DataContext = _viewModel;

            Loaded += UCPosShop_Loaded;
        }

        private async void UCPosShop_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            Loaded -= UCPosShop_Loaded;

            await _viewModel.LoadGoodsAsync();
        }

        private void UserControl_KeyDown(object sender, KeyEventArgs e)
        {
            if ((Keyboard.Modifiers == ModifierKeys.Control)
                 && (Keyboard.IsKeyDown(Key.G)))
            {
                //if (!barcode.Equals(""))
                //{
                //    index = pending_goods.FindIndex(a => a.Barcode == barcode);
                //    pending_goods.RemoveAt(index);
                //    notifydatasetchanged();
                //    resetSelection_G();
                //    Btn_Delete.Visibility = Visibility.Hidden;

                //}
                //else
                //{
                //    MessageBox.Show("برجاء تحديد سلعة لحذفها اولا");
                //}

            }
            else if ((Keyboard.Modifiers == ModifierKeys.Control)
                 && (Keyboard.IsKeyDown(Key.Delete)))
            {
                //pending_goods.Clear();
                //notifydatasetchanged();
                //resetSelection_G();
                Btn_Delete.Visibility = Visibility.Hidden;
            }
            //Btn_Delete_Click
            else if ((Keyboard.IsKeyDown(Key.F1)))
            {
                Button_Click_1(sender, e);
            }
            else if ((Keyboard.IsKeyDown(Key.Delete)))
            {
                Btn_Delete_Click(sender, e);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void Btn_Delete_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Search_TXT_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (Search_TXT.Text != "")
            {
                if (Max_GOODS.IsChecked == true)
                {
                    if (Search_TXT.Text.Length == 13) {  }
                        //barcode_Selection();
                }
                else if (Small_GOODS.IsChecked == true)
                {
                    if (Search_TXT.Text.Length == 2) { }
                       // barcode_Selection();
                }
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            //SaveOnline();

        }
        private void Btn_save_Click(object sender, RoutedEventArgs e)
        {
           // SaveOffline();
        }
        private void Button_Click_close(object sender, RoutedEventArgs e)
        {
            var mywindow = Window.GetWindow(this);
            mywindow.Close();
        }
        private void MySelectionChanged_Select(object sender, SelectionChangedEventArgs e)
        {

        }

        private void GridView1_Selected(object sender, RoutedEventArgs e)
        {

        }
        private void MySelectionChanged_Cat(object sender, SelectionChangedEventArgs e) { }
        private void GridView1_CurrentCellChanged(object sender, EventArgs e) { }
        private void GridView1_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void GridView1_MouseDown(object sender, MouseButtonEventArgs e) { }

        private void GridView1_MouseDoubleClick(object sender, MouseButtonEventArgs e) { }

        private void GridView1_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e) { }

        private void GridView1_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e) { }
        private void MySelectionChanged_Goods(object sender, SelectionChangedEventArgs e) { }

        private void TXT_QUA_TextChanged(object sender, TextChangedEventArgs e) { }

        private void Combo_Type_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string? content = ((ComboBoxItem)combo_Type.SelectedItem).Content as string;
            TXT_QUA.Text = content;
        }

        private void Button_Click_Add(object sender, RoutedEventArgs e)
        {
            TXT_QUA.Text = (GetDoubleValue(TXT_QUA) + 1).ToString();
        }
        public double GetDoubleValue(TextBox tb)
        {
            try
            {
                return Convert.ToDouble(tb.Text);
            }
            catch (Exception ex)
            {
                //This is called if the converting failed for some reason
            }

            return 0; //This should only return 0 if the textbox does not contain a valid integer value
        }

        private void TXT_Price_TextChanged(object sender, TextChangedEventArgs e)
        {

            //if (quantity != 0 || cost != 0)
            //{

            //    earned = GetDoubleValue(TXT_Price) - (cost * GetDoubleValue(TXT_QUA));
            //    if (earned < 0)
            //    {
            //        Label_Lose.Content = earned.ToString();
            //        Label_Lose.Visibility = Visibility.Visible;
            //        Label_Status.Content = "خسارة";
            //        Label_Status.Foreground = Brushes.Red;
            //    }
            //    else
            //    {

            //        Label_Lose.Visibility = Visibility.Hidden;
            //        Label_Status.Content = "مكسب";
            //        Label_Status.Foreground = Brushes.Blue;
            //    }
            //}
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            resetSelection_G();
            Btn_Delete.Visibility = Visibility.Hidden;
        }
        public void resetSelection_G()
        {
            combo_Type.SelectedIndex = 0;
            GridView1.UnselectAll();
            ListViewGoods.UnselectAll();
            //Name_G = "";
            //catag = "";
            //type = "";
           // quantity = 1;
            Label_Quantity.Content = "0";
            Label_Barcode.Content = "0";
            //cost = 0;
            //price = 0;
            //barcode = "";
            //earned = 0;
            //TXT_QUA.Text = "1";
            TXT_Price.Text = "0.00";
            TXT_Details.Text = "";
            Label_Name.Content = "Sélectionnez un article via l'écran tactile ou le code-barres.";
        }
    }
    class CopyDataGridView : DataGrid
    {
        public CopyDataGridView() : base()
        {
            this.AddHandler(CopyDataGridView.KeyDownEvent, new RoutedEventHandler(HandleHandledKeyDown), true);
        }

        public void HandleHandledKeyDown(object sender, RoutedEventArgs e)
        {
            KeyEventArgs ke = e as KeyEventArgs;
            if ((Keyboard.Modifiers == ModifierKeys.Control)
                 && (Keyboard.IsKeyDown(Key.Delete)))
            {

            }
        }
    }
}
