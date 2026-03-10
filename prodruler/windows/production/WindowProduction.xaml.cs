using prodruler.src;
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

namespace prodruler.windows.production
{
    /// <summary>
    /// Логика взаимодействия для WindowProduction.xaml
    /// </summary>
    public partial class WindowProduction : Window
    {
        public WindowProduction()
        {
            InitializeComponent();
            SetMenu();
            TB_UserName.Text = $"{MainWindow.User.Employee.FName} {MainWindow.User.Employee.LName}";
            RefreshInProd();
            RefreshCreate();
        }

        public void SetMenu()
        {
            Style menuButtonStyle = (Style)this.FindResource("ButtonMenu");
            Elements.SetMenu(SP_Menu, menuButtonStyle, MainWindow.ButtonMenu_Click);
        }
        public void RefreshInProd()
        {
            LW_InProd.ItemsSource = ProdRulerDTO.GetListDTO(MainWindow.db, false);
        }
        public void RefreshCreate()
        {
            LW_Create.ItemsSource = ProdRulerDTO.GetListDTO(MainWindow.db, true);
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = SearchBox.Text;
            if (string.IsNullOrEmpty(search))
            {
                SearchBoxPrompt.Visibility = Visibility.Visible;
            }
            else
            {
                SearchBoxPrompt.Visibility = Visibility.Collapsed;
            }
        }

        private void BT_Exit_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Logout(this);
        }
    }
}
