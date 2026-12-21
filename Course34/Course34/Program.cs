using System;
using System.Globalization;

namespace Course {
    class Program {
        static void Main(string[] args) {
            double? x = null; // Nullable
            double? y = 10.0;

            Console.WriteLine(x.GetValueOrDefault());
            Console.WriteLine(y.GetValueOrDefault());


            Console.WriteLine(x.HasValue);
            Console.WriteLine(y.HasValue);

            if (x.HasValue) {
                Console.WriteLine(x.Value); // lança uma exeção
            }
            else {
                Console.WriteLine("X is null");
            }
            if (y.HasValue) {
                Console.WriteLine(y.Value);
            }

            else {
                Console.WriteLine("Y is null");

            }

            Console.WriteLine("------------------------------");
            double? a = null;
            double? b = 10.0;


            double c = a ?? 5;
            double d = b ?? 5;

            Console.WriteLine(c);
            Console.WriteLine(d);
        }
    }
}