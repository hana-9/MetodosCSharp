using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exercicio05Metodos
    {
        public static void Main(string[] args)
        {

            Console.WriteLine("Programa Nome, Sobrenome e Idade");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("");
            dadosPessoais("Ana", "Santos", 20);

        }

        public static void dadosPessoais(string nome,string sobrenome, int idade)
        {
            Console.WriteLine($"Seu nome é {nome} {sobrenome} e sua idade é {idade}");
        }
    }
}
