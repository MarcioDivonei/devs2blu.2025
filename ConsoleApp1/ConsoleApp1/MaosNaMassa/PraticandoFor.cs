using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula.MaosNaMassa
{
    internal class PraticandoFor
    {
        public static void Executar()
        {
            
            Console.WriteLine("Diga que numero deseja saber a tabuada");
            int numero = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                int tabuada = numero * i;
                Console.WriteLine($"{i} X {numero} = {tabuada} ");
            }
        }
    }
}
