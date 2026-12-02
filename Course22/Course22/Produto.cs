namespace Course22 {
    class Produto {

        public string Nome;
        public double Preco;
        public int Quantidade;


        //Calculo do valor total do estoque
        public double ValorTotalEmEstoque() {
            return Preco * Quantidade;
        }
    }
}
