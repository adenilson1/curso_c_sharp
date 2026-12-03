using Exercise26;
using System;
using System.Globalization;

namespace Exercise {
    class Program {
        static void Main(string[] args) {
            Employee emp = new Employee();

            Console.WriteLine("Fazer um programa para ler os dados de um funcionário" +
                " (nome, \r\nsalário bruto e imposto). Em seguida, mostrar os dados do" +
                " \r\nfuncionário (nome e salário líquido). Em seguida, aumentar o salário" +
                " \r\ndo funcionário com base em uma porcentagem dada (somente o \r\nsalário" +
                " bruto é afetado pela porcentagem) e mostrar novamente os \r\ndados do funcionário." +
                " Use a classe projetada abaixo.");
            
            //Entrada 
            Console.WriteLine();
            Console.WriteLine("Dados do Funcionário: ");
            Console.Write("Nome: ");
            emp.Nome = Console.ReadLine();
            Console.Write("Salário bruto: ");
            emp.Salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Imposto: ");
            emp.Imposto = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);


            //Saida
            Console.WriteLine(emp);

            Console.WriteLine();
            Console.Write("Digite a porcentagem para aumentar o salário: ");
            double percentagem = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            emp.AumentarSalario(percentagem);

            Console.WriteLine(emp);

        }
    }
}
