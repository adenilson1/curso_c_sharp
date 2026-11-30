using System;
using System.Globalization;

namespace Course {
    class Program {
        static void Main(string[] args) {
            //Resolvendo problema se orientação a objetos

            double xA, xB, xC, yA, yB, yC;
            Console.WriteLine("Entre com as medidas do triangulo X: ");
            xA = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            xB = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            xC = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("Entre com as medidas do triangulo Y: ");
            yA = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            yB = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            yC = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double pX = (xA + xB + xC) / 2;
            double prodX = pX * (pX - xA)*(pX - xB)*(pX - xC);

            double pY = (yA + yB + yC) / 2;
            double prodY = pY * (pY - yA)*(pY - yB)*(pY - yC);

            double areaX = Math.Sqrt(prodX);
            double areaY = Math.Sqrt(prodY);

            Console.WriteLine();
            Console.WriteLine("Área de X = " + areaX.ToString("F4", CultureInfo.InvariantCulture));
            Console.WriteLine("Área de Y = " + areaY.ToString("F4", CultureInfo.InvariantCulture));

            if(areaX > areaY) {
                Console.WriteLine("Área X é maior");
            }
            else {
                Console.WriteLine("Área Y é maior");
            }


        }
    }
}
