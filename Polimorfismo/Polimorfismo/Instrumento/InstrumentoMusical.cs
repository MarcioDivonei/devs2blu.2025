using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo.Instrumento
{
    internal class InstrumentoMusical
    {
        public virtual void Tocar()
        {
            Console.WriteLine("O instrumento esta tocando");
        }
    }
}
