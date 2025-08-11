using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula.MaosNaMassa
{
    internal class Exercicio2
    {
        public static void Executar()
        {
            //Instrução IF

                        //1. Escreva um programa que peça para o usuário um número. O programa deve informar ao usuário se o número é ímpar ou par.







                        Console.WriteLine("Qual número deseja verificar se é par ou ímpar?");
            int numero = int.Parse(Console.ReadLine());
            if (numero % 2 == 0)
            {
                Console.WriteLine("Seu número é par");
            }
            else
            {
                Console.WriteLine("Seu número é impar");
            }



            //2.Escreva um programa que peça ao usuário o nome e a idade. Caso o usuário seja menor de idade ou sua idade seja superior a 60 anos,
            //o programa deve indicar que sua entrada será barrada por normas de segurança.



            Console.WriteLine("Informe o seu nome");
            string nome = Console.ReadLine();
            Console.WriteLine($"{nome}, Qual a sua idade?");
            int idade = int.Parse(Console.ReadLine());

            if (idade < 18 || idade > 60)
            {
                Console.WriteLine($"{nome}Sua entrada será barrada por normas de segurança");
            }
            else if (idade < 0 || idade > 101)
            {
                Console.WriteLine("Idade inválida");
            }
            else
            {
                Console.WriteLine($"{nome}, Sua entrada será permitida");
            }



            //Instrução Switch

            //1. Escreva um programa que peça ao usuário um número de 1 a 7 e após isso, retorne o dia da semana correspondente a esse número. Exemplo: 1 == “Domingo”. 7 == “Sábado”.



            Console.WriteLine("Diga um número de 1 a 7");
            int dia = int.Parse(Console.ReadLine());

            switch (dia)
            {
                case 1:
                    Console.WriteLine("De acordo com o número 1 é Domingo");
                    break;
                case 2:
                    Console.WriteLine("De acordo com o número 2 é Segund-feira");
                    break;
                case 3:
                    Console.WriteLine("De acordo com o número 3 é Terça-feira");
                    break;
                case 4:
                    Console.WriteLine("De acordo com o número 4 é Quarta-feira");
                    break;
                case 5:
                    Console.WriteLine("De acordo com o número 5 é Quinta-feira");
                    break;
                case 6:
                    Console.WriteLine("De acordo com o número 6 é Sexta-feira");
                    break;
                case 7:
                    Console.WriteLine("De acordo com o número 7 é Sábado");
                    break;
            }

            //Arrays

            //1. Escreva um programa que peça ao usuário 5 valores numéricos e armazene-os em um Array. Calcule a soma de todos esses números e exiba o resultado na tela.



            int[] valores = new int[5];

            Console.WriteLine("informe o número que deseja adicionar a soma");
            valores[0] = int.Parse(Console.ReadLine());
            Console.WriteLine("informe o número que deseja adicionar a soma");
            valores[1] = int.Parse(Console.ReadLine());
            Console.WriteLine("informe o número que deseja adicionar a soma");
            valores[2] = int.Parse(Console.ReadLine());
            Console.WriteLine("informe o número que deseja adicionar a soma");
            valores[3] = int.Parse(Console.ReadLine());
            Console.WriteLine("informe o número que deseja adicionar a soma");
            valores[4] = int.Parse(Console.ReadLine());

            Console.WriteLine($"A soma dos valores é {valores[0] + valores[1] + valores[2] + valores[3] + valores[4]}");



            //2. Escreva um programa que peça ao usuário 10 números e armazene-os em um Array. O programa deve identificar o maior e o menor número informado pelo usuário.



            int maior = int.MinValue;
            int menor = int.MaxValue;
            int[] numeros = new int[10];
            Console.WriteLine("Diga o primeiro número");
            numeros[0] = int.Parse(Console.ReadLine());

            Console.WriteLine("Diga o segundo número");
            numeros[1] = int.Parse(Console.ReadLine());
            maior = numeros[0] > numeros[1] ? numeros[0] : numeros[1];
            menor = numeros[0] < numeros[1] ? numeros[0] : numeros[1];

            Console.WriteLine("Diga o terceiro número");
            numeros[2] = int.Parse(Console.ReadLine());
            maior = maior > numeros[2] ? maior : numeros[2];
            menor = menor < numeros[2] ? menor : numeros[2];

            Console.WriteLine("Diga o quarto número");
            numeros[3] = int.Parse(Console.ReadLine());
            maior = maior > numeros[3] ? maior : numeros[3];
            menor = menor < numeros[3] ? menor : numeros[3];

            Console.WriteLine("Diga o quinto número");
            numeros[4] = int.Parse(Console.ReadLine());
            maior = maior > numeros[4] ? maior : numeros[4];
            menor = menor < numeros[4] ? menor : numeros[4];

            Console.WriteLine("Diga o sexto número");
            numeros[5] = int.Parse(Console.ReadLine());
            maior = maior > numeros[5] ? maior : numeros[5];
            menor = menor < numeros[5] ? menor : numeros[5];

            Console.WriteLine("Diga o sétimo número");
            numeros[6] = int.Parse(Console.ReadLine());
            maior = maior > numeros[6] ? maior : numeros[6];
            menor = menor < numeros[6] ? menor : numeros[6];

            Console.WriteLine("Diga o oitavo número");
            numeros[7] = int.Parse(Console.ReadLine());
            maior = maior > numeros[7] ? maior : numeros[7];
            menor = menor < numeros[7] ? menor : numeros[7];

            Console.WriteLine("Diga o nono número");
            numeros[8] = int.Parse(Console.ReadLine());
            maior = maior > numeros[8] ? maior : numeros[8];
            menor = menor < numeros[8] ? menor : numeros[8];

            Console.WriteLine("Diga o décimo número");
            numeros[9] = int.Parse(Console.ReadLine());
            maior = maior > numeros[9] ? maior : numeros[9];
            menor = menor < numeros[9] ? menor : numeros[9];

            Console.WriteLine($"O numero maior é: {maior} e o número menor é {menor}");



            //3.Escreva um programa que peça ao usuário 5 nomes e armazene-os em um Array. Após isso exiba os nomes na ordem inversa da qual foram inseridos



            string[] nomes = new string[5];


            Console.WriteLine("Diga o primeiro nome");
            nomes[0] = Console.ReadLine();
            nomes[1] = Console.ReadLine();
            Console.WriteLine("Diga o terceiro nome");
            nomes[2] = Console.ReadLine();
            Console.WriteLine("Diga o quarto nome");
            nomes[3] = Console.ReadLine();
            Console.WriteLine("Diga o quinto nome");
            nomes[4] = Console.ReadLine();
            Console.Clear();

            Console.WriteLine($"{nomes[4]}, {nomes[3]}, {nomes[2]}, {nomes[1]}, {nomes[0]}");



            //Listas

            //1. Escreva um programa que peça ao usuário uma quantidade indeterminada de nomes.
            //Ao final da execução, exiba todos os nomes informados pelo usuário (Sinta-se à vontade para definir o gatilho desejado para encerrar a coleta de nomes).



            List<String> listaNomes = new List<string>();
            string entrada;
            Console.WriteLine("Digite um nome ou 'SAIR' para encerrar:");
            entrada = Console.ReadLine();
            while (entrada.ToUpper() != "SAIR")
            {

                listaNomes.Add(entrada);
                Console.WriteLine("Digite um nome ou 'SAIR' para encerrar:");
                entrada = Console.ReadLine();


            }
            foreach (string name in listaNomes)
                Console.WriteLine(name);




            //2.Escreva um programa que possua uma lista com 10 número de sua preferência, os quais devem estar entre 1 e 100.
            //Peça para o usuário informar um número de 1 a 100 e após isso verifique se o número está presente na lista criada inicialmente.
            //Dê três chances para o usuário acertar o máximo de números.



            List<int> numerosSorte = new List<int> { 54, 23, 87, 15, 5, 67, 83, 24, 50, 28 };
            int tentativas = 0;
            int acertos = 0;
            int erros = 0;
            Console.WriteLine("Vamos testar a sorte!!!");
            Console.WriteLine("Você tem 3 chances, tente acertar os números");
            while (tentativas < 3)
            {
                Console.WriteLine("Qual numero você tentará?");
                int number = int.Parse(Console.ReadLine());
                if (number >= 1 && number <= 100)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (numerosSorte[i] == number)
                        {
                            acertos++;

                        }
                        else
                        {
                            erros++;
                        }
                    }

                    tentativas++;
                }
                else
                {
                    Console.WriteLine("Digite um número válido");
                }

            }
            Console.WriteLine($"Das suas 3 tentativas voce acertou: {acertos} E errou: {erros / 10}");



            //Instrução For

            //1. Escreva um programa que peça ao usuário um número inteiro positivo e calcule o fatorial desse número usando um loop for.
            //Por exemplo: 5! = 5×4×3×2×1 = 120. 3! = 3×2×1 = 6. 0! = 1(por definição).



            int somas = 0;
            Console.WriteLine("Digite o número positivo que deseja fatorar");
            int numeroFatorial = int.Parse(Console.ReadLine());
            somas = numeroFatorial;
            for (int i = 1; i < numeroFatorial; i++)
            {
                somas *= i;
            }
            Console.WriteLine(somas);
            Console.ReadLine();


            //2.Escreva um programa que peça ao usuário um número e exiba a tabuada desse número para o usuário.



            Console.WriteLine("qual numero quer saber a tabuada?");
            int numeroTabuada = int.Parse(Console.ReadLine());
            Console.Clear();
            for (int i = 0; i <= 10; i++)
            {
                Console.WriteLine($"{numeroTabuada}\t x \t{i}\t = \t{numeroTabuada * i}");
            }



            //Instrução While

            //1. Escreva um programa que permita ao usuário inserir números indefinidamente até que um número negativo seja inserido. O programa deve calcular e exibir a soma de todos os números positivos inseridos.





            Console.WriteLine("Digite um número: (digite um negativo para parar)");
            int num = int.Parse(Console.ReadLine());
            int soma = 0;
            while (num >= 0)
            {
                soma += num;
                Console.WriteLine("Digite um número: (digite um negativo para parar");
                num = int.Parse(Console.ReadLine());

            }
            Console.WriteLine(soma);




            //2.Escreva um programa que permita ao usuário inserir números indefinidamente e conte quantos números pares foram inseridos. O programa deve parar quando o número 0 for inserido.






            int pares = 0;
            Console.WriteLine("\"Digite um número (ou '0' para encerrar):");
            int numeroP = int.Parse(Console.ReadLine());

            while (numeroP != 0)
            {

                if (numeroP % 2 == 0)
                {
                    pares++;
                }
                Console.WriteLine("\"Digite um número (ou '0' para encerrar):");
                numeroP = int.Parse(Console.ReadLine());
            }
            Console.WriteLine($"Você digitou {pares} número(s) par(es)");




            //Instrução Foreach

            //2. Escreva um programa que declare uma lista com 5 nomes e exiba-os em tela.



            List<string> listaNome = new List<string> { "Marcos", "João", "Ana", "Julia", "Monica" };
            foreach (string nome2 in listaNome)
            {
                Console.WriteLine(nome);
            }

            //Instrução Do-While





            //1. Escreva um programa que exiba o seguinte Menu para o usuário




            decimal saldo = 1000;
            bool continuar = false;

            do
            {
                Console.WriteLine("Banco +Devs2Blu, Seja bem-vindo!\n");

                int menu;
                while (true)
                {
                    Console.WriteLine("1 - Consultar saldo.\n" +
                        "2 - Realizar depósito.\n" +
                        "3 - Realizar saque.\n" +
                        "4 - SAIR.");
                    if (int.TryParse(Console.ReadLine(), out menu) && menu >= 1 && menu <= 4)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Opção inválida. Por favor, digite um número entre 1 e 4.");
                    }
                }

                switch (menu)
                {
                    case 1:
                        Console.WriteLine($"Seu saldo é: R$ {saldo}.");
                        break;

                    case 2:
                        Console.WriteLine("Qual valor gostaria de depositar?");
                        if (decimal.TryParse(Console.ReadLine(), out decimal deposito) && deposito > 0)
                        {
                            saldo += deposito;
                            Console.WriteLine("Depósito realizado com sucesso.");
                            Console.WriteLine($"Seu saldo atual é: R$ {saldo}.");
                        }
                        else
                        {
                            Console.WriteLine("Valor inválido para depósito.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("Qual valor gostaria de sacar?");
                        if (decimal.TryParse(Console.ReadLine(), out decimal saque) && saque > 0)
                        {
                            if (saque > saldo)
                            {
                                Console.WriteLine("Saque não realizado por falta de limite.");
                            }
                            else
                            {
                                saldo -= saque;
                                Console.WriteLine("Saque realizado com sucesso.");
                                Console.WriteLine($"Seu saldo atual é: R$ {saldo}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Valor inválido para saque.");
                        }
                        break;

                    case 4:
                        continuar = true;
                        break;
                }

                Console.WriteLine("Aperte qualquer tecla para prosseguir.");
                Console.ReadKey();
                Console.Clear();

            } while (!continuar);


        }

    }
}




// control+r+r muda todas as variaveis de uma vez