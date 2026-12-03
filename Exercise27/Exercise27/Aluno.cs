using System.Globalization;

namespace Exercise27 {
    class Aluno {

        public string NomeAluno;
        public double NotaA;
        public double NotaB;
        public double NotaC;
        

        //Calculo das notas
        public double NotaFinal() {
            return NotaA + NotaB + NotaC;
        }
        public string AprovadoReprovado() {
            if(NotaFinal() > 60) {
                return "APROVADO";
            }
            else {
                return "REPROVADO" 
                     + "\nFALTAM = " + (60.00 - NotaFinal()).ToString("F2", CultureInfo.InvariantCulture); 
              }
        }



        public override string ToString() {

            return "\nNOTA FINAL = " + NotaFinal().ToString("F2", CultureInfo.InvariantCulture)
                + "\n" + AprovadoReprovado();            
        }

    }

}