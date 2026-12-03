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
                return "REPROVADO";
              }
        }



        public override string ToString() {

            if (AprovadoReprovado() == "APROVADO") {
                return 
                      "\nNOTA FINAL = " + NotaFinal().ToString("F2", CultureInfo.InvariantCulture)
                    + "\n" + AprovadoReprovado();
            }
            else {
                return
                      "\nNOTA FINAL = " + NotaFinal().ToString("F2", CultureInfo.InvariantCulture)
                    + "\n" + AprovadoReprovado() 
                    + "\nFALTAM = " + (60.00 - NotaFinal()).ToString("F2", CultureInfo.InvariantCulture);
            }
            
        }

    }
}
