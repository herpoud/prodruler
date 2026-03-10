using prodruler.src;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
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
    /// Логика взаимодействия для WindowRulerToleranceAdd.xaml
    /// </summary>
    public partial class WindowRulerToleranceAdd : Window
    {
        
        public RulerTolerance rulerTolerance;
        public WindowRulerToleranceAdd(List<string> classes, RulerTolerance rulerTolerance)
        {
            InitializeComponent();
            List<ClassTolerance> tolers = MainWindow.db.ClassTolerance.ToList()
                .Where(c => !classes.Contains(c.Class)).ToList();
            if (rulerTolerance == null) // add
            {
                Title += "Добавление";
                BT_Save.Content = "Добавить";
            }
            else
            {
                Title += "Редактирование";
                BT_Save.Content = "Сохранить";
                tolers.Add(rulerTolerance.ClassTolerance);
                TB_Plan.Text = rulerTolerance.Plane.ToString();
                TB_Para.Text = rulerTolerance.Parallel.ToString();
                TB_Perp.Text = rulerTolerance.Perpendicular.ToString();
                TB_Cost.Text = rulerTolerance.Cost.ToString();
            }
            if (rulerTolerance != null)
            {
                CB_Class.SelectedItem = rulerTolerance.ClassTolerance;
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
            if (rulerTolerance == null)
            {
                rulerTolerance = new RulerTolerance();
            }
            rulerTolerance.ClassID = (CB_Class.SelectedItem as ClassTolerance).ID;
            rulerTolerance.ClassTolerance = CB_Class.SelectedItem as ClassTolerance;
            rulerTolerance.Plane = Elements.IntParse(TB_Plan.Text);
            rulerTolerance.Parallel = Elements.IntParse(TB_Para.Text);
            rulerTolerance.Perpendicular = Elements.IntParse(TB_Perp.Text);
            rulerTolerance.Cost = decimal.Parse(TB_Cost.Text.Replace('.', ','));
            DialogResult = true;
        }
        private bool CheckValid()
        {
            if (rulerTolerance == null && CB_Class.SelectedIndex == -1)
            {
                Msg.Error("Необходимо выбрать класс");
                return false;
            }
            if (!Elements.CheckValid(TB_Plan.Text, 0, 10000, true))
            {
                Msg.Error("Допуск плоскости должен быть числом в диапазоне от 0 до 10000");
                return false;
            }
            if (!Elements.CheckValid(TB_Para.Text, 0, 10000, true))
            {
                Msg.Error("Допуск паралелльности должен быть числом в диапазоне от 0 до 10000");
                return false;
            }
            if (!Elements.CheckValid(TB_Perp.Text, 0, 10000, true))
            {
                Msg.Error("Допуск перпендикулярности должен быть числом в диапазоне от 0 до 10000");
                return false;
            }
            if (string.IsNullOrWhiteSpace(TB_Plan.Text) && 
                string.IsNullOrWhiteSpace(TB_Para.Text) && 
                string.IsNullOrWhiteSpace(TB_Perp.Text)) 
            {
                Msg.Error("Хотя бы одно из значений допуска должно быть заполнено");
                return false;
            }
            if (!Elements.DecimalCheckValid(TB_Cost.Text, .0m, null))
            {
                Msg.Error("Цена должна быть положительным числом");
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
