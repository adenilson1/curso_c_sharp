using Exercise23;
using System;
using System.Globalization;

namespace Course {
    class Program {
        static void Main(string[] args) {

            Console.WriteLine("Fazer um programa para ler os dados de duas pessoas," +
                " depois mostrar o nome da pessoa mais \r\nvelha. ");

            // Criando a classe Pessoa
            Pessoa p1, p2;

            // Instanciando
            p1 = new Pessoa();
            p2 = new Pessoa();

            Console.WriteLine("Dados da primeira pessoa: ");
            Console.Write("Nome: ");
            p1.Nome = Console.ReadLine();
            Console.Write("Idade: ");
            p1.Idade = int.Parse(Console.ReadLine());

            Console.WriteLine("Dados da segunda pessoa: ");
            Console.Write("Nome: ");
            p2.Nome = Console.ReadLine();
            Console.Write("Idade: ");
            p2.Idade = int.Parse(Console.ReadLine());


            Console.Write("A pessoa mais: ");
            if (p1.Idade > p2.Idade) {
                Console.WriteLine(p1.Nome);
            }
            else {
                Console.WriteLine(p2.Nome);
            }


        }
    }
}
