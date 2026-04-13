🧠 O que é LINQ?

LINQ (Language Integrated Query) permite fazer consultas tipo SQL direto em objetos C#.

👉 Você usa com:

listas (List<T>)
arrays
banco de dados (via Entity Framework)
XML, APIs, etc.
⚙️ Duas formas de usar LINQ
1. 🔹 Query Syntax (parecido com SQL)
var resultado =
    from p in produtos
    where p.Preco > 100
    select p;

👉 Parece SQL → bom pra leitura

2. 🔹 Method Syntax (mais usado no mercado)
var resultado = produtos
    .Where(p => p.Preco > 100)
    .Select(p => p);

👉 Esse é o mais importante dominar

🔥 Métodos essenciais (tem que saber)
📌 Filtro
.Where(x => x.Idade > 18)

👉 Equivale ao WHERE

📌 Seleção (projeção)
.Select(x => x.Nome)

👉 Equivale ao SELECT Nome

📌 Primeiro elemento
.First()
.FirstOrDefault()

👉 Diferença:

First() → erro se vazio
FirstOrDefault() → retorna null/default
📌 Ordenação
.OrderBy(x => x.Nome)
.OrderByDescending(x => x.Idade)
📌 Existência
.Any(x => x.Idade > 18)

👉 retorna true/false

📌 Quantidade
.Count()
📌 Agrupamento
.GroupBy(x => x.Categoria)

👉 parecido com GROUP BY

📌 Soma / média
.Sum(x => x.Preco)
.Average(x => x.Preco)
🧩 Exemplo completo
var nomes = pessoas
    .Where(p => p.Idade > 18)
    .OrderBy(p => p.Nome)
    .Select(p => p.Nome)
    .ToList();

👉 Isso seria tipo:

SELECT Nome
FROM Pessoas
WHERE Idade > 18
ORDER BY Nome