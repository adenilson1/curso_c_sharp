using System.Globalization;

namespace Exercise25 {
    class Retangulo {

        public double Largura;
        public double Altura;

        // Calculo da area do retangulo
        public double Area() {
            return Largura * Altura;
        }

        // Calculo do perimetro do retangulo
        public double Perimetro() {
            return 2 * (Largura + Altura);
        }

        public double Diagonal() {
            return Math.Sqrt((Math.Pow(Largura, 2) + Math.Pow(Altura, 2)));
        }

        // imprir o obejto
        public override string ToString() {
            return
                  "\nÁREA      = " +  Area().ToString("F2", CultureInfo.InvariantCulture) 
                + "\nPERÍMETRO = " + Perimetro().ToString("F2", CultureInfo.InvariantCulture) 
                + "\nDIAGONAL  = " + Diagonal().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
