using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulamento
{


    public class Produto
    {
        private string nome;
        private decimal preco;

        public void AlterarNome(string novoNome)
        {
            if (!string.IsNullOrWhiteSpace(novoNome))
            {
                nome = novoNome;
            }
            else
            {
                Console.WriteLine("Nome inválido.");
            }
        }

        public void AlterarPreco(decimal novoPreco)
        {
            if (novoPreco >= 0)
            {
                preco = novoPreco;
            }
            else
            {
                Console.WriteLine("O preço não pode ser negativo.");
            }
        }

        public void ExibirDetalhes()
        {
            Console.WriteLine($"Produto: {nome}");
            Console.WriteLine($"Preço: R$ {preco:F2}");
        }
    }

}
