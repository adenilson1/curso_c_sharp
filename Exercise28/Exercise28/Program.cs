using Exercise28;
using System;
using System.Globalization;

namespace Exercise {
    class Program {
        static void Main(string[] args) {

            Console.WriteLine("Faça um programa para ler acotação do dólar, e depois um valor em dólares a ser " +
                "comprado por \r\numa pessoa em reais." +
                " Informar quantos reais a pessoa vai pagar pelos dólares,considerando ainda" +
                "\r\nque a pessoa terá que pagar 6% de IOF sobre o valor em dólar. Criar uma classe " +
                "ConversorDeMoeda \r\npara ser responsável pelos cálculos.");

            Console.Write("Qual é a catação do dólar? ");
            double cotacao_dolar = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Quantos dólares você vai comprar? ");
            double qtd_dolar = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double conversao = ConversorDeMoeda.Conversor(cotacao_dolar, qtd_dolar);
    
            Console.WriteLine(ConversorDeMoeda.Pagamento(conversao));
        }
    }
}
