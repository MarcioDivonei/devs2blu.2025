using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


////Cadastrar os astronautas: Precisamos encontrar uma forma de cadastrar nossos astronautas informando seu nome, 
///data de nascimento e pais de origem;
namespace MoreDevNauta.Projeto
{
    public class Cadastro
    {
        public string Nome { get; set; }
        public string Pais { get; set; }

        public DateTime DataNascimento { get; set; }


        public Cadastro(string nome, string pais, DateTime dataNascimento)
        {
            Nome = nome;
            Pais = pais;
            DataNascimento = dataNascimento;
        }


    }
}