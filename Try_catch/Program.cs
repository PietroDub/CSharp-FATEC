try
{
    Console.WriteLine("Digite o Dividindo");
    int dividendo = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Digite o ");
    int divisor = Convert.ToInt32(Console.ReadLine());
    var resultdo = dividendo / divisor;
    Console.WriteLine($"o resultado de {dividendo}/{divisor} = {resultdo}");

}
catch (FormatException)
{
    Console.WriteLine("Entre com um valor inteiro");
}
catch (Exception ex) when (ex.Message.Contains("format"))
{
    Console.WriteLine("Entre com um valor inteiro");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Divisor não pode ser zero");
}
catch (Exception ex)
{
    Console.WriteLine($"Problema na divisão: {ex.Message}");
}
finally{
    Console.WriteLine("Fim da divisão");
}
