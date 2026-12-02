using System.Globalization;

namespace Course24 {
    class Produto {
        public string Nome;
        public double Preco;
        public int Quantidade;


        //Calculo do valor total do estoque
        public double ValorTotalEmEstoque() {
            return Preco * Quantidade;
        }

        // Metodo de adicionar produtos
        public void AdicionarProdutos(int qtd) {
            Quantidade += qtd;
        }

        // Metodo remover produtos
        public void RemoverProdutos(int qtd) {
            Quantidade -= qtd;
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
