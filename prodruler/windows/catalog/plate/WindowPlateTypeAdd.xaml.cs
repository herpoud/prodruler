using prodruler.src;
using prodruler.windows.catalog.ruler;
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

namespace prodruler.windows.catalog.plate
{
    /// <summary>
    /// Логика взаимодействия для WindowPlateTypeAdd.xaml
    /// </summary>
    public partial class WindowPlateTypeAdd : Window
    {
        PlateType plateType;
        PlateVariant plateVariant;
        List<PlateTolerance> tolerances;
        bool changeTolerances = false;
        bool isEdit = false;
        public WindowPlateTypeAdd(PlateVariant plateVariant, PlateType plateType)
        {
            InitializeComponent();
            this.plateType = plateType;
            this.plateVariant = plateVariant;
            if (plateType == null) // add
            {
                Title += "Добавление";
                BT_Save.Content = "Добавить";
                isEdit = false;
                tolerances = new List<PlateTolerance>();
            }
            else // edit
            {
                Title += "Редактирование";
                BT_Save.Content = "Сохранить";
                TB_Length.Text = plateType.Length.ToString();
                TB_Width.Text = plateType.Width.ToString();
                TB_Height.Text = plateType.Height.ToString();
                TB_Weight.Text = plateType.Weight.ToString();
                tolerances = MainWindow.db.PlateTolerance
                    .Where(rt => rt.PlateTypeID == plateType.ID).ToList();
                isEdit = true;
                RefreshTolerances();
            }
        }
        private void RefreshTolerances()
        {
            DG_Tolerances.ItemsSource = tolerances.OrderBy(t => t.ClassTolerance.ID).ToList();
        }
        private void BT_Close_Click(object sender, RoutedEventArgs e)
        {
            if (!Msg.QuestionExit())
            {
                return;
            }
            DialogResult = false;
        }
        private bool CheckValid()
        {
            if (!int.TryParse(TB_Length.Text.Trim(), out int length) || length <= 0)
            {
                Msg.Error("Длина должна быть положительным числом!");
                return false;
            }
            if (!int.TryParse(TB_Width.Text.Trim(), out int width) || width <= 0)
            {
                Msg.Error("Ширина должна быть положительным числом!");
                return false;
            }
            if (!Elements.CheckValid(TB_Height.Text, 0, null, true))
            {
                Msg.Error("Высота должна быть положительным числом!");
                return false;
            }
            if (!double.TryParse(TB_Weight.Text.Trim(), out double weight) || weight <= 0)
            {
                Msg.Error("Масса должна быть положительным числом!");
                return false;
            }
            if (tolerances == null || !tolerances.Any())
            {
                Msg.Error("Хотя бы один класс допуска должен быть добавлен!");
                return false;
            }
            return true;
        }
        private void BT_Save_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckValid())
            {
                return;
            }
            if (isEdit)
            {
                Edit();
            }
            else
            {
                Add();
            }
            try
            {
                MainWindow.db.SaveChanges();
            }
            catch (Exception ex)
            {
                Msg.Error(ex.Message);
                return;
            }

            if (changeTolerances)
            {
                AddChangeTolerances();

                try
                {
                    MainWindow.db.SaveChanges();
                }
                catch (Exception ex)
                {
                    Msg.Error(ex.Message);
                    return;
                }
                DialogResult = true;
            }
            else
            {
                DialogResult = true;
            }
        }
        private void GetNewData()
        {
            plateType.Length = int.Parse(TB_Length.Text.Trim());
            plateType.Width = int.Parse(TB_Width.Text.Trim());
            plateType.Height = int.Parse(TB_Height.Text.Trim());
            plateType.Weight = double.Parse(TB_Weight.Text.Trim());
        }
        private void Add()
        {
            plateType = new PlateType
            {
                PlateVariant = plateVariant
            };
            GetNewData();
            plateType = MainWindow.db.PlateType.Add(plateType);
        }
        private void Edit()
        {
            GetNewData();
        }
        private void AddChangeTolerances()
        {
            if (isEdit) // удаляем старые если редактирование
            {
                List<PlateTolerance> oldTolerances = plateType.PlateTolerance.ToList();
                foreach (PlateTolerance oldToler in oldTolerances)
                {
                    oldToler.PlateType = null;
                    plateType.PlateTolerance.Remove(oldToler);
                    MainWindow.db.PlateTolerance.Remove(oldToler);
                }
            }
            foreach (PlateTolerance toler in tolerances) // добавляем новые
            {
                PlateTolerance newToler = new PlateTolerance()
                {
                    ClassID = toler.ClassID,
                    ClassTolerance = toler.ClassTolerance,
                    Cost = toler.Cost,
                    Plane = toler.Plane,
                    PlateType = plateType,
                };
                MainWindow.db.PlateTolerance.Add(newToler);
            }
        }

        private void BT_AddTolerance_Click(object sender, RoutedEventArgs e)
        {
            List<string> classes = tolerances.Select(rt => rt.ClassTolerance.Class).ToList();
            WindowPlateToleranceAdd tolerAdd = new WindowPlateToleranceAdd(classes, null);
            if (tolerAdd.ShowDialog() == true)
            {
                tolerances.Add(tolerAdd.plateTolerance);
                RefreshTolerances();
                Msg.Info("Успешно добавлено!");
                changeTolerances = true;
            }
        }

        private void BT_EditTolerance_Click(object sender, RoutedEventArgs e)
        {
            PlateTolerance plateTolerance = DG_Tolerances.SelectedItem as PlateTolerance;
            if (plateTolerance == null)
            {
                Msg.Error("Необходимо выбрать класс допуска для изменения!");
                return;
            }
            List<string> classes = tolerances.Select(pt => pt.ClassTolerance.Class).ToList();
            WindowPlateToleranceAdd tolerAdd = new WindowPlateToleranceAdd(classes, plateTolerance);
            if (tolerAdd.ShowDialog() == true)
            {
                tolerances.Remove(plateTolerance);
                tolerances.Add(tolerAdd.plateTolerance);
                RefreshTolerances();
                Msg.Info("Успешно изменено!");
                changeTolerances = true;
            }
        }

        private void BT_DeleteTolerance_Click(object sender, RoutedEventArgs e)
        {
            PlateTolerance plateTolerance = DG_Tolerances.SelectedItem as PlateTolerance;
            if (plateTolerance == null)
            {
                Msg.Error("Необходимо выбрать класс допуска для удаления!");
                return;
            }
            if (!Msg.Question($"Вы уверены что хотите удалить класс допуска \"{plateTolerance.ClassTolerance.Class}\"?"))
                return;
            changeTolerances = true;
            tolerances.Remove(plateTolerance);
            RefreshTolerances();
            Msg.Success("Успешно удалено!");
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
