using prodruler.src;
using prodruler.src.rules;
using prodruler.windows;
using prodruler.windows.production;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace prodruler
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static db;
        public static User User;
        bool isDev = true;
        int idUserDev = 1; // 1 - admin 2 - manager
        static bool alredyOpen = false;
        int codeClose = 0;
        static MainWindow()
        {
            db = new prodruler_bdEntities();
        }
        public MainWindow()
        {
            InitializeComponent();
            if (isDev && !alredyOpen)
            {
                codeClose = 1;
                User = GetUserDEV(idUserDev);
                Window startWindow = GetStartWindowForRole(User.Role);
                startWindow.Show();
                Hide();
            }
            alredyOpen = true;
        }
        private User GetUserDEV(int id)
        {
            return db.User.FirstOrDefault(u => u.ID == id);
        }
        public static void ButtonMenu_Click(object sender, RoutedEventArgs e)
        {
            Window parentWindow = Window.GetWindow(sender as Button);
            MenuClick(parentWindow, sender);
        }
        /// <summary>
        /// Одна точка обработки нажатий кнопок меню
        /// </summary>
        /// <param name="selfWindow"></param>
        /// <param name="sender"></param>
        public static void MenuClick(Window selfWindow, object sender)
        {
            var button = sender as Button;
            Window window = Elements.GetWindowFromName(button.Name);
            if (window != null)
            {
                window.Show();
                selfWindow.Close();
            }
            else
            {
                Msg.Error("Не удалось открыть");
            }
        }

        private void ButtonClick_LogIn(object sender, RoutedEventArgs e)
        {
            string login = TB_Login.Text.Trim();
            if (string.IsNullOrEmpty(login))
            {
                Msg.Error("Введите логин!");
                TB_Login.Text = "";
                TB_Login.Focus();
                return;
            }
            string password = PB_Password.Password;
            if (string.IsNullOrEmpty(password))
            {
                Msg.Error("Введите пароль!");
                PB_Password.Password = "";
                PB_Password.Focus();
                return;
            }

            User user = db.User.FirstOrDefault(u => 
            u.Login == login && 
            u.Password == password);
            if (user == null)
            {
                Msg.Error("Неверный логин или пароль!");
                PB_Password.Password = "";
                PB_Password.Focus();
                return;
            }
            codeClose = 1;
            User = user;
            Window startWindow = GetStartWindowForRole(User.Role);
            startWindow.Show();
            this.Hide();
        }
        private Window GetStartWindowForRole(Role role)
        {
            switch (role.Name)
            {
                case "Менеджер по продажам": return new WindowProduction();
                case "Администратор": return new WindowProduction();
                default: return new GeneralWindow();
            }
        }
        public static void Logout(Window win)
        {
            if (Msg.Question("Вы уверены что хотите выйти?"))
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                win.Close();
                User = null;
            }
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (codeClose == 0)
            {
                Application.Current.Shutdown();
            }
        }
    }
}
