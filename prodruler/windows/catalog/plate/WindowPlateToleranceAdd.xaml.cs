using prodruler;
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

namespace prodruler.windows.catalog.plate
{
    /// <summary>
    /// Логика взаимодействия для WindowPlateToleranceAdd.xaml
    /// </summary>
    public partial class WindowPlateToleranceAdd : Window
    {
        public PlateTolerance plateTolerance;
        public WindowPlateToleranceAdd(List<string> classes, PlateTolerance plateTolerance)
        {
            InitializeComponent();
            List<ClassTolerance> tolers = MainWindow.db.ClassTolerance
                .Where(c => !classes.Contains(c.Class)).ToList();
            if (plateTolerance == null) // add
            {
                Title += "Добавление";
                BT_Save.Content = "Добавить";
            }
            else
            {
                Title += "Редактирование";
                BT_Save.Content = "Сохранить";
                tolers.Add(plateTolerance.ClassTolerance);
                TB_Plan.Text = plateTolerance.Plane.ToString();
                TB_Cost.Text = plateTolerance.Cost.ToString();
            }
            if (plateTolerance != null)
            {
                CB_Class.SelectedItem = plateTolerance.ClassTolerance;
            }
            CB_Class.ItemsSource = tolers.OrderBy(t => t.ID);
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
            if (plateTolerance == null)
            {
                plateTolerance = new PlateTolerance();
            }
            plateTolerance.ClassID = (CB_Class.SelectedItem as ClassTolerance).ID;
            plateTolerance.ClassTolerance = CB_Class.SelectedItem as ClassTolerance;
            plateTolerance.Plane = double.Parse(TB_Plan.Text.Replace('.', ','));
            plateTolerance.Cost = decimal.Parse(TB_Cost.Text.Replace('.', ','));
            DialogResult = true;
        }
        private bool CheckValid()
        {
            if (plateTolerance == null && CB_Class.SelectedIndex == -1)
            {
                Msg.Error("Необходимо выбрать класс");
                return false;
            }
            if (!Elements.DoubleCheckValid(TB_Plan.Text, 0.001, 10000, false))
            {
                Msg.Error("Допуск плоскости должен быть числом в диапазоне от 0.001 до 10000");
                return false;
            }
            if (!Elements.DecimalCheckValid(TB_Cost.Text, 1, null))
            {
                Msg.Error("Цена должна быть больше или равна 1");
                return false;
            }

            return true;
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

