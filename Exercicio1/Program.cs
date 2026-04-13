// Exercicio 1: Operações aritimeticas
Operacao soma = Somar;
soma(1, 2);

static void Somar(double n1, double n2)
{
    Console.WriteLine(n1 + n2);
}
static void Subtrair(double n1, double n2)
{
    Console.WriteLine(n1 - n2);
}
static void Multiplicar(double n1, double n2)
{
    Console.WriteLine(n1 * n2);
}
static void Dividir(double n1, double n2)
{
    Console.WriteLine(n1 / n2);
}

public delegate void Operacao(double n1, double n2);