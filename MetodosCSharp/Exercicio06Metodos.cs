using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exercicio06Metodos
    {
        public static void Main(string[] args)
        {

            Console.WriteLine("Programa Nome de Alunos");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("");
            nomesAlunos(aluno1: "Caio", aluno2: "Gustavo", aluno3: "Larissa");
        }

        public static void nomesAlunos(string aluno1,string aluno2,string aluno3)
        {
            Console.WriteLine($"O nome do aluno escolhido é {aluno3}");
        }
    }
}
