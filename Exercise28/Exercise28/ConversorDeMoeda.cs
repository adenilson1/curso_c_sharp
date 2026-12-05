using System.Globalization;

namespace Exercise28 {
    class ConversorDeMoeda {

        // valor IOF
        public static double IOF = 0.06;

        public static double Conversor(double qtd, double cotacao) {
            return qtd * cotacao;
        }

        public static string Pagamento(double conversao) { 
            return "Valor a ser paga em reais = " 
                + (conversao + (conversao * IOF)).ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
