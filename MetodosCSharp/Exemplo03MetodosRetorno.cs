using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exemplo03MetodosRetorno
    {
        public static int suaIdade(int idade)
        {
            return idade;
        }
        public static void Main(string[] args)
        {
            Console.WriteLine($"Sua idade é {suaIdade(20)}");
        }
    }
}
