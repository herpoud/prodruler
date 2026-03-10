using prodruler.src;
using prodruler.src.converters;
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

namespace prodruler.windows.catalog.ruler
{
    /// <summary>
    /// Логика взаимодействия для WindowRulerTypeAdd.xaml
    /// </summary>
    public partial class WindowRulerTypeAdd : Window
    {
        RulerType rulerType;
        RulerVariant rulerVariant;
        List<RulerTolerance> tolerances;
        bool changeTolerances = false;
        bool isEdit = false;
        public WindowRulerTypeAdd(RulerVariant rulerVariant, RulerType rulerType)
        {
            InitializeComponent();
            this.rulerType = rulerType;
            this.rulerVariant = rulerVariant;
            if (rulerType == null) // add
            {
                Title += "Добавление";
                BT_Save.Content = "Добавить";
                isEdit = false;
                tolerances = new List<RulerTolerance>();
            } 
            else // edit
            {
                Title += "Редактирование";
                BT_Save.Content = "Сохранить";
                TB_Title.Text = rulerType.Name;
                TB_Length.Text = rulerType.Length.ToString();
                TB_Width.Text = rulerType.Width.ToString();
                TB_Height.Text = rulerType.Height.ToString();
                TB_Weight.Text = rulerType.Weight.ToString();
                tolerances = MainWindow.db.RulerTolerance
                    .Where(rt => rt.TypeID == rulerType.ID).ToList();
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
            if (string.IsNullOrWhiteSpace(TB_Title.Text) || TB_Title.Text.Trim().Length > 20)
            {
                Msg.Error("Название должно быть не пустым и иметь длину не больше 20 символов!");
                return false;
            }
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
            if (!Msg.Question("Сохранить измененные данные?"))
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
            }
            DialogResult = true;
        }
        private void GetNewData()
        {
            rulerType.Name = TB_Title.Text.Trim();
            rulerType.Length = int.Parse(TB_Length.Text.Trim());
            rulerType.Width = int.Parse(TB_Width.Text.Trim());
            rulerType.Height = Elements.IntParse(TB_Height.Text);
            rulerType.Weight = double.Parse(TB_Weight.Text.Trim());
        }
        private void Add()
        {
            rulerType = new RulerType();
            rulerType.RulerVariant = rulerVariant;
            GetNewData();
            rulerType = MainWindow.db.RulerType.Add(rulerType);
        }
        private void Edit()
        {
            GetNewData();
        }
        private void AddChangeTolerances()
        {
            if (isEdit) // удаляем старые если редактирование
            {
                List<RulerTolerance> oldTolerances = rulerType.RulerTolerance.ToList();
                foreach (RulerTolerance oldToler in oldTolerances)
                {
                    oldToler.RulerType = null;
                    rulerType.RulerTolerance.Remove(oldToler);
                    MainWindow.db.RulerTolerance.Remove(oldToler);
                }
            }
            foreach (RulerTolerance toler in tolerances) // добавляем новые
            {
                RulerTolerance newToler = new RulerTolerance()
                {
                    ClassID = toler.ClassID,
                    ClassTolerance = toler.ClassTolerance,
                    Plane = toler.Plane,
                    Cost = toler.Cost,
                    Parallel = toler.Parallel,
                    Perpendicular = toler.Perpendicular,
                    RulerType = rulerType,
                };
                MainWindow.db.RulerTolerance.Add(newToler);
            }
            
        }

        private void BT_AddTolerance_Click(object sender, RoutedEventArgs e)
        {
            List<string> classes = tolerances.Select(rt => rt.ClassTolerance.Class).ToList();
            WindowRulerToleranceAdd tolerAdd = new WindowRulerToleranceAdd(classes, null);
            if (tolerAdd.ShowDialog() == true)
            {
                tolerances.Add(tolerAdd.rulerTolerance);
                RefreshTolerances();
                Msg.Info("Успешно добавлено!");
                changeTolerances = true;
            }
        }

        private void BT_EditTolerance_Click(object sender, RoutedEventArgs e)
        {
            RulerTolerance rulerTolerance = DG_Tolerances.SelectedItem as RulerTolerance;
            if (rulerTolerance == null)
            {
                Msg.Error("Необходимо выбрать класс допуска для изменения!");
                return;
            }
            List<string> classes = tolerances.Select(rt => rt.ClassTolerance.Class).ToList();
            WindowRulerToleranceAdd tolerAdd = new WindowRulerToleranceAdd(classes, rulerTolerance);
            if (tolerAdd.ShowDialog() == true)
            {
                tolerances.Remove(rulerTolerance);
                tolerances.Add(tolerAdd.rulerTolerance);
                RefreshTolerances();
                Msg.Info("Успешно изменено!");
                changeTolerances = true;
            }
        }

        private void BT_DeleteTolerance_Click(object sender, RoutedEventArgs e)
        {
            RulerTolerance rulerTolerance = DG_Tolerances.SelectedItem as RulerTolerance;
            if (rulerTolerance == null)
            {
                Msg.Error("Необходимо выбрать класс допуска для удаления!");
                return;
            }
            if (!Msg.Question($"Вы уверены что хотите удалить класс допуска \"{rulerTolerance.ClassTolerance.Class}\"?")) 
                return;
            changeTolerances = true;
            tolerances.Remove(rulerTolerance);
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
