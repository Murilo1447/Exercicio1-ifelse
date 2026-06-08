using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Exercicios {
    internal class IfElse {
        public static void Executar() {

            /* Exercico 1
            Console.WriteLine("Quantos gols o jogador marcou?");
            int gols = int.Parse(Console.ReadLine());

            if (gols <= 4) {
                Console.WriteLine("Não classificado");
            }else if (gols >=5 && gols <=9) {
                Console.WriteLine("Reserva");
            }else if (gols >=10) {
                Console.WriteLine("Titular");
            }
            */

            /* Exercicio 2
            Console.WriteLine("O jogador pode jogar?");
            Console.WriteLine("Digite a idade do jogador:");
            int idade = int.Parse(Console.ReadLine());


            if (idade >= 18 && idade <= 40) {
                Console.WriteLine("O jogador tem lesão?(s/n)");
                string lesao = Console.ReadLine().ToLower();
                if (lesao == "s") {
                    Console.WriteLine("Aguardando recuperação");
                } else if (lesao == "n") {
                    Console.WriteLine("O jogador pode jogar");
                }




            } else {
                Console.WriteLine("O jogador não pode jogar");
            }
            */

            /* Exercicio 3
            int ingresso = 120;
            Console.WriteLine("Digite o seu nome;");
            string nome = Console.ReadLine();

            Console.WriteLine("Qual é a quantidade de ingressos desejada?");
            int ingressos = int.Parse(Console.ReadLine());

            int valor = ingressos * ingresso;
            if (ingressos > 5) {
                Console.WriteLine("Desconto aplicado!");
                int desconto = (int)(valor * 0.1);
                Console.WriteLine($"O valor total é: {valor}");
                Console.WriteLine($"O desconto é de: {desconto}");
                Console.WriteLine($"Valor com desconto: {valor - desconto}");
            }else {
                Console.WriteLine("Sem desconto aplicado.");
                Console.WriteLine($"Valor total: {valor}");
            }
            */

            /*  Exercicio 4
            Console.WriteLine("Quantos pontos a Seleção fez?");
            int pontos = int.Parse(Console.ReadLine());

            if (pontos <= 3) {

                Console.WriteLine("A seleção está eliminada da copa do mundo");
            } else if (pontos >= 4 && pontos <= 6) {
                Console.WriteLine("Qual foi o saldo de gols da seleção?");
                int saldoGols = int.Parse(Console.ReadLine());
                if (saldoGols >= 3) {
                    Console.WriteLine("A seleção está classificada para a próxima fase");
                } else {
                    Console.WriteLine("A seleção está na repescagem");
                }
            } else if (pontos >= 7) {
                Console.WriteLine("A seleção está classificada para a próxima fase diretamente");

            }
            */

            /* Exercicio 5
            Console.WriteLine("Quantos o chutes o jogador deu?");
            int chutes = int.Parse(Console.ReadLine());

            Console.WriteLine("Quantos gols o jogador marcou?");
            int gols = int.Parse(Console.ReadLine());

            int aproveitamento = (int)((double)gols / chutes * 100);

            if (aproveitamento <= 20) {
                Console.WriteLine($"O jogador tem um aproveitamento de {aproveitamento}% (ruim)");
            } else if (aproveitamento <= 50) {
                Console.WriteLine($"O jogador tem um aproveitamento de {aproveitamento}% (bom)");
            } else {
                Console.WriteLine($"O jogador tem um aproveitamento de {aproveitamento}% (muito bom)");
            }
            */

            /* Exercicio 6
            double precoCamisa = 199.90;
            Console.WriteLine("Qual é a quantidade de camisas?");
            int camisas = int.Parse(Console.ReadLine());
            double valorTotal = camisas * precoCamisa;

            if (camisas <= 2) {
                Console.WriteLine("Sem desconto");
                Console.WriteLine($"Valor total: {valorTotal}");

            } else if (camisas <= 5) { 
                double desconto = valorTotal * 0.05;
                Console.WriteLine($"Desconto de 5% aplicado: {desconto}");
                Console.WriteLine($"Valor com desconto: {valorTotal - desconto}");
            } else {
                double desconto = valorTotal * 0.10;
                Console.WriteLine($"Desconto de 10% aplicado: {desconto}");
                Console.WriteLine($"Valor com desconto: {valorTotal - desconto}");
            }
            */

            /* Exercicio 7
            Console.WriteLine("Digite a sua idade: ");
            int idade = int.Parse(Console.ReadLine());

            

            if (idade >=18 && idade <= 35) {
                Console.WriteLine("Digite a quantidade de gols: ");
                int gols = int.Parse(Console.ReadLine());
                if (gols >= 20) {
                    Console.WriteLine("Jogador convocado, parabens!");
                } else {
                    Console.WriteLine("O jogador está na lista de espera");
                }
            } else {
                Console.WriteLine("Não convocado (idade insuficiente)");
            }
            */


            Console.WriteLine("Digite o seu nome: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite a sua idade: ");
            int idade = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite a quantidade de gols: ");
            int gols = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite a Quantidade de Assistências: ");
            int assistencias = int.Parse(Console.ReadLine());

            int pontuacao = (gols * 5) + (assistencias * 3);

            if (pontuacao >= 100) {
                Console.WriteLine($"O jogador {nome} é a Lenda da Copa");

            } else if (pontuacao >= 50) {
                Console.WriteLine($"O jogador {nome} é um craque");
            } else if (pontuacao >= 20) {
                Console.WriteLine($"O jogador {nome} é um bom jogador");
            } else {
                Console.WriteLine($"O jogador {nome} é um reserva");
            }




        }
    }
}
