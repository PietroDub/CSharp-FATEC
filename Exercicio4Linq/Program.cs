// 4)
List<Pedidos> pedidos = new List<Pedidos>
{
    new Pedidos
    {
        Quantidade = 2,
        dataPedido = DateTime.Now,
        produto = new Produto { Nome = "Notebook", Preco = 3500m },
        cliente = new Cliente { Nome = "João", CPF = "111" }
    },
    new Pedidos
    {
        Quantidade = 1,
        dataPedido = DateTime.Now,
        produto = new Produto { Nome = "Mouse", Preco = 100m },
        cliente = new Cliente { Nome = "Maria", CPF = "222" }
    },
    new Pedidos
    {
        Quantidade = 3,
        dataPedido = DateTime.Now,
        produto = new Produto { Nome = "Teclado", Preco = 200m },
        cliente = new Cliente { Nome = "João", CPF = "111" }
    }
};

//a
var pedidoporcliente = pedidos.GroupBy(c => c.cliente);

//b
var acima500 = pedidos
    .Where(p => p.produto.Preco > 500)
    .Select(p => p.cliente.Nome);

//c
var valorporcliente = pedidos
    .GroupBy(p => p.cliente.Nome)
    .Select(g => new
    {
        Cliente = g.Key,
        Total = g.Sum(p => p.Quantidade * p.produto.Preco)
    });

class Produto
{
    public string? Nome { get; set; }
    public decimal? Preco { get; set; }

}


class Cliente
{
    public string? Nome { set; get; }
    public string? CPF { set; get; }
}

class Pedidos
{
    public int Quantidade { get; set; }
    public DateTime dataPedido { get; set; }
    public Produto produto { get; set; }
    public Cliente cliente { get; set; }

}
