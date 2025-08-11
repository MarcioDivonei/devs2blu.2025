using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstracao
{
    internal class Retangulo : Forma
    {
        public const int Dobro = 2;
        public double Altura {  get; set; }
        public double Largura { get ; set; }

        public Retangulo(double altura, double largura )
        {
            Altura = altura;
            Largura = largura;
        }
        public override void CalcularPerimetro()
        {
            Double Perimetro = Dobro * (Altura * Largura);
            Console.WriteLine(Perimetro);
        }
            
    }
}
