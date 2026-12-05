namespace Course {
     class Calculadora {

        // com uso do static, não há necessidade de instancia um objeto, ou seja,
        // todas as operações podem ser chamadas sem a necessidade um objeto.
        public static double PI = 3.14;

        public static double Circunferencia(double r) {

            return 2.0 * PI * r;
        }

        public static double Volume(double r) {
            return (4.0 / 3.0) * PI * Math.Pow(r, 3);
        }
    }
}
