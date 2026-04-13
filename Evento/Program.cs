Console.WriteLine("usando evento");

Pedido pedido = new Pedido();

pedido.OnCriarPedido += EnviarEmail.email;
pedido.OnCriarPedido += EnviarEmail.email;
pedido.criarPedido();

delegate void PedidoEvent();

class Pedido
{
    public event PedidoEvent? OnCriarPedido;
    public void criarPedido()
    {
        Console.WriteLine("Iniciando o criar pedido");
        if(OnCriarPedido != null)
        {
            OnCriarPedido();
        }
    }

}

class EnviarEmail()
{
    public static void email()
    {
        Console.WriteLine("Email inválido");
    }
}

class EnviarSms()
{
    public static void sms()
    {
        Console.WriteLine("Sms inválido");
    }
}