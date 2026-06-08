using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos {
    internal class LendoDados {
        public static void Executar() {
            Console.WriteLine("Digite o seu CVV:");
            int codigo = int.Parse(Console.ReadLine());

            Console.WriteLine($"O cvv do cartão é {codigo}");

            //formatando numeros
            double valor = 67.67676677;
            Console.WriteLine(valor.ToString("F1"));
            // Formato monetário
            Console.WriteLine(valor.ToString("C")); 
            //Formatando do Jeito que voce quiser
            Console.WriteLine(valor.ToString("#.###"));
            //porcentagem
            Console.WriteLine(valor.ToString("P"));


        }
    }
}
