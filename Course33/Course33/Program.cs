using System;

namespace Course {
    class Program {
        static void Main(string[] args) {
            // mesmo sendo um tipo struct, deve ser inicializado

            // colando valores
            Point p;
            p.X = 10;
            p.Y = 20;

            Console.WriteLine(p);

            // colocando o new
            p = new Point();
            Console.WriteLine(p);
        }
    }
}
