using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Realizar lançamentos: Ao realizarmos um lançamento devemos informar quais são os astronautas envolvidos, o nome da missão e quanto tempo ela vai durar em dias;


namespace MoreDevNauta.Projeto
{
    public class Lancamento
    {
        public bool? Sucesso { get; set; }
        public string Detalhes { get; set; }

        public string Missao { get; set; }
        public int Dias { get; set; }

        public List<string> Astro { get; set; }
        public Lancamento(string missao, int dias)
        {
            Missao = missao;
            Dias = dias;
            Astro = new List<string>();

        }
        public void AdicionarAstro(string nomeA)
        {
            Astro.Add(nomeA);
        }
    }
}