using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CursoCSharp.Fundamentos {
    internal class Exercicio1 {

        public static void Executar() {

            const int Convocados = 26;

            Console.WriteLine("Digite o Nome do Jogador:");
            string nome = Console.ReadLine( );

            Console.WriteLine("Digite a idade do Jogador");
            int idade = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite a Camisa do Jogador");
            int camisa = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o Salário mensal do Jogador");
            uint salario = uint.Parse(Console.ReadLine());

            Console.WriteLine("Digite a Quantidade de Gols marcados na temporada:");
            int gols = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o Data de nascimento do Jogador:");
            DateOnly DataNascimento = DateOnly.Parse(Console.ReadLine());

            Console.WriteLine("Ganhou quantas copas do mundo campeão?");
            int copas = int.Parse(Console.ReadLine());

            Console.WriteLine("O nome do jogador é: " + nome);
            Console.WriteLine("A idade do jogador é: " + idade);
            Console.WriteLine("A camisa do jogador é: " + camisa);
            Console.WriteLine("O salário do jogador é: " + salario);
            Console.WriteLine("A quantidade de gols marcados na temporada é: " + gols);
            Console.WriteLine("O data de nascimento do jogador é: " + DataNascimento);
            Console.WriteLine("O jogador ganhou " + copas + " copas do mundo.");
            Console.WriteLine("Foram convocados um total de " + Convocados + " jogadores.");


            int salarioAnual = (int)salario * 12;
            Console.WriteLine("O salário anual do jogador é: " + salarioAnual.ToString("C"));
            Console.WriteLine("O salario anual arredondado é: " + salarioAnual.ToString("F1"));




        }

    }
}
