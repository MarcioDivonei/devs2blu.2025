using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//atributo
//consts
//filds
//propriedade

//construtores

//metodos
// privates
//public



// atalho ctor

namespace OrientacaoObjetos.Classes.MaoNaMassa
{
    public class Animal
    {
        private const int TAMANHO_BARRIGA = 5;

        private int _Saciedade = 0;
        
        public string nome { get; set; }
        public string nomeCientifico { get; set; }
        public int idade { get; set; }

        public void Comer()
        {
              if (_Saciedade == TAMANHO_BARRIGA)
            {
                Console.WriteLine($"O {nome} não esta com fome");

            }
            else
            {
                Console.WriteLine($"O {nome} está comendo");
                _Saciedade++;
            }
            

            
        }


    }
}
