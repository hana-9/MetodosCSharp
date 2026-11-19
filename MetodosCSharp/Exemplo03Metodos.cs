using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exemplo03Metodos
    {
        public static void Main(string[] args)
        {
            nomeSobrenome("Edward", "Elric");
            Console.WriteLine("");
            nomeSobrenome("Alphonse", "Elric");
            Console.WriteLine("");
            nomeSobrenome("Dean", "Winchester");
            Console.WriteLine("");
            nomeSobrenome("Sam", "Winchester");
        }

        public static void nomeSobrenome(string nome, string sobrenome)
        {
            Console.WriteLine($"Seu nome é {nome} e seu sobrenome é {sobrenome}");
            Console.WriteLine($"Ou seja, seu nome é {nome} {sobrenome}");

        }
    }
}
