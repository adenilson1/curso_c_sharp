using System.Globalization;
namespace Course30 {

    class Produto {
        private string  _nome;
        private double _preco;
        private int _quantidade;


        public Produto() {
            
        }

        public Produto(string nome, double preco, int quantidade) {
            _nome = nome;
            _preco = preco;
            _quantidade = quantidade;
        }

        public string GetNome() {
            return _nome;
        }

        public void SetNome(string nome) {

            if (nome != null && nome.Length > 1) {
                _nome = nome;
            }
        }

        public double GetPreco() {
            return _preco;
        }

        public int GetQuantidade() {
            return _quantidade;
        }


        //Calculo do valor total do estoque
        public double ValorTotalEmEstoque() {
            return _preco * _quantidade;
        }

        // Metodo de adicionar produtos
        public void AdicionarProdutos(int qtd) {
            _quantidade += qtd;
        }

        // Metodo remover produtos
        public void RemoverProdutos(int qtd) {
            _quantidade -= qtd;
        }

        // Metodo pra imprimir dos dados do objeto
        public override string ToString() {
            return _nome
                + " ,$ "
                + _preco.ToString("F2", CultureInfo.InvariantCulture)
                + " , "
                + _quantidade
                + " unidades, Total: $ "
                + ValorTotalEmEstoque().ToString("F2", CultureInfo.InvariantCulture);
        }


    }
}


