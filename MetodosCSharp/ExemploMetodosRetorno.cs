using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class ExemploMetodosRetorno
    {
        public static void Main(string[] args)
        {
            Console.WriteLine($"Seu nome é {imprimirNome("Hana")}");
        }

        public static string imprimirNome(string nome)
        {
            return nome;
        }


    }

}
