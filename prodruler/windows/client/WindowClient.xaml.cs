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

namespace prodruler.windows.client
{
    /// <summary>
    /// Логика взаимодействия для WindowClient.xaml
    /// </summary>
    public partial class WindowClient : Window
    {
        public WindowClient()
        {
            InitializeComponent();
            SetMenu();
            TB_UserName.Text = $"{MainWindow.User.Employee.FName} {MainWindow.User.Employee.LName}";
            RefreshClients();
        }
        public void RefreshClients()
        {
            LW_Client.ItemsSource = MainWindow.db.Client.ToList();
        }
        public void SetMenu()
        {
            Style menuButtonStyle = (Style)this.FindResource("ButtonMenu");
            Elements.SetMenu(SP_Menu, menuButtonStyle, MainWindow.ButtonMenu_Click);
        }

        private void BT_ClientAdd_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BT_ClientEdit_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BT_ClientDelete_Click(object sender, RoutedEventArgs e)
        {

        }

        private void LW_Client_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Client client = LW_Client.SelectedItem as Client;
            if (client == null)
            {
                return;
            }
            FillInfoClient(client);
        }
        private void FillInfoClient(Client client)
        {
            TB_Name.Text = client.Name;
            TB_Phone.Text = client.Phone.ToString("#-###-###-##-##");
            TB_Email.Text = client.Email;
            TB_Address.Text = client.Address;
            TB_FIO.Text = client.DirectorFIO ?? "неизвестно";
            TB_INN.Text = client.INN.ToString();

            List<Request> requests = MainWindow.db.Request.Where(r => r.ClientID == client.ID).ToList();
            DG_ClientRequests.ItemsSource = requests;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void BT_Exit_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Logout(this);
        }

        private void BT_NoteEdit_Click(object sender, RoutedEventArgs e)
        {
            Msg.Info(TB_Note.Text);
        }
    }
}
