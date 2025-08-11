using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula.MaosNaMassa
{
    internal class PraticandoWhile
    {
        public static void Executar()
        {

            double maior = double.MinValue;
            double menor = double.MaxValue;

            Console.WriteLine("Me informe OK para sair");
            string entrada = Console.ReadLine();

            while (entrada.ToLower() != "ok" )
            {
                var valor = double.Parse(entrada);

                maior = valor > maior ? valor : maior;
                menor = valor > menor ? valor : menor;

                Console.WriteLine("me informe um numero ou ok para sair");
                entrada = Console.ReadLine();
            }



            
            Console.WriteLine($"{maior}, {menor}");
        }
    }
}
