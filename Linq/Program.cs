// Ex1

int[] numeros = { 1, 2, 3, 4, 5, 6 };

var pares = from n in numeros
            where n % 2 == 0
            select n;

foreach (var n in pares)
{
    Console.WriteLine(n);
}

Console.WriteLine("\nExemplo usando Lambda:");
var pares2 = numeros.Where(n => n % 2 == 0);

foreach (var n in pares2)
{
    Console.WriteLine(n);
}

// Ex2
List<string> nomes = new List<string>() { "Ana", "Maria", "Paulo", "Pedro", "Lais", "Hugo" };

var resultado1 = from n in nomes
                where n.Contains('o')
                select n;

foreach (var nome in resultado1)
{
    Console.WriteLine(nome);
}

// produto ex

var listaProdutos = Produto.GetProdutos();

//
Console.WriteLine("Produtos Eletrônicos:");
var produtosEletronicos = listaProdutos.Where(p => p.Categoria == "Eletrônicos");
Produto.Mostrar(produtosEletronicos);

//
Console.WriteLine("\nProdutos caros com estoque maior do que 5:");
var produtosCaros = listaProdutos.Where(p => p.Preco >= 1000 && p.Estoque > 5);
Produto.Mostrar(produtosCaros);

//
Console.WriteLine("\nProdutos com estoque menor do que 15 ordenado pelo nome:");
var estoqueBaixo = listaProdutos.Where(p => p.Estoque < 15).OrderBy(p => p.Nome);
Produto.Mostrar(estoqueBaixo);

//
Console.WriteLine("\nProdutos ordenados por categoria e nome:");
var produtosOrdenados = listaProdutos.OrderBy(p => p.Categoria).ThenBy(p => p.Nome);
Produto.Mostrar(produtosOrdenados);

// com new Produto
//var resultado = listaProdutos.Where(p => p.Preco < 500).OrderBy(p => p.Nome)
//    .Select(p => new Produto
//    {
//        Nome = p.Nome.ToUpper(),
//        Preco = p.Preco * 1.1
//    ,
//        Id = p.Id,
//        Estoque = p.Estoque,
//        Categoria = p.Categoria
//    });
//Produto.Mostrar(resultado);

var resultado = listaProdutos.Where(p => p.Preco < 500).OrderBy(p => p.Nome)
    .Select(p => new {nomeProduto = p.Nome.ToUpper(), PrecoMod = p.Preco * 1.1});
    Produto.MostrarAnonimo(resultado);

double media = listaProdutos.Where(p => p.Categoria == "Eletrônicos").Average(p => p.Preco);
Console.WriteLine($"Média = {media}");

public class Produto
{
    public int Id { get; set; }
    public string? Nome { get; set; }
    public double Preco { get; set; }
    public int Estoque { get; set; }
    public string? Categoria { get; set; }

    public static List<Produto> GetProdutos()
    {
        List<Produto> produtos =
        [
            new() { Id = 1, Nome = "Camisa", Preco = 29.99, Estoque = 50, Categoria = "Roupas" },
            new() { Id = 2, Nome = "Meia", Preco = 20.99, Estoque = 100, Categoria = "Roupas" },
            new() { Id = 3, Nome = "Tênis Nike", Preco = 400.50, Estoque = 10, Categoria = "Calçados" },
            new() { Id = 4, Nome = "Celular", Preco = 5000, Estoque = 150, Categoria = "Eletrônicos" },
            new() { Id = 5, Nome = "Mochila", Preco = 150.15, Estoque = 50, Categoria = "Acessórios" },
            new() { Id = 6, Nome = "Relógio", Preco = 320.99, Estoque = 15, Categoria = "Acessórios" },
            new() { Id = 7, Nome = "Cadeira", Preco = 260.20, Estoque = 150, Categoria = "Móveis" },
            new() { Id = 8, Nome = "Mesa", Preco = 930, Estoque = 30, Categoria = "Móveis" },
            new() { Id = 9, Nome = "Smart TV", Preco = 1500.80, Estoque = 5, Categoria = "Eletrônicos" },
            new() { Id = 10, Nome = "Notebook", Preco = 6900.75, Estoque = 100, Categoria = "Eletrônicos" },
        ];

        return produtos;
    }

    public static void Mostrar(IEnumerable<Produto> produtos)
    {
        foreach (Produto prod in produtos)
        {
            Console.WriteLine($"{prod.Id} - {prod.Nome} | {prod.Preco} | {prod.Estoque} | {prod.Categoria}.");
        }
    }

    public static void MostrarAnonimo(IEnumerable<dynamic> produtos)
    {
        foreach (var prod in produtos)
        {
            Console.WriteLine($"{prod.nomeProduto} | {prod.PrecoMod} ");
        }
    }
}