using Course36;
using System;
using System.Globalization;

namespace Course {
    class Program {
        static void Main(string[] args) {
            Console.Write("Digite a quantidade de produtos: ");
            int quantidade = int.Parse(Console.ReadLine());

            Produto[] vect = new Produto[quantidade];

            for(int i = 0; i < quantidade; i++) {
                Console.Write("Digite o nome do produto #" + (i + 1) + ": ");
                string nome_produto = Console.ReadLine();
                Console.Write("Digite o preço do produto #" + ( i + 1) + ": ");
                double preco_produto = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                vect[i] = new Produto { Name = nome_produto, Price = preco_produto };

            }

            double soma = 0.0;
            for(int i = 0; i < quantidade; i++) {
                soma += vect[i].Price;
            }

            double avg = soma / quantidade;
            Console.WriteLine("AVEREGE PRICE = " + avg.ToString("F2",CultureInfo.InvariantCulture));
        }
    }

}
