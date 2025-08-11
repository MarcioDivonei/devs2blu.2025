using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoObjetos.Classes.MaoNaMassa
{
    public class Livro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }

        public Livro(string nome, string autor, int quantidadePaginas)
        {
            
        }
        public void Ler()
        {
            Console.WriteLine("O livro foi lido");
        }
    }
}
