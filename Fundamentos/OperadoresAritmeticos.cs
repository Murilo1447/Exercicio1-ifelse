using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos {
    internal class OperadoresAritmeticos {
        public static void Executar() { 
            /*
        Console.WriteLine("Digite um numero:");
            double n1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite outro Número:");
            double n2 = double.Parse(Console.ReadLine());

            double total = n1 + n2;
            Console.WriteLine(total);




            Console.WriteLine("Digite a base:");
            double base1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite a altura:");
            double altura = double.Parse(Console.ReadLine());

            double area = (base1 * altura) / 2;
            Console.WriteLine(area);
            */

            int a = 10;
            int b = 20;
            int c = 42;
            int d = 14;

            Console.WriteLine(c>= b);
            Console.WriteLine(d < b);

            Console.WriteLine(a == b && d <= b);
            // F  e V = F
            Console.WriteLine(a > c || c != d);
            // F ou V = V



        }
    }
}
