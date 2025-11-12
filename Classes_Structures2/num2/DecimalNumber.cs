using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_Structures2.num1
{
    public struct DecimalNumber
    {
        public int Value { get; set; }

        public DecimalNumber(int value)
        {
            Value = value;
        }

        public string Binary()
        {
            return Convert.ToString(Value, 2);
        }

        public string Octal()
        {
            return Convert.ToString(Value, 8);
        }

        public string Hexadecimal()
        {
            return Convert.ToString(Value, 16).ToUpper();
        }

        public void Show()
        {
            Console.WriteLine($"Десятичное число: { Value }");
            Console.WriteLine($"Двоичное число: { Binary() }");
            Console.WriteLine($"Восьмеричное число: { Octal() }");
            Console.WriteLine($"Шестнадцатеричное число: { Hexadecimal() }");

        }
    }
}
