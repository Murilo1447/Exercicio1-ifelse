using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos {
    internal class VariaveisEConstantes {
        public static void Executar() {
            //Variavel
            double raio = 4.5;
           //Constante
           const double pi = 3.14;

            double area = pi * raio * raio;
            int idade = 30;
            bool temGato = false;

            var nome = "Neymar";

            byte idadeNeymar = 34; // 0 a 255
            sbyte saldo = -10; // -128 a 127
            uint SalarioNeymar = 1000000000; // 0 a 4,294,967,295
            long SalarioRealNeymar = 10000000000; // -9,223,372,036,854,775,808 a 9,223,372,036,854,775,807
            ulong salarioRealVerdadeiroNeymar = 100000000000; // 0 a 18,446,744,073,709,551,615
            DateTime dataNascimento = new DateTime(1992,02,05);
            Console.WriteLine("Área é " + area);
        }
    }
}
