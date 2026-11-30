using Course20;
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

            double px = (x.A + x.B + x.C) / 2.0;
            double py = (y.A + y.B + y.C) / 2.0;

            double prodx = px * (px - x.A) * (px - x.B) * (px - x.C);
            double prody = py * (py - y.A) * (py - y.B) * (py - y.C);

            double areax = Math.Sqrt(prodx);
            double areay = Math.Sqrt(prody);

            Console.WriteLine("Área de x = " + areax.ToString("F4", CultureInfo.InvariantCulture));
            Console.WriteLine("Área de x = " + areay.ToString("F4", CultureInfo.InvariantCulture));

            if (areax > areay) {
                Console.WriteLine("Área x é maior");
            }
            else { 
                Console.WriteLine("Área y é maior");
            }

        }
    }
}
