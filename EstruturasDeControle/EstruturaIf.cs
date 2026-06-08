using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle {
    internal class EstruturaIf {
        public static void Executar() {
            /*
            Console.WriteLine("Digite a sua idade:");
            int idade = int.Parse(Console.ReadLine());

            if(idade >= 18) {
                Console.WriteLine("Posso ser preso");
            } else {
                Console.WriteLine("Vou para o reformatório");
            }
            */

            Console.WriteLine("Digite a 1° nota do aluno:");
            double nota = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite a 2° nota do aluno:");
            double nota2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite a 3° nota do aluno:");
            double nota3 = double.Parse(Console.ReadLine());

            double media = (nota + nota2 + nota3) / 3;

            if (media >= 7) {
                Console.WriteLine("Aprovado");
            } else {
                Console.WriteLine("Reprovado");
            }




        }

    }
}
