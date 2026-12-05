using System;
using System.Globalization;

namespace Course {
    class Program {

        static void Main(string[] args) {
            // Metodos chamados diretamente pela classe, nesse caso, Calculadora

            Console.Write("Enter com o valor do raio: ");
            double raio = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double circ = Calculadora.Circunferencia(raio);
            double vol = Calculadora.Volume(raio);

            Console.WriteLine("Circunferencia: " + circ.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Volume: " + vol.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Valor de PI: " + Calculadora.PI.ToString("f2", CultureInfo.InvariantCulture));
        }

       
    }
}
