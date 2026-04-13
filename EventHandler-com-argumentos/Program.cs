Console.WriteLine("usando evento");

Pedido pedido = new Pedido();

pedido.OnCriarPedido += EnviarEmail.email;
pedido.OnCriarPedido += EnviarSms.sms;
pedido.criarPedido("sacul@gmail.com", "12098379");

class PedidioEventArgs : EventArgs
{
    public string? Email{ get; set; }
    public string? Telefone { get; set; }

}


class Pedido
{
    public event EventHandler< PedidioEventArgs>? OnCriarPedido;
    public void criarPedido(string email, string telefone)
    {
        Console.WriteLine("Iniciando o criar pedido ");
        if (OnCriarPedido != null)
        {
            OnCriarPedido(this, new PedidioEventArgs
            {
                Email = email, Telefone = telefone
            });
        }
    }

}

class EnviarEmail()
{
    public static void email(Object? sender, PedidioEventArgs e)
    {
        Console.WriteLine($"para {e.Email}");
    }
}

class EnviarSms()
{
    public static void sms(Object? sender, PedidioEventArgs e)
    {
        Console.WriteLine($"para {e.Telefone}");
    }
}