using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace MetodosCSharp
{
    internal class Exercicio07Metodos
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Aluno Aprovado ou Reprovado");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("");
            Console.WriteLine("Digite a nota do aluno:");
            Console.WriteLine("");
            double notaLida = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("");
            Console.WriteLine($"O resultado avaliativo do aluno é:{Desempenho(notaLida)}");


        }
        public static string Desempenho(double nota)
        {
            if(nota < 5.0)
            {
                return "'Reprovado'";
            }
            else if (nota < 7.0)
            {
                return "'Recuperação'";
            }
            else
            {
                return "'Aprovado'";
            }
        }
    }
}
