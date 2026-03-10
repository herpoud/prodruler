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

namespace prodruler.windows.filters
{
    /// <summary>
    /// Логика взаимодействия для WindowFilterRulerType.xaml
    /// </summary>
    public partial class WindowFilterRulerType : Window
    {
        public FilterRulerType FilterRulerType { get; set; }
        bool isAdd = false;
        bool isEdit = true;
        public WindowFilterRulerType(FilterRulerType filterRulerType)
        {
            InitializeComponent();
            List<Material> materials = new List<Material>() { new Material() { Title = "Любой", ID = -1 } };
            materials.AddRange(MainWindow.db.Material.ToList());
            CB_Material.ItemsSource = materials;
            CB_Material.SelectedIndex = 0;
            WeightSlider.Maximum = MainWindow.db.RulerType.Max(rt => rt.Weight);
            WeightSlider.Value = WeightSlider.Maximum;
            FilterRulerType = filterRulerType;

            if (FilterRulerType == null) // add
            {
                FilterRulerType = new FilterRulerType();
                isAdd = true;
                isEdit = false;
                BT_Clear.Visibility = Visibility.Collapsed;
            }
            else // edit filter
            {
                if (filterRulerType.Material != null)
                {
                    CB_Material.SelectedItem = filterRulerType.Material;
                }
                else
                {
                    CB_Material.SelectedIndex = 0;
                }
                TB_LengthMax.Text = filterRulerType.MaxLength.HasValue ? filterRulerType.MaxLength.Value.ToString() : "";
                TB_LengthMin.Text = filterRulerType.MinLength.HasValue ? filterRulerType.MinLength.Value.ToString() : "";
                TB_Max.Text = filterRulerType.MaxPrice.HasValue ? filterRulerType.MaxPrice.Value.ToString() : "";
                TB_Min.Text = filterRulerType.MinPrice.HasValue ? filterRulerType.MinPrice.Value.ToString() : "";
                WeightSlider.Value = FilterRulerType.WeightMax;
            }
            
        }

        private void BT_Claim_Click(object sender, RoutedEventArgs e)
        {
            if (CB_Material.SelectedIndex == 0)
            {
                FilterRulerType.Material = null;
            }
            else
            {
                FilterRulerType.Material = CB_Material.SelectedItem as Material;
            }
            if (!Elements.CheckValid(TB_LengthMin.Text, 0, null, true))
            {
                Msg.Error("Длина должна быть положительным числом!");
                return;
            }
            if (!Elements.CheckValid(TB_LengthMin.Text, 0, null, true))
            {
                Msg.Error("Длина должна быть положительным числом!");
                return;
            }
            if (!Elements.CheckValid(TB_Min.Text, 0, null, true))
            {
                Msg.Error("Цена должна быть положительным числом!");
                return;
            }
            if (!Elements.CheckValid(TB_Max.Text, 0, null, true))
            {
                Msg.Error("Цена должна быть положительным числом!");
                return;
            }
            FilterRulerType.MinLength = Elements.IntParse(TB_LengthMin.Text);
            FilterRulerType.MaxLength = Elements.IntParse(TB_LengthMax.Text);
            FilterRulerType.WeightMax = WeightSlider.Value;
            FilterRulerType.MinPrice = Elements.IntParse(TB_Min.Text);
            FilterRulerType.MaxPrice = Elements.IntParse(TB_Max.Text);
            DialogResult = true;
        }

        private void BT_Clear_Click(object sender, RoutedEventArgs e)
        {
            if (isEdit)
            {
                FilterRulerType = null;
                DialogResult = true;
            }
        }
    }
}
