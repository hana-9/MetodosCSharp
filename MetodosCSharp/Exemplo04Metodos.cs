using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exemplo04Metodos
    {
       
        public static void nomeIdade(string nome,int idade)
        {
            Console.WriteLine($"Seu nome é {nome} e sua idade é {idade}");
        }

        public static void Main(string[] args)
        {
            nomeIdade("Josuke", 16);

        }
    }
}
