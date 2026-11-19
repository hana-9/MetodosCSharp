using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exercicio04Metodos
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa Valor Pago Por Unidade de Produtos");
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Digite a quantidade desejada do produto 'Chocolate' :");
            Console.WriteLine("");
            int quantidade = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("");
            Console.WriteLine($"Pela quantidade de produto desejado, você pagará R$ {calcularValor(10.90, quantidade)} ");
        }

        public static double calcularValor( double valor, int unidade)
        {
            double total = valor * unidade;

            return total;
        }
    }
}
