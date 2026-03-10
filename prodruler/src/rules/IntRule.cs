using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace prodruler.src.rules
{
    internal class IntRule :ValidationRule
    {
        private int min = 0;
        public int Min
        {
            get { return min; }
            set { min = value; }
        }
        private int max = int.MaxValue;
        public int Max
        {
            get { return max; }
            set { max = value; }
        }
        private string name = string.Empty;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        private bool isNullable = true;
        public bool IsNullable
        {
            get { return isNullable; }
            set { isNullable = value; }
        }

        public override ValidationResult Validate(object obj, CultureInfo ci)
        {
            int value;
            string input = (string)obj;
            if (IsNullable == true && string.IsNullOrWhiteSpace(input))
            {
                obj = null;
                return new ValidationResult(true, null);
            }
            try
            {
                value = int.Parse(input);
            }
            catch
            {
                return new ValidationResult(false, $"В поле {Name}: Значение должно быть числом");
            }
            if (value < Min || value > Max)
            {
                return new ValidationResult(false, $"В поле {Name}: Значение должно входить в диапазон от {Min} до {Max}");
            }
            else
            {
                return new ValidationResult(true, null);
            }
        }
        /* <TextBox Grid.Row="1" Grid.Column="3">
                <TextBox.Text>
                    <Binding Path="Perpendicular">
                        <Binding.ValidationRules>
                            <rules:IntRule IsNullable="True" Name="Перпендикуляр" Min="0"/>
                        </Binding.ValidationRules>
                    </Binding>
                </TextBox.Text>
            </TextBox>

        StringBuilder errors = new StringBuilder();
            if (!Elements.CheckValid(errors, GR_Main))
            {
                Msg.Error(errors.ToString());
                return;
            }
         */
    }
}
