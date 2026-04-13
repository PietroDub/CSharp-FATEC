ArCondicionado ar = new ArCondicionado();
ar.Temperatura = 20;
ar.LimiteInferior = 5;
ar.LimiteSuperior = 10;
ar.AlarmeTemperatura += Monitor.Temperatura;
ar.dispararAlarme();

ar.AjustarTemperatura(8);

delegate void ArEvent();
class ArCondicionado
{
    public double? Temperatura { get; set; }

    public int? LimiteSuperior { get; set; }

    public int? LimiteInferior { get; set; }

    public event ArEvent? AlarmeTemperatura;


    public void dispararAlarme()
    {
        if (AlarmeTemperatura != null)
        {
            if (Temperatura > LimiteSuperior)
            {
                AlarmeTemperatura();
            } else
            if (Temperatura < LimiteInferior)
            {
                AlarmeTemperatura();
                }
                else
                {
                    Console.WriteLine("Tudo certo!");
                }
        }
    }

    public void AjustarTemperatura(double? newtemperatura)
    {
        Temperatura = newtemperatura;

        dispararAlarme();
    } 
}

class Monitor
{
    public static void Temperatura()
    {
        Console.WriteLine("Ultrapassou o limite!");
    }
}
