// See https://aka.ms/new-console-template for more information

//Operadores Aritméticos

//1. Escreva um programa que leia dois números inteiros e exiba a soma deles.
Console.WriteLine("Escreva o primeiro digito");
var num1 = Console.ReadLine();
Console.WriteLine("Escreva o segundo numero");
var num2 = Console.ReadLine();
Console.WriteLine($"a soma é {int.Parse(num1) + int.Parse(num2)}");

//2.Escreva um programa que leia dois números inteiros e mostre a diferença entre o primeiro e o segundo número.

Console.WriteLine("Escreva o primeiro número");
var numDiferente1 = Console.ReadLine();
Console.WriteLine("Escreva o segundo número");
var numDiferente2 = Console.ReadLine();
Console.WriteLine($"A diferença entre eles é {int.Parse(numDiferente1) - int.Parse(numDiferente2)}");

//3. Escreva um programa que leia dois números inteiros e exiba o produto deles.

Console.WriteLine("Escreva o primeiro número");
var numMult = Console.ReadLine();
Console.WriteLine("Escreva o segundo número");
var numMult2 = Console.ReadLine();
Console.WriteLine($"O produto é {int.Parse(numMult) * int.Parse(numMult2)}");

//4.Escreva um programa que leia dois números inteiros e mostre o resultado da divisão do primeiro pelo segundo. (Considere a divisão inteira, sem ponto flutuante.)

Console.WriteLine("Escreva o primeiro digito");
var numDiv = Console.ReadLine();
Console.WriteLine("Escreva o segundo numero");
var numDiv2 = Console.ReadLine();
Console.WriteLine($"a divisão é {int.Parse(numDiv) / int.Parse(numDiv2)}");

//5.Escreva um programa que leia dois números inteiros e exiba o resto da divisão do primeiro pelo segundo.

Console.WriteLine("Escreva o primeiro digito");
var numResto = Console.ReadLine();
Console.WriteLine("Escreva o segundo numero");
var numResto2 = Console.ReadLine();
Console.WriteLine($"o resto é {int.Parse(numResto) % int.Parse(numResto2)}");

//Operadores de Atribuição

//1.Escreva um programa que declare uma variável inteira, atribua a ela um valor digitado pelo usuário e exiba esse valor.

int numeros;
Console.WriteLine("Diga um número inteiro");
numeros = int.Parse(Console.ReadLine());
Console.WriteLine(numeros);

//2.Escreva um programa que declare uma variável inteira, atribua um valor a ela, depois adicione um valor digitado pelo usuário a essa variável e exiba o resultado.

int numeroqualquer = 3;
Console.WriteLine("digite um valor ");
var numerousuario = Console.ReadLine();
Console.WriteLine($"o resultado é {numeroqualquer + int.Parse(numerousuario)}");

//3.Escreva um programa que declare uma variável inteira, atribua um valor inicial, depois subtraia um valor digitado pelo usuário dessa variável e mostre o resultado.

int numeroqualquer2 = 300;
Console.WriteLine("digite um valor ");
var numerousuario2 = Console.ReadLine();
Console.WriteLine($"o resultado é {numeroqualquer2 - int.Parse(numerousuario2)}");


//4.Escreva um programa que declare uma variável inteira, atribua um valor a ela, multiplique essa variável por um número digitado pelo usuário e exiba o resultado.


int numeroQ = 10;
Console.WriteLine("digite um valor ");
var numeroU = Console.ReadLine();
Console.WriteLine($"o resultado é {numeroQ * int.Parse(numeroU)}");

//5.Escreva um programa que declare uma variável inteira, atribua um valor inicial, divida essa variável por um número digitado pelo usuário e mostre o resultado da divisão.

int numeroV = 300;
Console.WriteLine("digite um valor ");
var numeroUs = Console.ReadLine();
Console.WriteLine($"o resultado é {numeroV / int.Parse(numeroUs)}");

//Operadores Relacionais

//1. Escreva um programa que leia dois números inteiros e exiba se eles são iguais ou não.

Console.WriteLine("Digite um número");
int numero = int.Parse(Console.ReadLine());
Console.WriteLine("Digite mais um número");
int numero2 = int.Parse(Console.ReadLine());
Console.WriteLine(numero == numero2);

//2.Escreva um programa que leia dois números inteiros e exiba se eles são diferentes.

Console.WriteLine("Digite um número");
int numo = int.Parse(Console.ReadLine());
Console.WriteLine("Digite mais um número");
int nume2 = int.Parse(Console.ReadLine());
Console.WriteLine(numo != nume2);

//3.Escreva um programa que leia dois números inteiros e mostre se o primeiro número é maior que o segundo.

Console.WriteLine("Digite um número");
int numM = int.Parse(Console.ReadLine());
Console.WriteLine("Digite mais um número");
int numM2 = int.Parse(Console.ReadLine());
Console.WriteLine(numM > numM2);

//4.Escreva um programa que leia dois números inteiros e exiba se o primeiro número é menor que o segundo.

Console.WriteLine("Digite um número");
int numMeno = int.Parse(Console.ReadLine());
Console.WriteLine("Digite mais um número");
int numMenor = int.Parse(Console.ReadLine());
Console.WriteLine(numMeno < numMenor);

//5.Escreva um programa que leia dois números inteiros e mostre se o primeiro número é maior ou igual ao segundo.

Console.WriteLine("Digite um número");
int numMenoI = int.Parse(Console.ReadLine());
Console.WriteLine("Digite mais um número");
int numMenorI = int.Parse(Console.ReadLine());
Console.WriteLine(numMenoI >= numMenorI);

//Operadores Lógicos

//1.Escreva um programa que leia dois números inteiros e verifique se ambos são maiores que zero usando o operador lógico &&.

Console.WriteLine("Digite um número");
int numMaior0 = int.Parse(Console.ReadLine());
Console.WriteLine("Digite mais um número");
int numMzero = int.Parse(Console.ReadLine());
Console.WriteLine(numMaior0 > 0 && numMzero > 0);



//2.Escreva um programa que leia dois números inteiros e verifique se pelo menos um deles é menor que zero usando o operador lógico ||.

Console.WriteLine("Digite um número");
int numMor = int.Parse(Console.ReadLine());
Console.WriteLine("Digite mais um número");
int numMor2 = int.Parse(Console.ReadLine());
Console.WriteLine(numMor > 0 || numMor2 > 0);

//Operadores Ternários

//1. Escreva um programa que leia a idade de uma pessoa e use o operador ternário para verificar se ela é maior de idade ou não.

Console.WriteLine("Qual sua idade?");
int idade = int.Parse(Console.ReadLine());
Console.WriteLine(idade >= 18 ? "Maior de idade" : "Menor de idade");

//2.Escreva um programa que leia um número inteiro e use o operador ternário para verificar se o número é par ou ímpar.

Console.WriteLine("Diga um número");
int parI = int.Parse(Console.ReadLine());
Console.WriteLine(parI % 2 == 0 ? "Seu numero é par" : "Seu numero é impar");



//3.Escreva um programa que leia um número inteiro e use o operador ternário para exibir "Positivo" se o número for maior que zero, "Negativo" se o número for menor que zero, e "Zero" se for exatamente zero.

Console.WriteLine("Diga um número");
int positivoN = int.Parse(Console.ReadLine());
Console.WriteLine(positivoN == 0  ? "Zero" : (positivoN < 0 ? "negativo" : "positivo"));
