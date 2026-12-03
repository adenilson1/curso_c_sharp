using Exercise27;
using System;
using System.Globalization;

namespace Exercise {
    class Program {
        static void Main(string[] args) {
            Aluno aluno = new Aluno();

            Console.WriteLine("Fazer um programa para ler o nome de um aluno e as três notas que ele" +
                " obteve nos três trimestres do ano \r\n(primeiro trimestre vale 30 e o segundo e" +
                " terceiro valem 35 cada). Ao final, mostrar qual a nota final do aluno no \r\nano." +
                " Dizer também se o aluno está APROVADO ou REPROVADO e, em caso negativo, quantos pontos" +
                " faltam \r\npara o aluno obter o mínimo para ser aprovado (que é 60 pontos)." +
                " Você deve criar uma classe Aluno para resolver \r\neste problema. ");

            // Entrada
            Console.WriteLine();
            Console.Write("Nome do aluno: ");
            aluno.NomeAluno = Console.ReadLine();
            Console.WriteLine("Digite as três notas do aluno: ");
            Console.Write("Nota 1: ");
            aluno.NotaA = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Nota 2: ");
            aluno.NotaB = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Nota 3: ");
            aluno.NotaC = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            //Saida
            Console.WriteLine(aluno);


        }
    }
}
