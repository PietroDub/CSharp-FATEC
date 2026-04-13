using System;
using System.Collections.Generic;
using System.Text;

namespace ExerciciosLinq
{
    internal class ex4
    {
        // 1)


        // 2)

        List<int> numeros = new List<int> { 5, 2, 4, 9, 20 };

        // ✅ a) Obter o maior número
        var maior = numeros.Max();

        //  👉 Max() já faz exatamente isso — não precisa de Where

        // ✅ b) Somar todos os valores maiores que 10
        var soma = numeros
            .Where(n => n > 10)
            .Sum();

        // 3)

        List<Pessoa> pessoas = new List<Pessoa>
{
    new Pessoa { Nome = "João", Idade = 10 },
    new Pessoa { Nome = "Maria", Idade = 22 },
    new Pessoa { Nome = "Carlos", Idade = 30 },
};

        var maisdezoito = pessoas
            .Where(p => p.Idade > 18)
            .Select(p => p.Nome);

        var alfabetico = pessoas.OrderBy(p => p.Nome);

        class Pessoa
        {
            public string? Nome { get; set; }
            public int? Idade { get; set; }
        }
    }
}
