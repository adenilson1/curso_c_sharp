using Exercise25;
using System;
using System.Globalization;

namespace Exercise {
    class Program {
        static void Main(string[] args) {

            Retangulo rect = new Retangulo();

            Console.WriteLine("Fazer um programa para ler os valores da largura e altura de um retângulo." +
                " Em \r\nseguida, mostrar na tela o valor de sua área, perímetro e diagonal." +
                " Usar uma classe \r\ncomo mostrado no projeto ao lado. ");

            //Entrada
            Console.WriteLine();
            Console.WriteLine("Entre a largura e altura do retângulo: ");
            Console.Write("Largura: ");
            rect.Largura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Altura : ");
            rect.Altura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);



            //Saida
            Console.WriteLine();
            Console.WriteLine(rect);

        }
    }
}
