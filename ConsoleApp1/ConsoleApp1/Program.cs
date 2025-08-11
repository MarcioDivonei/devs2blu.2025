//using System.Text;

//string nome = "Márcio";
//string sobrenome = "Solochinski";

////concatenação tipo 1
//Console.WriteLine("concatenação simples: " + nome);

////concatenação tipo 2

//string nomeCompleto = string.Format("concatenação com tamplate: {0} {1} ", nome, sobrenome);
//Console.WriteLine(nomeCompleto);

////interpolação
//string nomeCompletasso = $"Interpolação: {nome} {sobrenome}";
//Console.WriteLine(nomeCompletasso);

//var sb = new StringBuilder();
//sb.AppendLine("Dados de usuario");
//sb.AppendLine("Nome: Marcio");
//sb.AppendLine($"Sobrenome: {sobrenome}");
//sb.AppendLine("Natural: PR");

//Console.WriteLine(sb.ToString());


//Console.WriteLine("Me informe a sua idade :)");
//var idade = int.Parse(Console.ReadLine());

//if (idade >= 18)
//{
//    Console.WriteLine("Você é maior de idade!");
//}

//else
//{
//    Console.WriteLine("Você é menor de idade!");

//}


//Console.WriteLine("Informe seu nome");

//var nome = Console.ReadLine();
//if (nome.ToLower() == "ana" || nome.ToLower() == "maria" || nome.ToLower() == "joão" || nome.ToLower() == "josé" || nome.ToLower() == "carlos" )
//{
//    Console.WriteLine($"Pode entrar {nome}");
//}
//else
//{
//    Console.WriteLine($"Desculpe {nome}, mas seu nome não está na lista.");

//}
#region aula 1
////const string nome_fundador = "Otavio solochinski";

////const int raiz_quadrada_25 = 5;

////float pi = 3.1415f;

////bool legal = false;

////string top = "abcedario";

////double numero = 5;

////char a = 'a';

////Console.WriteLine("qual dia voce nasceu?");
////var diaTexto = Console.ReadLine();

////Console.WriteLine("qual mes que vc nasceu?");
////var mesTexto = Console.ReadLine();

////Console.WriteLine("qual ano vc nasceu?");
////var anoTexto  = Console.ReadLine();

////int dia = int.Parse(diaTexto);
////int mes = int.Parse(mesTexto);
////int ano = int.Parse(anoTexto);


//////Console.WriteLine($"Data de nascimento: {dia}/{mes}/{ano}");

////var data = new DateTime(ano, mes, dia);
////Console.WriteLine(data.ToString("dd/MM/yyyy"));

////Console.WriteLine($"5 + 7= {5 + 7}");
////Console.WriteLine($"5 - 7 = {5 - 7}");
////Console.WriteLine($"2 * 10= {2 * 10}");
////Console.WriteLine($"10 / 3= {10.0 / 3.0}");
////Console.WriteLine($"10 % 3= {10 % 3}");


////var B = 10;
////Console.WriteLine($"B = {B}");

////B = 20;
////Console.WriteLine($"B = {B}");

////B += 30;
////Console.WriteLine($"B = {B}");

////B -= 25;
////Console.WriteLine($"B = {B}");

////B *= 250;
////Console.WriteLine($"B = {B}");

////B /= 125;
////Console.WriteLine($"B = {B}");

////B %= 1;
////Console.WriteLine($"B = {B}");

////B++;
////Console.WriteLine($"B = {B}");

////B--;
////Console.WriteLine($"B = {B}");


////Console.WriteLine($"B = {B}");

////var resultado = 10.3 / 6.36;
////Console.WriteLine(resultado);

////var resultadoBonito = resultado.ToString("F2");
////Console.WriteLine(resultadoBonito);

////var numeroInteiro = 23;
////Console.WriteLine($"{numeroInteiro}");
////Console.WriteLine($"{numeroInteiro.ToString("D5")}");

////Console.WriteLine(1 == 1);
////Console.WriteLine(1 != 1);

////Console.WriteLine(1 > 1);
////Console.WriteLine(1 < 1);
////Console.WriteLine(1 >= 1);
////Console.WriteLine(1 <= 1);
////Console.WriteLine(1 == 1);

////int media = 10;
////int presenca = 69;
////Console.WriteLine(media >= 7 && presenca >= 75);

////bool tenhoBicicleta = false;
////bool tenhoPasse = false;
////bool tenhoCarro = false;

////Console.WriteLine(tenhoBicicleta || tenhoPasse || tenhoCarro);

////bool tahQuente = true;
////Console.WriteLine(!tahQuente);


////string resultadoTernario = tahQuente ? "vai pegar" : "nao vai pegar";
////string saida = $"hoje o chevete {resultadoTernario}";

////Console.WriteLine(saida);


////----------------------------------------------------------------------------------------//

////ATIVIDADE ARITMETICAS

////exercicio 01

//Console.WriteLine("primeiro numero:");
//var numero1 = Console.ReadLine();
//Console.WriteLine("segundo numero:");
//var numero2 = Console.ReadLine();

//Console.WriteLine($"A soma deu:{int.Parse(numero1) + int.Parse(numero2)}");

////exercicio 02

//Console.WriteLine("primeiro numero:");
//var numero3 = Console.ReadLine();
//Console.WriteLine("segundo numero:");
//var numero4 = Console.ReadLine();

//Console.WriteLine($"A diferença é: {int.Parse(numero3) - int.Parse(numero4)}");

////exercicio 03

//Console.WriteLine("primeiro numero:");
//var numero5 = Console.ReadLine();
//Console.WriteLine("segundo numero:");
//var numero6 = Console.ReadLine();

//Console.WriteLine($"O produto dos dois numero é: {int.Parse(numero5) * int.Parse(numero6)}");

////exercicio 04

//Console.WriteLine("primeiro numero:");
//var numero7 = Console.ReadLine();
//Console.WriteLine("segundo numero:");
//var numero8 = Console.ReadLine();

//Console.WriteLine(int.Parse(numero7) < int.Parse(numero8));

////exercicio 05

//Console.WriteLine("primeiro numero:");
//var numero9 = Console.ReadLine();
//Console.WriteLine("segundo numero:");
//var numero10 = Console.ReadLine();

//Console.WriteLine(int.Parse(numero9) <= int.Parse(numero10));

////ATIVIDADE ATRIBUIÇÃO

////exercicio 01

//int a;

//Console.WriteLine("que valor quer atribuir?");
//a = int.Parse(Console.ReadLine());
//Console.WriteLine(a);

////exercicio 02

//int b;
//b = 2;

//Console.WriteLine("valor atribuido sera:");
//b += int.Parse(Console.ReadLine());
//Console.WriteLine(b);

////exercicio 03

//int c;
//c = 3;

//Console.WriteLine("escolha um numero para subtrair:");
//c -= int.Parse(Console.ReadLine());
//Console.WriteLine(c);

////exercicio 04

//int d;
//d = 5;
//Console.WriteLine("qual numero sera multiplicado pela variavel?");
//d *= int.Parse(Console.ReadLine());
//Console.WriteLine(d);

////exercicio 05

//int e;
//e = 8;
//Console.WriteLine("por qual numero a variavel vai ser dividida?");
//e /= int.Parse(Console.ReadLine());
//Console.WriteLine(e);

////ATIVIDADE RELACIONAIS

////exercicio 01

//Console.WriteLine("primeiro numero:");
//int number1 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int number2 = int.Parse(Console.ReadLine());
//Console.WriteLine(number1 == number2);

////exercicio 02

//Console.WriteLine("primeiro numero:");
//int number3 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int number4 = int.Parse(Console.ReadLine());
//Console.WriteLine(number3 != number4);

////exercicio 03

//Console.WriteLine("primeiro numero:");
//int number5 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int number6 = int.Parse(Console.ReadLine());
//Console.WriteLine(number5 > number6);

////exercicio 04

//Console.WriteLine("primeiro numero:");
//int number7 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int number8 = int.Parse(Console.ReadLine());
//Console.WriteLine(number7 < number8);

////exercicio 05

//Console.WriteLine("primeiro numero:");
//int number9 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int number10 = int.Parse(Console.ReadLine());
//Console.WriteLine(number9 >= number10);

////ATIVIDADE LOGICOS

////exercicio 01

//Console.WriteLine("primeiro numero:");
//int numero_inteiro1 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int numero_inteiro2 = int.Parse(Console.ReadLine());
//Console.WriteLine(numero_inteiro1 > 0 && numero_inteiro2 > 0);

////exercicio 02

//Console.WriteLine("primeiro numero:");
//int numero_inteiro3 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int numero_inteiro4 = int.Parse(Console.ReadLine());
//Console.WriteLine(numero_inteiro3 < 0 || numero_inteiro4 < 0);

////ATIVIDADE TERNÁRIOS

////exercicio 01

//Console.WriteLine("qual sua idade?");
//int idade = int.Parse(Console.ReadLine());
//var resultado = idade >= 18 ? "Maior de idade" : "Menor de idade";
//Console.WriteLine(resultado);

////exercicio 02

//Console.WriteLine("escolha seu numero:");
//int numero_aleatorio = int.Parse(Console.ReadLine());
//Console.WriteLine(numero_aleatorio % 2 == 0 ? "par" : "impar");

////exercicio 03

//Console.WriteLine("escolha seu numero:");
//int numero_aleatorio2 = int.Parse(Console.ReadLine());
//Console.WriteLine(numero_aleatorio2 > 0 ? " positivo": (numero_aleatorio2 < 0 ?"negativo" : "zero"));
#endregion


//Console.WriteLine("me informe a sua idade :)");
//var idade = int.Parse(Console.ReadLine());
//if (idade > 50)
//{
//    Console.WriteLine("voce é muito experiente!");
//}
//else if(idade >= 18)
//{
//    Console.WriteLine("voce é maior de idade");
//}
//else
//{
//    Console.WriteLine("voce é menor de idade");
//}

//Console.WriteLine("qual o seu nome?");
//var resultado = Console.ReadLine();
//if (resultado.ToLower() == "maria" || resultado.ToLower() == "ana" || resultado.ToLower() == "joão" || resultado.ToLower() == "José" || resultado.ToLower() == "Carlos")
//{
//    Console.WriteLine($"Pode entrar {resultado}!");
//}
//else
//{
//    Console.WriteLine($"Desculpe {resultado}, mas seu nome não está na lista");
//}





//Aula.MaosNaMassa.PraticaIfElse.Executar();

//Console.ReadLine();


//char letra = 'A';

//switch (letra)
//{
//    case 'A':
//        Console.WriteLine("Essa letra é a letra A!");
//        break;
//    case 'F':
//        Console.WriteLine("Essa letra é a letra F!");
//        break;
//    default:
//        Console.WriteLine("Essa letra eu não conheço");
//        break;
//}

//Console.WriteLine("Diga seu nome");
//string nome = Console.ReadLine();
//char primeiraletra = nome.ToUpper()[0];

//switch (primeiraletra)
//{
//    case 'K':
//    case 'L':
//    case 'M':
//    case 'N':
//    case 'O':
//    case 'P':
//    case 'Q':
//    case 'R':
//    case 'S':
//        Console.WriteLine("Fila 01");
//        break;
//    case 'A':
//    case 'B':
//    case 'C':
//    case 'D':
//    case 'E':
//    case 'F':
//    case 'G':
//    case 'H':
//    case 'I':
//    case 'J':
//        Console.WriteLine("Fila 02");
//        break;
//    case 'T':
//    case 'U':
//    case 'V':
//    case 'W':
//    case 'X':
//    case 'Y':
//    case 'Z':
//        Console.WriteLine("Fila 03");
//        break;
//    default: 
//        Console.WriteLine("Nome invalido tente novamente");
//        break;



//}

//string[] nomes = new string[5];
//var nomesPreenchidos = new[] { "Marco", "Ana", "João" };

//nomes[0] = "Marcio";
//nomes[1] = "Anna";

//Console.WriteLine(nomes);

//string[] nomes = new string[5];
//float[] notas = new float[5];

//Console.WriteLine("Qual o nome do aluno");
//nomes[0] = Console.ReadLine();
//Console.WriteLine("Qual a nota do aluno");
//notas[0] = float.Parse(Console.ReadLine());

//Console.WriteLine("Qual o nome do aluno");
//nomes[1] = Console.ReadLine();
//Console.WriteLine("Qual a nota do aluno");
//notas[1] = float.Parse(Console.ReadLine());

//Console.WriteLine("Qual o nome do aluno");
//nomes[2] = Console.ReadLine();
//Console.WriteLine("Qual a nota do aluno");
//notas[2] = float.Parse(Console.ReadLine());

//Console.WriteLine("Qual o nome do aluno");
//nomes[3] = Console.ReadLine();
//Console.WriteLine("Qual a nota do aluno");
//notas[3] = float.Parse(Console.ReadLine());

//Console.WriteLine("Qual o nome do aluno");
//nomes[4] = Console.ReadLine();
//Console.WriteLine("Qual a nota do aluno");
//notas[4] = float.Parse(Console.ReadLine());

//Console.WriteLine("Notas de alunos\n");
//Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=\n");
//Console.WriteLine($"{nomes[0]}: {notas[0]}");
//Console.WriteLine($"{nomes[1]}: {notas[1]}");
//Console.WriteLine($"{nomes[2]}: {notas[2]}");
//Console.WriteLine($"{nomes[3]}: {notas[3]}");
//Console.WriteLine($"{nomes[4]}: {notas[4]}");
//Console.WriteLine("\n=-=-=-=-=-=-=-=-=-=-=-=-=-=");

//List<string> listaAlunos = new List<string>();

//using System.Runtime.Serialization.Formatters;

//List<string> pessoas = new List<string>();

//pessoas.Add("Marcio");
//pessoas.Add("Maria");
//Console.WriteLine(pessoas[]);


Aula.MaosNaMassa.Exercicio2.Executar();


// enumeradores

//public enum DiaSemana
//{
//    Domingo = 1,
//    segunda = 2,
//    terça = 3,
//    Quarta = 4,
//    Quinta = 5, cursor control control ativa ele na variavel de um switch
//    Sexta = 6, usar o DiaSemana para chamar ele
//    Sabado = 7
//}


















                    