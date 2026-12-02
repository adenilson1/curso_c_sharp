using Course21;
using System;
using System.Globalization;

namespace Course {
    class Program {
        static void Main(string[] args) {

            // resolvendo com orientação a objetos
            Triangulo x, y;
            x = new Triangulo();
            y = new Triangulo();


            Console.WriteLine("Entre com as medidas do triângulo X: ");
            x.A = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            x.B = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            x.C = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("Entre com as medidas do triângulo Y: ");
            y.A = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            y.B = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            y.C = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);


            double areax = x.Area();
            double areay = y.Area();

            Console.WriteLine("Área de x = " + areax.ToString("F4", CultureInfo.InvariantCulture));
            Console.WriteLine("Área de y = " + areay.ToString("F4", CultureInfo.InvariantCulture));

            if (areax > areay) {
                Console.WriteLine("Área x é maior");
            }
            else {
                Console.WriteLine("Área y é maior");
            }

        }
    }
}
