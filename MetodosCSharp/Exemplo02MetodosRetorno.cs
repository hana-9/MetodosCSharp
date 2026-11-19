using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exemplo02MetodosRetorno
    {
        public static string nomeIdade(string nome,int idade)
        {
            return "Seu nome é " + nome + " e sua idade é " + idade;
        }
        public static void Main(string[] args)
        {
            Console.WriteLine($"{nomeIdade("Jailson",41)}");
            Console.WriteLine("");
            Console.WriteLine($"{nomeIdade("Júlia", 26)}");
        }
    }
}
