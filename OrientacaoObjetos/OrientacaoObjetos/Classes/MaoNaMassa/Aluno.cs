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


namespace OrientacaoObjetos.Classes.MaoNaMassa
{
    public class Aluno
    {
        public const int QUANTIDADE_MESES_ANOS = 12;
        public string Nome { get; private set; }

        public int Idade { get; private set; }

        public string Matricula { get; private set; }

        public bool Transferencia { get; private set; }

        public int Notas { get; private set; }

        public int Serie { get; private set; }

        public Aluno(string nome, int idade, string matricula)
        {
            Nome = nome;
            Idade = idade;
            Matricula = matricula;

        }

        public Aluno(string nome, int idade, string matricula, bool transferencia, int notas, int serie)
        {
            Nome = nome;
            Idade = idade;
            Matricula = matricula;
            Transferencia = transferencia;
            Notas = notas;
            Serie = serie;
        }
        public void CalcularIdadeEmMeses()
        {
            Console.WriteLine(Idade * QUANTIDADE_MESES_ANOS);
        }
        public void ExibirInfo()
        {
            Console.WriteLine($"Nome: {Nome},Idade: {Idade},Matricula: {Matricula}");
        }
        public void AprovarTransferencia()
        {
            Console.WriteLine($"Nome: {Nome},Idade: {Idade},Matricula: {Matricula},Notas: {Notas},Tranferencia aprovada:  {Transferencia}");
        }
    }
}
