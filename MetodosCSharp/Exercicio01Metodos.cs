using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosCSharp
{
    internal class Exercicio01Metodos
    {
        public static void registrarAcao(string nome, string acao, string severidade)
        {
            Console.WriteLine($"O usuário '{nome}' requeriu ação '{acao}' cujo nível é '{severidade}' ");
        }

        public static void Main(string[] args)
        {
            registrarAcao("Jailson", "Passar mais de mil exercícios de Lógica de Programação", "INFO");
            Console.WriteLine("");
            registrarAcao("Gabriel", "Solicitar novo pedido de assistência técnica de TI", "Warning");
        }
    }
}
