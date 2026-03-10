using prodruler.src;
using prodruler.src.converters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace prodruler.windows.catalog.ruler
{
    /// <summary>
    /// Логика взаимодействия для WindowRulerAdd.xaml
    /// </summary>
    public partial class WindowRulerVariantAdd : Window
    {
        RulerVariant rulerVariant;
        string fullPath;
        string nameFilePath;
        public WindowRulerVariantAdd(RulerVariant rulerVariant)
        {
            InitializeComponent();
            CB_Material.ItemsSource = MainWindow.db.Material.ToList();
            this.rulerVariant = rulerVariant;
            if (rulerVariant != null) // edit
            {
                Title += "Редактирование";
                CB_Material.SelectedItem = rulerVariant.Material;
                TB_Title.Text = rulerVariant.Title;
                BT_Save.Content = "Сохранить";
            }
            else // add
            {
                Title += "Добавление";
                BT_Save.Content = "Добавить";
            }
            string fullPath = new ImagePathConverter().Convert(rulerVariant?.Image, null, null, null).ToString();
            Img.Source = new BitmapImage(new Uri(fullPath));
        }

        private void BT_Close_Click(object sender, RoutedEventArgs e)
        {
            if (!Msg.QuestionExit())
            {
                return;
            }
            DialogResult = false;
        }

        private void BT_Save_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckValid())
            {
                return;
            }
            
            if (rulerVariant == null)
            {
                if (!Msg.Question("Вы уверены что хотите добавить и выйти?"))
                {
                    return;
                }
                Add();
            }
            else
            {
                if (!Msg.Question("Вы уверены что хотите сохранить и выйти?"))
                {
                    return;
                }
                Edit();
            }
            DialogResult = true;
        }
        private bool CheckValid()
        {
            if (string.IsNullOrWhiteSpace(TB_Title.Text) || TB_Title.Text.Trim().Length > 50)
            {
                Msg.Error("Название должно быть не пустым и иметь длину не больше 50 символов!");
                return false;
            }
            if (CB_Material.SelectedIndex == -1 || CB_Material.SelectedItem == null)
            {
                Msg.Error("Выберите материал!");
                return false;
            }
            return true;
        }
        private void Add()
        {
            rulerVariant = new RulerVariant();
            rulerVariant.Title = TB_Title.Text;
            rulerVariant.Material = CB_Material.SelectedItem as Material;
            MainWindow.db.RulerVariant.Add(rulerVariant);
            try
            {
                MainWindow.db.SaveChanges();
            }
            catch (Exception ex)
            {
                Msg.Error($"Произошла ошибка добавления!\n{ex.Message}");
                DialogResult = false;
            }
            SaveImage();
        }
        private void Edit()
        {
            rulerVariant.Title = TB_Title.Text;
            rulerVariant.Material = CB_Material.SelectedItem as Material;
            try
            {
                MainWindow.db.SaveChanges();
            }
            catch (Exception ex)
            {
                Msg.Error($"Произошла ошибка редактирования!\n{ex.Message}");
                DialogResult = false;
            }
            SaveImage();
        }
        private void SaveImage()
        {
            if (fullPath == null)
            {
                rulerVariant.Image = null;
            }
            else
            {
                string extFile = Path.GetExtension(nameFilePath);
                string destDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"../../img/production/ruler/"));
                string newNameFile = $"ruler_{DateTime.Now:HH-mm-ss}{extFile}";
                destDir += newNameFile;
                //Msg.Info($"{nameFilePath}\n{fullPath}\n{destDir}\n{newNameFile}");
                File.Copy(fullPath, destDir, true);
                rulerVariant.Image = $"production/ruler/{newNameFile}";
                try
                {
                    MainWindow.db.SaveChanges();
                }
                catch (Exception ex)
                {
                    Msg.Error($"Произошла ошибка сохранения!\n{ex.Message}");
                    DialogResult = false;
                }
            }
        }
        private void BT_ChooseImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog()
            {
                CheckFileExists = true,
                CheckPathExists = true,
                Multiselect = false,
                FileName = "линейка",
                DefaultExt = ".jpg",
                Filter = "Изображения (*.jpg, *.png)|*.jpg;*.png"
            };
            if (dialog.ShowDialog() == true)
            {
                fullPath = dialog.FileName;
                nameFilePath = dialog.SafeFileName;
                Img.Source = new BitmapImage(new Uri(fullPath));
            }
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BT_Save_Click(sender, null);
            }
        }
    }
}
