using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoObjetos.Classes.MaoNaMassa
{
    public class Produto
    {
        public string Nome { get; private set; }

        public static double precoTotal = 0;

        public double Preco { get;  set; }

        public int QuantidadeEstoque { get; private set; }

        public Produto(string nome, double preco)
        {
            Nome = nome;
            Preco = preco;
        }
        public Produto(string nome, double preco, int quantidadeEstoque)
        {
            QuantidadeEstoque = quantidadeEstoque;
            Preco = preco;
            Nome = nome;
        }
        public static List <Produto> Comprar(List <Produto> listProdutos, double valorPagamento, out double troco)
        {
            
            troco = 0;
            foreach (var produto in listProdutos)
            {
             Console.WriteLine($"{produto.Nome}\t{produto.Preco.ToString("C2")}");  
             precoTotal += produto.Preco;
                
            }
            if (precoTotal > valorPagamento)
            {

                Console.WriteLine("Pagamento insuficiente");
            }
            else
            {
                if (precoTotal < valorPagamento)
                {
                    troco = valorPagamento - precoTotal;
                }
                else
                {
                    troco = valorPagamento - precoTotal;
                    Console.WriteLine($"Valor Total:\t{precoTotal.ToString("C2")}");
                    Console.WriteLine($"Troco:\t\t{troco:C2}");
                }
            }
            return listProdutos;
           
        }

        public void AtualizarEstoque()
        {
            QuantidadeEstoque++;
            Console.WriteLine($"Quantidade em estoque: {QuantidadeEstoque}");

        }
        public void ExibirInfo()
        {
            Console.WriteLine($"{Nome}, {Preco}, {QuantidadeEstoque}"); 
        }
        public static void Padrao(double preco)
        {
           
           Console.WriteLine($"{preco.ToString("C", CultureInfo.CreateSpecificCulture("pt-BR"))}");
        }
        
    }
}
