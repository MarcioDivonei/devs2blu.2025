using System;
using MoreDevNauta.Projeto;
using System.Collections.Generic;

var ListaDeAstro = new List<Cadastro>();
var NovaMissao = new List<Lancamento>();
string continuar = "";
bool sair = true;
bool continuarBool = false;


do
{
    Console.WriteLine("Gerenciador de Missões Espaciais\n");

    int menu;
    while (true)
    {
        Console.WriteLine("1 - Cadastrar Astronauta\n" +
            "2 - Realizar lançamentos\n" +
            "3 - Atualizar resultado da missão\n" +
            "4 - Exibir informações de missões\n" +
            "5 - SAIR");
        if (int.TryParse(Console.ReadLine(), out menu) && menu >= 1 && menu <= 5)
            break;
        Console.WriteLine("Opção inválida. Por favor, digite um número entre 1 e 5.");
    }

    switch (menu)
    {
        case 1:
            while (sair)
            {
                Console.WriteLine("Qual o nome do Astronauta:");
                string nome = Console.ReadLine();

                Console.WriteLine("Qual o país de origem:");
                string pais = Console.ReadLine();

                Console.WriteLine("Data de nascimento (DD/MM/AAAA):");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime nascimento))
                {
                    Console.WriteLine("Data inválida!");
                    continue;
                }

                ListaDeAstro.Add(new Cadastro(nome, pais, nascimento));

                Console.WriteLine("Aperte ENTER para continuar ou digite SAIR para sair");
                continuar = Console.ReadLine();
                if (continuar.ToUpper() == "SAIR")
                    sair = false;

                
            }
            break;

        case 2:
            Console.WriteLine("Qual o nome da missão:");
            var nomeMissao = Console.ReadLine();

            Console.WriteLine("Quantos dias a missão irá durar:");
            int dias = int.Parse(Console.ReadLine());

            var missao = new Lancamento(nomeMissao, dias);

            bool adicionarMais = true;
            while (adicionarMais)
            {
                Console.WriteLine("Digite o nome do astronauta que irá participar ou digite SAIR para sair");
                string nomeAstro = Console.ReadLine();
                if (nomeAstro.ToLower() == "sair")
                {
                    break;
                }
                bool astronautaEncontrado = false;
                foreach (var astro in ListaDeAstro)
                {
                    if (astro.Nome.ToLower() == nomeAstro.ToLower())
                    {
                        missao.AdicionarAstro(nomeAstro);
                        Console.WriteLine("Astronauta adicionado!\n");
                        astronautaEncontrado = true;
                        break;
                    }
                }

                if (!astronautaEncontrado)
                {
                    Console.WriteLine("Astronauta não encontrado. Cadastre primeiro.");
                }

            }

            NovaMissao.Add(missao);
            Console.WriteLine($"Missão '{nomeMissao}' criada com {missao.Astro.Count} astronautas!");
            break;

        case 3:
            Console.WriteLine("Digite o nome da missão a ser atualizada:");
            string nomeBusca = Console.ReadLine();

            Lancamento missaoAtualizar = null;

            foreach (var missaoLista in NovaMissao)
            {
                if (missaoLista.Missao.ToLower() == nomeBusca.ToLower())
                {
                    missaoAtualizar = missaoLista;
                    break;
                }
            }

            if (missaoAtualizar != null)
            {
                Console.WriteLine("A missão foi um sucesso? (sim/não)");
                string sucesso = Console.ReadLine();
                bool resultado = sucesso.ToLower().StartsWith("s");

                Console.WriteLine("Adicione detalhes sobre a missão:");
                string detalhes = Console.ReadLine();

                missaoAtualizar.Sucesso = resultado;
                missaoAtualizar.Detalhes = detalhes;

                Console.WriteLine("Missão atualizada com sucesso.");
            }
            else
            {
                Console.WriteLine("Missão não encontrada.");
            }
            break;

        case 4:
            foreach(Lancamento lancamento in NovaMissao)
            {
                
                Console.WriteLine($"Missão:\t\t{lancamento.Missao}\nDuração:\t{lancamento.Dias} Dias");
                
                foreach(string astronauta in  lancamento.Astro)
                {
                    Console.WriteLine($"Astronauta:\t{astronauta}");
                }
                Console.WriteLine($"Sucesso:\t{ lancamento.Sucesso}\nDetalhes:\t{ lancamento.Detalhes}\n");

            }
            break;
        default:
            continuarBool = true;
            break;
    }

    Console.WriteLine($"Total de lançamentos realizados: {NovaMissao.Count}");
    Console.WriteLine("Aperte qualquer tecla para prosseguir.");
    Console.ReadKey();
    Console.Clear();

} while (!continuarBool);
