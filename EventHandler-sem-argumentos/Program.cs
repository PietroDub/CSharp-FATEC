Console.WriteLine("usando evento");

Pedido pedido = new Pedido();

pedido.OnCriarPedido += EnviarEmail.email;
pedido.OnCriarPedido += EnviarSms.sms;
pedido.criarPedido();

class Pedido
{
    public event EventHandler? OnCriarPedido;
    public void criarPedido()
    {
        Console.WriteLine("Iniciando o criar pedido");
        if (OnCriarPedido != null)
        {
            OnCriarPedido(this, EventArgs.Empty);
        }
    }

}

class EnviarEmail()
{
    public static void email(Object? sender, EventArgs e)
    {
        Console.WriteLine("Email inválido");
    }
}

class EnviarSms()
{
    public static void sms(Object? sender, EventArgs e)
    {
        Console.WriteLine("Sms inválido");
    }
}