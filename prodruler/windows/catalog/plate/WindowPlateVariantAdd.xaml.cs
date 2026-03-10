using prodruler.src;
using prodruler.src.converters;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace prodruler.windows.catalog.plate
{
    /// <summary>
    /// Логика взаимодействия для WindowPlateVariantAdd.xaml
    /// </summary>
    public partial class WindowPlateVariantAdd : Window
    {
        PlateVariant plateVariant;
        string fullPath;
        string nameFilePath;
        public WindowPlateVariantAdd(PlateVariant plateVariant)
        {
            InitializeComponent();
            CB_Material.ItemsSource = MainWindow.db.Material.ToList();
            this.plateVariant = plateVariant;
            if (plateVariant != null) // edit
            {
                Title += "Редактирование";
                CB_Material.SelectedItem = plateVariant.Material;
                TB_Title.Text = plateVariant.Title;
                BT_Save.Content = "Сохранить";
            }
            else // add
            {
                Title += "Добавление";
                BT_Save.Content = "Добавить";
            }
            string fullPath = new ImagePathConverter().Convert(plateVariant?.Image, null, null, null).ToString();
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

            if (plateVariant == null)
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
            if (string.IsNullOrWhiteSpace(TB_Title.Text) || TB_Title.Text.Trim().Length > 100)
            {
                Msg.Error("Название должно быть не пустым и иметь длину не больше 100 символов!");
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
            plateVariant = new PlateVariant();
            plateVariant.Title = TB_Title.Text;
            plateVariant.Material = CB_Material.SelectedItem as Material;
            MainWindow.db.PlateVariant.Add(plateVariant);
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
            plateVariant.Title = TB_Title.Text;
            plateVariant.Material = CB_Material.SelectedItem as Material;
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
                plateVariant.Image = null;
            }
            else
            {
                string extFile = Path.GetExtension(nameFilePath);
                string destDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"../../img/production/plate/"));
                string newNameFile = $"plate_{DateTime.Now:HH-mm-ss}{extFile}";
                destDir += newNameFile;
                File.Copy(fullPath, destDir, true);
                plateVariant.Image = $"production/plate/{newNameFile}";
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
                FileName = "плита",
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
