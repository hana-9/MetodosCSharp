using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exercicio02Metodos
    {

        public static void Main(string[] args)
        {
            Console.WriteLine($"O valor final para pagar: {calculadoraFrete(200,10)}");
        }

        public static string calculadoraFrete(decimal valorProduto, decimal percentualDesconto)
        {
            decimal valorFinal = valorProduto - (valorProduto * (percentualDesconto / 100));
            decimal valorFrete = 15;
            return "R$ " + valorFinal + " e frete de R$ " + valorFrete;

        }

    }
}
