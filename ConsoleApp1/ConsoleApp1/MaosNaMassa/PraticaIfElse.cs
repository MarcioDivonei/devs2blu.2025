using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula.MaosNaMassa
{
    internal class PraticaIfElse
    {
        public static void Executar() 
        {
            Console.WriteLine("Informe o seu nome");
            var nome = Console.ReadLine();

            if (nome.ToLower() == "ana" 
                || nome.ToLower() == "maria" 
                || nome.ToLower() == "joão" 
                || nome.ToLower() == "josé" 
                || nome.ToLower() == "carlos") 
            {
                Console.WriteLine($"Pode entrar {nome}!");
            }
            else
            {
                Console.WriteLine($"Desculpe {nome}, mas seu nome não está na lista");
            }

        }
    }
}
