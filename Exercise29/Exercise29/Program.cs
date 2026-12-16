
using Exercise29;
using System;
using System.Globalization;
namespace Course {
    class Program {
        static void Main(string[] args) {

            ContaBancaria bc = new ContaBancaria();

            Console.Write("Entre com o número da conta: ");
            int numeroConta = int.Parse(Console.ReadLine());
            bc.NumeroConta = numeroConta;
            Console.Write("Entre com o titular da conta: ");
            string titular = Console.ReadLine();
            bc.Titular = titular;

            Console.Write("Haverá um deposito inicial (s/n)? ");
            char opcao = char.ToUpper(char.Parse(Console.ReadLine()));
            if (opcao == 'S') {
                Console.Write("Entre com o valor de deposito inicial: ");
                double valor_inicial = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                bc.Deposito(valor_inicial);
            }
            Console.WriteLine(bc);


            Console.Write("Entre com um valor para depósito: ");
            double valor = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            bc.Deposito(valor);
            Console.WriteLine(bc);

            Console.Write("Entre com um valor para saque: ");
            valor = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            bc.Saque(valor);
            Console.WriteLine(bc);
        }
    }
}
