using Course37;

namespace Course {
    class Program {
        public static void Main(string[] args) {
            int s1 = Calculator.Sum(2, 3); // chamando sem usar o new -> instanciar um objeto
            int s2 = Calculator.Sum(2, 4, 3);

            Console.WriteLine(s1);
            Console.WriteLine(s2);
        }
    }
}
