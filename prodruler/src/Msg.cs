using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace prodruler.src
{
    internal class Msg
    {
        public static void Success(string s)
        {
            MessageBox.Show(s, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        public static void Error(string s)
        {
            MessageBox.Show(s, "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        public static bool Question(string s)
        {
            return MessageBox.Show(s, "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }
        public static void Info(string s)
        {
            MessageBox.Show(s, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        public static bool QuestionExit()
        {
            return Msg.Question("Вы уверены что хотите выйти?\nНесохраненные данные будут удалены!");
        }
    }
}
