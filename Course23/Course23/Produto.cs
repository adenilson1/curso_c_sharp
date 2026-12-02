using System.Globalization;
namespace Course23 {
    class Produto {
        public string Nome;
        public double Preco;
        public int Quantidade;


        //Calculo do valor total do estoque
        public double ValorTotalEmEstoque() {
            return Preco * Quantidade;
        }

        // Metodo pra imprimir dos dados do objeto
        public override string ToString() {
            return Nome
                + " ,$ "
                + Preco.ToString("F2", CultureInfo.InvariantCulture)
                + " , "
                + Quantidade
                + " unidades, Total: $ "
                + ValorTotalEmEstoque().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
