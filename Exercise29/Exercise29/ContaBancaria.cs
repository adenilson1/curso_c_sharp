using System;
using System.Globalization;
namespace Exercise29 {
    class ContaBancaria {

        //Atributos privados
        private int _numeroConta;
        private string _titular;
    
        //Propriedade AutoImplementada
        public double SaldoBancario { get; private set; }

        //Construtores
        public ContaBancaria() {

        }

        public ContaBancaria(int numero_conta, string titular) {
            _numeroConta = numero_conta;
            _titular = titular;
        }

        public ContaBancaria(int numero_conta, string titular, double deposito_inicial): this(numero_conta, titular) {
            Deposito(deposito_inicial);
        }

        //Propriedades Customizadas
        public int NumeroConta {
            get { return _numeroConta; }
            set { if (value > 0) {
                    _numeroConta = value;
                }
            }
        }
        public string Titular {
            get { return _titular; }
            set { if (value != null && value.Length > 1) {
                    _titular = value;
                }
            }
        }

        // Métodos da classe

        //Metodo depositar
        public void Deposito(double valor) {
            SaldoBancario += valor;
        }

        //Metodo sacar
        public void Saque(double valor) {
            SaldoBancario -= (valor + 5); // 5 é a taxa bancaria de saque
        }

        //Método de impressão dos dados do objeto
        public override string ToString() {
            return "\nDados da atualizados: " 
                   +"\nConta "    + NumeroConta 
                   +", Titular: " + Titular 
                   +", Saldo: $ " + SaldoBancario.ToString("f2", CultureInfo.InvariantCulture) 
                   +"\n";
        }
    }
}
