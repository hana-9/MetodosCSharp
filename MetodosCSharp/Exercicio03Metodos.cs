using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exercicio03Metodos
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa somar Número com 10");
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Digite um número qualquer");
            int numeroLido = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");
            Console.WriteLine($"{numeroLido} + 10 = {somarDez(numeroLido)}");
        }

        public static int somarDez(int numero)
        {
            return numero + 10;
        }
    }
}
