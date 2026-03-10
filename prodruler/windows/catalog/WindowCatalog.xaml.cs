using prodruler.src;
using prodruler.src.converters;
using prodruler.src.DTO;
using prodruler.windows.catalog.plate;
using prodruler.windows.catalog.ruler;
using prodruler.windows.filters;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace prodruler.windows
{
    /// <summary>
    /// Логика взаимодействия для WindowCatalog.xaml
    /// </summary>
    public partial class WindowCatalog : Window
    {
        FilterRulerType FilterRulerType { get; set; }
        public WindowCatalog()
        {
            InitializeComponent();
            SetMenu();
            TB_UserName.Text = $"{MainWindow.User.Employee.FName} {MainWindow.User.Employee.LName}";
            ChangeVisibilityInAccess();
            ChangeVisibilityGrids("ЛИНЕЙКИ");

            RefreshRulersVariant(); // Линейки
            RefreshPlatesVariant(); // плиты

            List<Material> materials = new List<Material>() { new Material() { Title = "Любой", ID = -1 } };
            materials.AddRange(MainWindow.db.Material.ToList());
            CB_PlateVariant.ItemsSource = materials;
            CB_RulerVariant.ItemsSource = materials;
        }
        public void SetMenu()
        {
            Style menuButtonStyle = (Style)this.FindResource("ButtonMenu");
            Elements.SetMenu(SP_Menu, menuButtonStyle, MainWindow.ButtonMenu_Click);
        }
        public void RefreshRulersVariant()
        {
            LW_RulerVariant.ItemsSource = MainWindow.db.RulerVariant.ToList();
            LW_SourceUpdated(LW_RulerVariant);
        }
        public void RefreshPlatesVariant()
        {
            LW_PlateVariant.ItemsSource = MainWindow.db.PlateVariant.ToList();
            LW_SourceUpdated(LW_PlateVariant);
        }
        public void ChangeVisibilityInAccess()
        {
            Button[] buttons =
            {
                BT_RulerTypeAdd,
                BT_RulerTypeDelete,
                BT_RulerTypeEdit,
                BT_RulerVariantAdd,
                BT_RulerVariantEdit,
                BT_RulerVariantDelete,
                BT_PlateTypeAdd,
                BT_PlateTypeDelete,
                BT_PlateTypeEdit,
                BT_PlateVariantAdd,
                BT_PlateVariantEdit,
                BT_PlateVariantDelete,
            };
            foreach (Button button in buttons)
            {
                button.Visibility = Elements.GetVisibilityFromAccess(button.Name);
            }
        }
        private void ChangeVisibilityGrids(string text)
        {
            bool visRuler = false;
            bool visPlate = false;
            bool visPrism = false;
            Production.Tool? menuTool = Production.GetToolFromName(text);
            switch (menuTool)
            {
                case Production.Tool.Ruler:
                    visRuler = true;
                    if (LW_RulerVariant.SelectedIndex == -1)
                    {
                        LW_RulerVariant.SelectedIndex = 0;
                        LW_RulerVariant_SelectionChanged(null, null);
                        LW_RulerType.SelectedIndex = 0;
                        LW_RulerType_SelectionChanged(null, null);
                    }
                    break;
                case Production.Tool.Plate:
                    visPlate = true;
                    if (LW_PlateVariant.SelectedIndex == -1)
                    {
                        LW_PlateVariant.SelectedIndex = 0;
                        LW_PlateVariant_SelectionChanged(null, null);
                        LW_PlateType.SelectedIndex = 0;
                        LW_PlateType_SelectionChanged(null, null);
                    }
                    break;
                case Production.Tool.Prism:
                    visPrism = true;
                    break;
                default:
                    Msg.Error("Такого инструмента не существует!");
                    break;
            }
            GR_Ruler.Visibility = visRuler ? Visibility.Visible : Visibility.Collapsed;
            GR_Plate.Visibility = visPlate ? Visibility.Visible : Visibility.Collapsed;
            GR_Prism.Visibility = visPrism ? Visibility.Visible : Visibility.Collapsed;
        }
        private void Button_SecondMenu(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            string text = button.Content as string;
            ChangeVisibilityGrids(text);
        }


        private void LW_RulerVariant_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshTypeRuler();
            SearchBox.Text = "";
        }
        private void LW_RulerType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RulerTypeDTO typeDTO = LW_RulerType.SelectedItem as RulerTypeDTO;
            if (typeDTO == null)
            {
                return;
            }
            BR_RulerInfo.Visibility = Visibility.Visible;
            FillRulerInfo(typeDTO.RulerType);
        }
        private void RefreshTypeRuler()
        {
            RulerVariant rulerVariant = LW_RulerVariant.SelectedItem as RulerVariant;
            if (rulerVariant == null) return;
            List<RulerType> rulerTypes = FuncRuler.RefreshRulerType(rulerVariant);
            if (rulerTypes == null) return;
            List<RulerTypeDTO> dtos = new List<RulerTypeDTO>();
            foreach (RulerType type in rulerTypes)
            {
                int count = Elements.CountRulerType(type);
                RulerTypeDTO dTO = new RulerTypeDTO()
                {
                    RulerType = type,
                    Name = type.Name,
                    Count = count == 0 ? "под заказ" : $"{count}",
                };
                dtos.Add(dTO);
            }
            LW_RulerType.ItemsSource = dtos;
            LW_SourceUpdated(LW_RulerType);
        }
        /// <summary>
        /// Заполнение данных информации о типе линейки
        /// </summary>
        /// <param name="rulerType"></param>
        private void FillRulerInfo(RulerType rulerType)
        {
            if (rulerType == null)
            {
                return;
            }
            TB_RulerInfoVariant.Text = rulerType.RulerVariant.Title;
            TB_RulerInfoName.Text = rulerType.Name;
            TB_RulerInfoMaterial.Text = rulerType.RulerVariant.Material.Title;
            string sizes = $"{rulerType.Length} x {rulerType.Width}";
            if (rulerType.Height.HasValue)
            {
                sizes += $" x {rulerType.Height.Value}";
            }
            TB_RulerInfoSizes.Text = sizes;
            TB_RulerInfoWeight.Text = rulerType.Weight.ToString();

            string fullPath = new ImagePathConverter().Convert(rulerType.RulerVariant.Image, null, null, null).ToString();
            IMG_RulerInfoImg.Source = new BitmapImage(new Uri(fullPath));

            List<RulerTolerance> tolerances = MainWindow.db.RulerTolerance.Where(rt => rt.TypeID == rulerType.ID).ToList(); // получаем все классы
            DG_RulerTolerances.ItemsSource = tolerances.OrderBy(t => t.ClassTolerance.ID).ToList();
        }
        private void BT_RulerVariantAdd_Click(object sender, RoutedEventArgs e)
        {
            WindowRulerVariantAdd variantAdd = new WindowRulerVariantAdd(null);
            if (variantAdd.ShowDialog() == true)
            {
                Msg.Success("Успешно добавлено!");
                RefreshRulersVariant();
            }
        }

        private void BT_RulerVariantEdit_Click(object sender, RoutedEventArgs e)
        {
            RulerVariant rulerVariant = LW_RulerVariant.SelectedItem as RulerVariant;
            if (rulerVariant == null)
            {
                Msg.Error("Необходимо выбрать вариант линейки для редактирования!");
                return;
            }
            WindowRulerVariantAdd variantEdit = new WindowRulerVariantAdd(rulerVariant);
            if (variantEdit.ShowDialog() == true)
            {
                Msg.Success("Успешно изменено!");
                RefreshRulersVariant();
            }
        }

        private void BT_RulerVariantDelete_Click(object sender, RoutedEventArgs e)
        {
            RulerVariant rulerVariant = LW_RulerVariant.SelectedItem as RulerVariant;
            if (rulerVariant == null)
            {
                Msg.Error("Необходимо выбрать вариант линейки для удаления!");
                return;
            }
            if (!Msg.Question($"Вы уверены что хотите удалить вариант линейки \"{rulerVariant.Title}\"?"))
            {
                return;
            }
            MainWindow.db.RulerVariant.Remove(rulerVariant);
            try
            {
                MainWindow.db.SaveChanges();
            }
            catch
            {
                List<string> types = MainWindow.db.RulerType.Where(rt => rt.RulerVariant.ID == rulerVariant.ID).Select(rt => rt.Name).ToList();
                Msg.Error($"Ошибка удаления!\n" +
                    $"У данного варианта существуют типы линеек:\n{string.Join("\n", types)}\n" +
                    $"\nПеред удалением, удалите их");
                return;
            }
            RefreshRulersVariant();
            Msg.Success("Успешно удалено!");
        }

        private void BT_RulerTypeAdd_Click(object sender, RoutedEventArgs e)
        {
            RulerVariant rulerVariant = LW_RulerVariant.SelectedItem as RulerVariant;
            if (rulerVariant == null)
            {
                Msg.Error("Необходимо выбрать вариант линейки для добавления типа!");
                return;
            }
            WindowRulerTypeAdd typeAdd = new WindowRulerTypeAdd(rulerVariant, null);
            if (typeAdd.ShowDialog() == true)
            {
                Msg.Success("Успешно добавлено!");
                SearchBox.Text = "";
                SearchBox_TextChanged(sender, null);
                LW_RulerType_SelectionChanged(sender, null);
            }
        }

        private void BT_RulerTypeEdit_Click(object sender, RoutedEventArgs e)
        {
            RulerTypeDTO rulerDTO = LW_RulerType.SelectedItem as RulerTypeDTO;
            if (rulerDTO == null)
            {
                Msg.Error("Необходимо выбрать тип линейки для редактирования!");
                return;
            }
            int index = LW_RulerType.SelectedIndex;
            WindowRulerTypeAdd typeAdd = new WindowRulerTypeAdd(null, rulerDTO.RulerType);
            if (typeAdd.ShowDialog() == true)
            {
                Msg.Success("Успешно изменено!");
                SearchBox_TextChanged(sender, null);
                LW_RulerType.SelectedIndex = index;
                LW_RulerType_SelectionChanged(sender, null);
            }
        }

        private void BT_RulerTypeDelete_Click(object sender, RoutedEventArgs e)
        {
            RulerTypeDTO rulerDTO = LW_RulerType.SelectedItem as RulerTypeDTO;
            if (rulerDTO == null)
            {
                Msg.Error("Необходимо выбрать тип линейки для редактирования!");
                return;
            }
            if (!Msg.Question($"Вы уверены что хотите удалить тип линейки \"{rulerDTO.Name}\"?"))
                return;
            List<RulerTolerance> tolerances = MainWindow.db.RulerTolerance.Where(rt => rt.TypeID == rulerDTO.RulerType.ID).ToList();
            MainWindow.db.RulerTolerance.RemoveRange(tolerances);
            MainWindow.db.RulerType.Remove(rulerDTO.RulerType);
            try
            {
                MainWindow.db.SaveChanges();
                Msg.Success("Успешно изменено!");
                SearchBox_TextChanged(sender, null);
                LW_RulerType_SelectionChanged(sender, null);
            }
            catch (Exception ex)
            {
                Msg.Error($"Ошибка при удалении {rulerDTO.Name}:\n{ex.Message}");
            }
        }

        private void BT_RulerTypeFilter_Click(object sender, RoutedEventArgs e)
        {
            WindowFilterRulerType filter = new WindowFilterRulerType(FilterRulerType);
            if (filter.ShowDialog() == true)
            {
                FilterRulerType = filter.FilterRulerType;
                if (FilterRulerType != null)
                {
                    RefreshTypeRuler();
                    SearchBox_TextChanged(sender, null);
                    LW_RulerType_SelectionChanged(sender, null);
                    List<RulerTypeDTO> types = LW_RulerType.ItemsSource as List<RulerTypeDTO>;
                    if (FilterRulerType.Material != null)
                    {
                        types = types.Where(t => t.RulerType.RulerVariant.MaterialID == FilterRulerType.Material.ID).ToList();
                    }
                    if (FilterRulerType.MinLength.HasValue)
                    {
                        types = types.Where(t => t.RulerType.Length >= FilterRulerType.MinLength.Value).ToList();
                    }
                    if (FilterRulerType.MaxLength.HasValue)
                    {
                        types = types.Where(t => t.RulerType.Length <= FilterRulerType.MaxLength.Value).ToList();
                    }
                    if (FilterRulerType.WeightMax != 0)
                    {
                        types = types.Where(t => t.RulerType.Weight <= FilterRulerType.WeightMax).ToList();
                    }
                    if (FilterRulerType.MinPrice.HasValue || FilterRulerType.MaxPrice.HasValue)
                    { // фильтры на цену
                        foreach (RulerTypeDTO type in types)
                        {
                            type.MaxPrice = type.RulerType.RulerTolerance.Max(rt => rt.Cost);
                            type.MinPrice = type.RulerType.RulerTolerance.Min(rt => rt.Cost);
                        }
                        if (FilterRulerType.MinPrice.HasValue)
                        {
                            types = types.Where(t => t.MaxPrice >= FilterRulerType.MinPrice.Value).ToList();
                        }
                        if (FilterRulerType.MaxPrice.HasValue)
                        {
                            types = types.Where(t => t.MinPrice <= FilterRulerType.MaxPrice.Value).ToList();
                        }
                    }
                    LW_RulerType.ItemsSource = types;
                }
                else
                {
                    RefreshTypeRuler();
                    SearchBox_TextChanged(sender, null);
                    LW_RulerType_SelectionChanged(sender, null);
                }
            }
        }

        /// <summary>
        /// Поисковая строка
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(SearchBox.Text))
            {
                SearchBoxPrompt.Text = "";
                if (string.IsNullOrWhiteSpace(SearchBox.Text))
                {
                    RefreshTypeRuler();
                    return;
                }
            }
            else
            {
                SearchBoxPrompt.Text = "Поиск";
                RefreshTypeRuler();
                return;
            }
            string search = SearchBox.Text.Trim().ToLower();
            List<RulerTypeDTO> rulerTypes = LW_RulerType.ItemsSource as List<RulerTypeDTO>;
            rulerTypes = rulerTypes.Where(rt =>
                rt.Name.Trim().ToLower().Contains(search)
            ).ToList();
            LW_RulerType.ItemsSource = rulerTypes;
        }

        private void BT_PlateVariantAdd_Click(object sender, RoutedEventArgs e)
        {
            WindowPlateVariantAdd variantAdd = new WindowPlateVariantAdd(null);
            if (variantAdd.ShowDialog() == true)
            {
                Msg.Success("Успешно добавлено!");
                RefreshPlatesVariant();
            }
        }

        private void BT_PlateVariantEdit_Click(object sender, RoutedEventArgs e)
        {
            PlateVariant plateVariant = LW_PlateVariant.SelectedItem as PlateVariant;
            if (plateVariant == null)
            {
                Msg.Error("Необходимо выбрать вариант исполнения для редактирования!");
                return;
            }
            WindowPlateVariantAdd variantEdit = new WindowPlateVariantAdd(plateVariant);
            if (variantEdit.ShowDialog() == true)
            {
                Msg.Success("Успешно изменено!");
                RefreshPlatesVariant();
            }
        }

        private void BT_PlateVariantDelete_Click(object sender, RoutedEventArgs e)
        {
            PlateVariant plateVariant = LW_PlateVariant.SelectedItem as PlateVariant;
            if (plateVariant == null)
            {
                Msg.Error("Необходимо выбрать вариант исполнения для удаления!");
                return;
            }
            if (!Msg.Question($"Вы уверены что хотите удалить вариант линейки \"{plateVariant.Title}\"?"))
            {
                return;
            }
            MainWindow.db.PlateVariant.Remove(plateVariant);
            try
            {
                MainWindow.db.SaveChanges();
            }
            catch
            {
                List<string> types = MainWindow.db.PlateType.Where(rt => rt.PlateVariant.ID == plateVariant.ID).Select(rt => $"{rt.Width} x {rt.Length}").ToList();
                Msg.Error($"Ошибка удаления!\n" +
                    $"У данного варианта существуют типы плит:\n{string.Join("\n", types)}\n" +
                    $"\nПеред удалением, удалите их");
                return;
            }
            RefreshPlatesVariant();
            Msg.Success("Успешно удалено!");
        }

        private void BT_PlateTypeAdd_Click(object sender, RoutedEventArgs e)
        {
            PlateVariant plateVariant = LW_PlateVariant.SelectedItem as PlateVariant;
            if (plateVariant == null)
            {
                Msg.Error("Необходимо выбрать вариант исполнения для добавления типа!");
                return;
            }
            WindowPlateTypeAdd typeAdd = new WindowPlateTypeAdd(plateVariant, null);
            if (typeAdd.ShowDialog() == true)
            {
                Msg.Success("Успешно добавлено!");
                PlateSearchBox.Text = "";
                PlateSearchBox_TextChanged(sender, null);
                LW_PlateType_SelectionChanged(sender, null);
            }
        }

        private void BT_PlateTypeEdit_Click(object sender, RoutedEventArgs e)
        {
            PlateTypeDTO plateDTO = LW_PlateType.SelectedItem as PlateTypeDTO;
            if (plateDTO == null)
            {
                Msg.Error("Необходимо выбрать тип плиты для редактирования!");
                return;
            }
            int index = LW_PlateType.SelectedIndex;
            WindowPlateTypeAdd typeAdd = new WindowPlateTypeAdd(null, plateDTO.PlateType);
            if (typeAdd.ShowDialog() == true)
            {
                Msg.Success("Успешно изменено!");
                PlateSearchBox_TextChanged(sender, null);
                LW_PlateType.SelectedIndex = index;
                LW_PlateType_SelectionChanged(sender, null);
            }
        }

        private void BT_PlateTypeDelete_Click(object sender, RoutedEventArgs e)
        {
            PlateTypeDTO plateDTO = LW_PlateType.SelectedItem as PlateTypeDTO;
            if (plateDTO == null)
            {
                Msg.Error("Необходимо выбрать тип плиты для редактирования!");
                return;
            }
            if (!Msg.Question($"Вы уверены что хотите удалить тип плиты \"{plateDTO.Name}\"?"))
                return;
            List<PlateTolerance> tolerances = MainWindow.db.PlateTolerance.Where(rt => rt.PlateTypeID == plateDTO.PlateType.ID).ToList();
            MainWindow.db.PlateTolerance.RemoveRange(tolerances);
            MainWindow.db.PlateType.Remove(plateDTO.PlateType);
            try
            {
                MainWindow.db.SaveChanges();
                Msg.Success("Успешно изменено!");
                PlateSearchBox_TextChanged(sender, null);
                LW_PlateType_SelectionChanged(sender, null);
            }
            catch (Exception ex)
            {
                Msg.Error($"Ошибка при удалении {plateDTO.Name}:\n{ex.Message}");
            }
        }
        private void RefreshTypePlate()
        {
            PlateVariant plateVariant = LW_PlateVariant.SelectedItem as PlateVariant;
            if (plateVariant == null)
                return;
            List<PlateType> plateTypes = MainWindow.db.PlateType.Where(pt => pt.PlateVariant.ID == plateVariant.ID).ToList();
            List<PlateTypeDTO> dtos = new List<PlateTypeDTO>();
            foreach (PlateType type in plateTypes)
            {
                int count = Elements.CountPlateType(type);
                PlateTypeDTO dTO = new PlateTypeDTO()
                {
                    PlateType = type,
                    Name = $"{type.Width} x {type.Length}",
                    Count = count == 0 ? "под заказ" : $"{count}",
                };
                dtos.Add(dTO);
            }
            LW_PlateType.ItemsSource = dtos;
            LW_SourceUpdated(LW_PlateType);
        }
        private void LW_PlateVariant_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshTypePlate();
            SearchBox.Text = "";
        }
        private void LW_PlateType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            PlateTypeDTO typeDTO = LW_PlateType.SelectedItem as PlateTypeDTO;
            if (typeDTO == null)
            {
                return;
            }
            BR_PlateInfo.Visibility = Visibility.Visible;
            FillPlateInfo(typeDTO.PlateType);
        }
        private void FillPlateInfo(PlateType plateType)
        {
            if (plateType == null)
            {
                return;
            }
            TB_PlateInfoVariant.Text = plateType.PlateVariant.Title;
            TB_PlateInfoName.Text = $"{plateType.Width} x {plateType.Length}";
            TB_PlateInfoMaterial.Text = plateType.PlateVariant.Material.Title;
            TB_PlateInfoSizes.Text = $"{plateType.Width} x {plateType.Length} x {plateType.Height}";
            TB_PlateInfoWeight.Text = plateType.Weight.ToString();

            string fullPath = new ImagePathConverter().Convert(plateType.PlateVariant.Image, null, null, null).ToString();
            IMG_PlateInfoImg.Source = new BitmapImage(new Uri(fullPath));

            List<PlateTolerance> tolerances = MainWindow.db.PlateTolerance.Where(rt => rt.PlateTypeID == plateType.ID).ToList(); // получаем все классы
            DG_PlateTolerances.ItemsSource = tolerances.OrderBy(t => t.Plane).ToList();
        }
        private void CB_PlateVariant_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Material material = CB_PlateVariant.SelectedItem as Material;
            if (material == null || material.ID == -1)
            {
                LW_PlateVariant.ItemsSource = MainWindow.db.PlateVariant.ToList();
            }
            else
            {
                LW_PlateVariant.ItemsSource = MainWindow.db.PlateVariant.Where(pt => pt.MateialID == material.ID).ToList();
            }
            LW_SourceUpdated(LW_PlateVariant);
        }
        private void LW_SourceUpdated(ListView lw)
        {
            var list = lw.ItemsSource as IEnumerable<object>;
            if (list == null || !list.Any())
            {
                lw.Visibility = Visibility.Collapsed;
            }
            else
            {
                lw.Visibility = Visibility.Visible;
            }
        }
        private void BT_PlateTypeFilter_Click(object sender, RoutedEventArgs e)
        {

        }
        
        private void PlateSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(PlateSearchBox.Text))
            {
                PlateSearchBoxPrompt.Text = "";
                if (string.IsNullOrWhiteSpace(PlateSearchBox.Text))
                {
                    RefreshTypePlate();
                    return;
                }
            }
            else
            {
                PlateSearchBoxPrompt.Text = "Поиск";
                RefreshTypePlate();
                return;
            }
            string search = PlateSearchBox.Text.Trim().ToLower();
            List<PlateTypeDTO> plateTypes = LW_PlateType.ItemsSource as List<PlateTypeDTO>;
            plateTypes = plateTypes.Where(rt =>
                rt.Name.Trim().ToLower().Contains(search)
            ).ToList();
            LW_PlateType.ItemsSource = plateTypes;
        }

        private void BT_PlateTolerances_Click(object sender, RoutedEventArgs e)
        {

        }

        private void CB_RulerVariant_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Material material = CB_RulerVariant.SelectedItem as Material;
            if (material == null || material.ID == -1)
            {
                LW_RulerVariant.ItemsSource = MainWindow.db.RulerVariant.ToList();
            }
            else
            {
                LW_RulerVariant.ItemsSource = MainWindow.db.RulerVariant.Where(pt => pt.MaterialID == material.ID).ToList();
            }
            LW_SourceUpdated(LW_RulerVariant);
        }

        private void BT_RulerAddOrder_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BT_Exit_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Logout(this);
        }
    }
    
}
