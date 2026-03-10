using prodruler.windows;
using prodruler.windows.client;
using prodruler.windows.production;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace prodruler.src
{
    internal class Elements
    {
        public static prodruler_bdEntities db;
        static Elements()
        {
            db = MainWindow.db;
        }
        /// <summary>
        /// Получение списка кнопок меню в соответствии с правилами доступа
        /// </summary>
        /// <param name="menuButtonStyle">Стиль устанавливающийся для кнопок меню</param>
        /// <param name="click">Метод для обработки нажатия</param>
        /// <returns>Список кнопок меню</returns>
        public static List<Button> GetMenuButton(Style menuButtonStyle, RoutedEventHandler click)
        {
            List<string> nameAccesses;
            if (MainWindow.User.RoleID == 1)
            {
                nameAccesses = db.AccessTable.Select(at => at.Access).Select(at => at.Name).ToList();
            }
            else
            {
                nameAccesses = db.AccessTable.Where(at => at.RoleID == MainWindow.User.RoleID).Select(at => at.Access).Select(at => at.Name).ToList();

            }
            if (!nameAccesses.Any())
            {
                return null;
            }
            IEnumerable<KeyValuePair<string, string>> accessButton = MenuTarget.Where(mt => nameAccesses.Contains(mt.Key));
            List<Button> buttons = new List<Button>();
            if (!accessButton.Any())
            {
                return null;
            }
            foreach (KeyValuePair<string, string> pair in accessButton)
            {
                Button button = new Button
                {
                    Name = pair.Key,
                    Content = pair.Value,
                    Style = menuButtonStyle,
                };
                button.Click += click;
                buttons.Add(button);
            }
            return buttons;
        }
        public static void SetMenu(StackPanel menu, Style menuButtonStyle, RoutedEventHandler click)
        {
            if (menu == null || click == null) 
            {
                return;
            }
            List<Button> buttons = GetMenuButton(menuButtonStyle, click);
            foreach (Button button in buttons)
            {
                menu.Children.Add(button);
            }
        }
        public static Window GetWindowFromName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }
            switch (name)
            {
                case "WindowProduction": return new WindowProduction();
                case "WindowCatalog": return new WindowCatalog();
                case "WindowScraper": return new WindowCatalog();
                case "WindowClient": return new WindowClient();
                default: return null;
            }
        }

        public static Dictionary<string, string> ElementTarget = new Dictionary<string, string>
        {
            // для типов линеек
            { "BT_RulerTypeAdd", "CreateTypeRuler" },
            { "BT_RulerTypeEdit", "EditTypeRuler" },
            { "BT_RulerTypeDelete", "DeleteTypeRuler" },

            // для вариантов линеек
            { "BT_RulerVariantAdd", "CreateVariantRuler" },
            { "BT_RulerVariantEdit", "EditVariantRuler" },
            { "BT_RulerVariantDelete", "DeleteVariantRuler" },

            // для типов плит
            { "BT_PlateTypeAdd", "CreateTypePlate" },
            { "BT_PlateTypeEdit", "EditTypePlate" },
            { "BT_PlateTypeDelete", "DeleteTypePlate" },

            // для вариантов плит
            { "BT_PlateVariantAdd", "CreateVariantPlate" },
            { "BT_PlateVariantEdit", "EditVariantPlate" },
            { "BT_PlateVariantDelete", "DeleteVariantPlate" },

            // для клиентов
            { "BT_ClientAdd", "CreateClient" },
            { "BT_ClientEdit", "EditClient" },
            { "BT_ClientDelete", "DeleteClient" },

        };
        public static Dictionary<string, string> MenuTarget = new Dictionary<string, string>
        {
            // для пунктов меню
            { "WindowProduction", "Производство" },
            { "WindowCatalog", "Каталог" },
            { "WindowScraper", "Шабровка" },
            { "WindowClient", "Клиенты" },
        };
        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public static bool CheckAccessElement(string target)
        {
            if (MainWindow.User == null)
                return false;
            if (MainWindow.User.RoleID == 1) // if admin
                return true;
            if (string.IsNullOrEmpty(target))
                return false;
            
            Access access = db.AccessTable.FirstOrDefault(at => at.Access.Name == target && at.RoleID == MainWindow.User.RoleID)?.Access;
            return access != null;
        }
        /// <summary>
        /// Получить видимость элемента в зависимости от доступа к нему
        /// </summary>
        /// <param name="nameElement"></param>
        /// <returns></returns>
        public static Visibility GetVisibilityFromAccess(string nameElement)
        {
            if (!ElementTarget.ContainsKey(nameElement)) // ищем элемент в правилах, если
                                                         // элемент не подчиняется никакому правилу, значит он доступен всем
            {
                return Visibility.Visible;
            }
            string access = ElementTarget.First(et => et.Key == nameElement).Value; // по названию элемента находим его правило
            return CheckAccessElement(access) ? Visibility.Visible : Visibility.Collapsed; // в зависимости от доступа к правилу, возвращаем видимость
        }
        public static bool CheckValid(StringBuilder sb, DependencyObject dp)
        {
            bool result = true;
            foreach (object child in LogicalTreeHelper.GetChildren(dp))
            {
                TextBox box = child as TextBox;
                if (box == null) continue;

                if (Validation.GetHasError(box))
                {
                    result = false;
                    foreach (ValidationError error in Validation.GetErrors(box))
                    {
                        sb.Append(error.ErrorContent.ToString());
                        sb.Append("\r\n");
                    }
                }
                result = result && CheckValid(sb, box);
            }
            return result;
        }
        public static bool CheckValid(string input, int? min, int? max, bool isNullable = false)
        {
            if (isNullable && string.IsNullOrWhiteSpace(input))
            {
                return true;
            }
            bool result = int.TryParse(input, out int value);
            if (min.HasValue && result)
                result = value >= min.Value;
            if (max.HasValue && result)
                result = value <= max.Value;
            return result;
        }
        public static bool DoubleCheckValid(string input, double? min, double? max, bool isNullable = false)
        {
            if (isNullable && string.IsNullOrWhiteSpace(input))
            {
                return true;
            }
            input = input.Replace('.', ',');
            bool result = double.TryParse(input, out double value);
            if (min.HasValue && result)
                result = value >= min.Value;
            if (max.HasValue && result)
                result = value <= max.Value;
            return result;
        }
        public static bool DecimalCheckValid(string input, decimal? min, decimal? max, bool isNullable = false)
        {
            if (isNullable && string.IsNullOrWhiteSpace(input))
            {
                return true;
            }
            input = input.Replace('.', ',');
            bool result = decimal.TryParse(input, out decimal value);
            if (min.HasValue && result)
                result = value >= min.Value;
            if (max.HasValue && result)
                result = value <= max.Value;
            return result;
        }
        public static int? IntParse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }
            return int.Parse(input);
        }
        public static int CountRulerType(RulerType rulerType)
        {
            return db.Ruler.Where(r => r.TypeID == rulerType.ID).Count();
        }
        public static int CountPlateType(PlateType plateType)
        {
            return db.Plate.Where(r => r.TypeID == plateType.ID).Count();
        }
    }
}
