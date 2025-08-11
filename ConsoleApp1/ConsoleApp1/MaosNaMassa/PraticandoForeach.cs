using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula.MaosNaMassa
{
    internal class PraticandoForeach
    {
        public static void Executar()
        {
            List<string> students = new List<string>();
            bool continuar = true;
            int i = 0;
            while (continuar)
            {
                Console.WriteLine("Que aluno quer adicionar?");
                string novoAluno = Console.ReadLine();
                if (novoAluno.ToLower() == "finalizar")
                {
                    continuar = false;
                }
                else
                {
                    students.Add(novoAluno);
                }
            }
            Console.WriteLine("\nCadastrada turma");
            Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-");
            foreach (string student in students)
            {
                i++;
                Console.WriteLine($"#{i} {student}");
            }
            Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-");






        }
    }
}
