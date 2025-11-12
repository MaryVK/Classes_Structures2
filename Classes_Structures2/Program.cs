using Classes_Structures2.num1;
using Classes_Structures2.num3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_Structures2
{
    class Program
    {
        static void Main(string[] args)
        {

            //   1


            Vector vec1 = new Vector(2, 12, 7);
            Vector vec2 = new Vector(3, 2, 16);

            Console.Write("Вектор 1: ");
            vec1.Show();

            Console.Write("Вектор 2: ");
            vec2.Show();

            Vector sum = vec1.Sum(vec2);
            Console.Write("Сумма векторов: ");
            sum.Show();

            Vector subst = vec1.Substruct(vec2);

            Vector mult1 = vec1.Multiply(4);
            Console.Write("Произведение вектора 1 на 4: ");
            mult1.Show();

            Vector mult2 = vec2.Multiply(4);
            Console.Write("Произведение вектора 2 на 4: ");
            mult2.Show();


            //    2

            DecimalNumber num1 = new DecimalNumber(23);
            DecimalNumber num2 = new DecimalNumber(98);
            DecimalNumber num3 = new DecimalNumber(12);

            num1.Show();
            num2.Show();
            num3.Show();


            //    3

            RGBColor color = new RGBColor(134, 128, 142);
            Console.WriteLine(color.Hex());
            Console.WriteLine(color.HSL());
            Console.WriteLine(color.CMYK());
        }
    }
}
