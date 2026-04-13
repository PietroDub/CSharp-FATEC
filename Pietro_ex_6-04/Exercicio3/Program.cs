Botao btn1 = new Botao();
btn1.Clique += ContadorCliques.clicou;
btn1.SimularClique();
btn1.SimularClique();
btn1.SimularClique();
btn1.SimularClique();

class Botao
{
    public event EventHandler? Clique;
    public void SimularClique()
    {
        Clique(this, EventArgs.Empty);
    }

}

class ContadorCliques
{
    static int cliques { get; set; }

    public static void clicou(Object? sender, EventArgs e)
    {
        cliques = cliques + 1;
        Console.WriteLine(cliques);
        Console.WriteLine("Clicou!");
    }

    }