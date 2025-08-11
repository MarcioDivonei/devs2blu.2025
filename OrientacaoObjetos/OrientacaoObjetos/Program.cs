

//using OrientacaoObjetos.Classes;
using OrientacaoObjetos.Classes.MaoNaMassa;

//var chevette = new Carro();

//chevette.Marca = "Chevrolett";
//chevette.Modelo = "Chevette tubarão";
//chevette.Ano = 1975;

//var corsa = new Carro();
//corsa.Marca = "Chevrolett";
//corsa.Modelo = "Corsa";
//corsa.Ano = 1998;

//corsa.Acelerar(250);
//chevette.Acelerar(500);


//Animal cachorro = new Animal()
//{
//    nome = "AU AU",
//    nomeCientifico = "canis lupus",
//    idade = 1,

//};




//cachorro.Comer();


//var Calculadora = new Calculadora();

//Calculadora.Dividir(7, 6);
//Calculadora.Multiplicar(8, 9);
//Calculadora.Somar(10, 11);
//Calculadora.Subtrair(11, 12);

//var aluno = new Aluno("marcio", 18, "345667", true , 7, 3);
//aluno.CalcularIdadeEmMeses();
//aluno.ExibirInfo();
//aluno.AprovarTransferencia();

//var conta = new ContaBancaria("marcio", 1000, TipoConta.Corrente);

//conta.ExibirSaldo();
//conta.Depositar(250);
//conta.Sacar(300);

//var produto = new Produto("Camiseta", 23.99, 1);

//produto.ExibirInfo();
//produto.AtualizarEstoque();
//Produto.Padrao(produto.Preco);
//var cestaDeCompras = new List<Produto>()
//{
//    new Produto("Cochinha", 6),
//    new Produto("Chocoleite", 10)
//};
//var minhasCompras = Produto.Comprar(cestaDeCompras, 50, out double troco2);

//var minhaCamisa = Produto.Comprar(cestaDeCompras, 210, out double troco);
double a = 300, b = 300, c = 300;

RefTest.AlterarValores(ref a, ref b, ref c);
Console.WriteLine($"Valor 1:\t{a}\nValor 2:\t{b}\nValor 3:\t{c}");