using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exemplo02Metodos
    {
        public static void escreverNomes(string nome)
        {
            Console.WriteLine(nome +" Holmes");
        }

        public static void Main(string[] args)
        {
            escreverNomes("Sherlock");
            escreverNomes("Mycroft");
        }
    }
}
