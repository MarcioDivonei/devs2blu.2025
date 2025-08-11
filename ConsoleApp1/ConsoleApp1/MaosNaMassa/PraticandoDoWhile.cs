using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula.MaosNaMassa
{
    internal class PraticandoDoWhile
    {
        public static void Executar()
        {
            string senha = "244466666";
            bool boolean = false;

            do
            {


                Console.WriteLine("\nQual a senha?");
                string senhaUsuario = Console.ReadLine();

                if (senhaUsuario == senha)
                {
                    Console.WriteLine("\nLogin feito com sucesso!");
                    boolean = true;
                }
                else
                {
                    Console.Write("Senha inválida. \nTente novamente\n");

                }
            } while (boolean == false);

        }
    }
}
