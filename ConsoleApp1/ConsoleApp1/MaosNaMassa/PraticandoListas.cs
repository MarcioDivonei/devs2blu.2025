using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula.MaosNaMassa
{
    internal class PraticandoListas
    {
        public static void Executar()
        {
            List<string> nomes = new List<string>();
            List<double> notas = new List<double>();

            Console.WriteLine("Qual o nome do aluno?");
            nomes.Add(Console.ReadLine());
            Console.WriteLine($"Qual a nota do {nomes[0]}");
            notas.Add(double.Parse(Console.ReadLine()));

            Console.WriteLine("Qual o nome do aluno?");
            nomes.Add(Console.ReadLine());
            Console.WriteLine($"Qual a nota do {nomes[1]}");
            notas.Add(double.Parse(Console.ReadLine()));

            Console.WriteLine("Qual o nome do aluno?");
            nomes.Add(Console.ReadLine());
            Console.WriteLine($"Qual a nota do {nomes[2]}");
            notas.Add(double.Parse(Console.ReadLine()));

            Console.WriteLine("Qual o nome do aluno?");
            nomes.Add(Console.ReadLine());
            Console.WriteLine($"Qual a nota do {nomes[3]}");
            notas.Add(double.Parse(Console.ReadLine()));

            Console.WriteLine("Qual o nome do aluno?");
            nomes.Add(Console.ReadLine());
            Console.WriteLine($"Qual a nota do {nomes[4]}");
            notas.Add(double.Parse(Console.ReadLine()));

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
