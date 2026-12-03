using System.Globalization;

namespace Exercise26 {
    class Employee {

        public string Nome;
        public double Salario;
        public double Imposto;

        // Calculo salario liquido
        public double SalarioLiquido() {
            return Salario - Imposto;
        }

        // Calculo Aumento de salario
        public void AumentarSalario(double percentagem) {
            Salario += Salario * (percentagem / 100.00);
        }

        // Imprimir o objeto
        public override string ToString() {
            return
                "\nFuncionário: " + Nome + " , " 
                +"$ " + SalarioLiquido().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
