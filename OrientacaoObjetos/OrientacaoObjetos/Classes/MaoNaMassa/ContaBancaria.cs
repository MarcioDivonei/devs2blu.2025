using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoObjetos.Classes.MaoNaMassa
{   

    public enum TipoConta
    {
        Poupaça,
        Salário,
        Corrente,
    }
    public class ContaBancaria
    {
        private static int _Contagem = 0;

        
        public static int Contagem { get => Contagem; }
        public string Titular { get; private set; }
        
        private decimal _Saldo = 0;
        public int NumeroConta { get; private set; }


        

        public ContaBancaria(string titular , decimal saldo, TipoConta tipo)
        {
            Titular = titular;
            _Saldo = saldo;
            _Contagem++;

        }
        public ContaBancaria(int numeroconta, TipoConta tipo)
        {
            NumeroConta = numeroconta;
            _Contagem++;
        }

        public void Depositar(decimal valor)
        {
            _Saldo += valor;
            Console.WriteLine($"Saldo atual é {_Saldo}");
        }
        public void Sacar (decimal valor)
        {
            _Saldo -= valor;
            Console.WriteLine($"Saldo atual é {_Saldo}");
        }
        public void ExibirSaldo()
        {
            Console.WriteLine($"Saldo atual é {_Saldo}");
        }

       
    }
}
