using Exercise24;
using System;
using System.Globalization;

namespace Exercise {
    class Program {
        static void Main(string[] args) {
            Console.WriteLine("Fazer um programa para ler nome e salário de dois funcionários." +
                " Depois, mostrar o salário \r\nmédio dos funcionários.");

            Console.Write("Digite o numero de funcionarios: ");
            int qtd_func = int.Parse(Console.ReadLine());

            // Criando a classe funcionario
            Funcionario func = new Funcionario();

            // Instanciando
            func.Nome = new string [qtd_func];
            func.Salario = new double[qtd_func];


            //Preenchendo os dados
            Console.WriteLine("Digite os dados dos funcionarios: ");
            for (int i = 0; i < qtd_func; i++) {
                Console.WriteLine("Dados do #" + (i + 1));
                Console.Write("Nome: ");
                func.Nome[i] = Console.ReadLine();
                Console.Write("Salario: ");
                func.Salario[i] = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            }

           
            // variaveis auxiliares
            double salario_total = 0.0;
            double salario_medio = 0.0;
            

            //soma dos salarios
            for (int i = 0; i < qtd_func; i++) {
                salario_total += func.Salario[i];
                
            }

            //salario medio
            Console.Write("Salario medio = ");
            salario_medio = salario_total / 2.0;
            Console.WriteLine(salario_medio.ToString("f2", CultureInfo.InvariantCulture));

            for (int i = 0; i < qtd_func; i++) {
                Console.WriteLine($"Funcionario: {func.Nome[i]} | Salario R${func.Salario[i].
                    ToString("f2", CultureInfo.InvariantCulture)}");
            }

            // O maior salario
            double maior_salario = func.Salario[0];
            Console.Write("Funcionario com o maior salario: ");
            for (int i = 0; i < qtd_func; i++) {

                if (func.Salario[i] >= maior_salario) {
                    maior_salario = func.Salario[i];
                }
    
            }
            
            Console.WriteLine(maior_salario.ToString("f2", CultureInfo.InvariantCulture));   
        }
    }
}

