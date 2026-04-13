ContaBancaria conta = new ContaBancaria(300.00m);
try
{
    conta.Sacar("100");
} catch (SaldoInsuficienteException ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    conta.Sacar("300");
}
catch (SaldoInsuficienteException ex)
{
    Console.WriteLine(ex.Message);
}

public class ContaBancaria { 
public decimal Saldo { get; set; }
    public ContaBancaria(decimal saldoinicial
    )
    {
        Saldo = saldoinicial;
    }

    public void Sacar(string ValorTexto)
    {
        try
        {
            decimal valor = decimal.Parse(ValorTexto);
            if(valor > Saldo)
            {
                throw new SaldoInsuficienteException($"Saldo insufiente. Tentativa de saque: {valor}");
            }
            Saldo -= valor;
            Console.WriteLine($"Saldo atual: R${Saldo}");
        }
        catch (FormatException fe)
        {
            throw new ApplicationException("Erro ao converter do saque", fe);
        }
        finally
        {
            Console.WriteLine("Fim do saque");
        }
    }
}

public class SaldoInsuficienteException : Exception
{
    public SaldoInsuficienteException(string mensagem) : base(mensagem) { }

    public SaldoInsuficienteException(string mensagem, Exception innerException) : base(mensagem, innerException) { }
}