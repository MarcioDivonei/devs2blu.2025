using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula.MaosNaMassa
{
    internal class ExercicioArray
    {
        public static void Executar()
        {
            string[] nomes = new string[5];
            float[] notas = new float[5];

            Console.WriteLine("Qual o nome do aluno");
            nomes[0] = Console.ReadLine();
            Console.WriteLine("Qual a nota do aluno");
            notas[0] = float.Parse(Console.ReadLine());

            Console.WriteLine("Qual o nome do aluno");
            nomes[1] = Console.ReadLine();
            Console.WriteLine("Qual a nota do aluno");
            notas[1] = float.Parse(Console.ReadLine());

            Console.WriteLine("Qual o nome do aluno");
            nomes[2] = Console.ReadLine();
            Console.WriteLine("Qual a nota do aluno");
            notas[2] = float.Parse(Console.ReadLine());

            Console.WriteLine("Qual o nome do aluno");
            nomes[3] = Console.ReadLine();
            Console.WriteLine("Qual a nota do aluno");
            notas[3] = float.Parse(Console.ReadLine());

            Console.WriteLine("Qual o nome do aluno");
            nomes[4] = Console.ReadLine();
            Console.WriteLine("Qual a nota do aluno");
            notas[4] = float.Parse(Console.ReadLine());

            Console.WriteLine("Notas de alunos\n");
            Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=\n");
            Console.WriteLine($"{nomes[0]}: {notas[0]}");
            Console.WriteLine($"{nomes[1]}: {notas[1]}");
            Console.WriteLine($"{nomes[2]}: {notas[2]}");
            Console.WriteLine($"{nomes[3]}: {notas[3]}");
            Console.WriteLine($"{nomes[4]}: {notas[4]}");
            Console.WriteLine("\n=-=-=-=-=-=-=-=-=-=-=-=-=-=");
        }
    }
}
