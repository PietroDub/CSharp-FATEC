try
{
    A.ExecutandoA();

} catch (Exception ex)
{
    Console.WriteLine($"A exceção foi tratada na chamada de A:{ex.Message}");
}
class A
{
    public static void ExecutandoA()
    {
        //try
        //{
        B.ExecutandoB();
        //}
        //catch (Exception e) {
        //    Console.WriteLine($"A exceção foi tratada em B: {e.Message}");        
        //}    }
    }


    class B
    {
        public static void ExecutandoB()
        {
            //try
            //{
            C.ExecutandoC();
            //}
            //catch (Exception e) {
            //    Console.WriteLine($"A exceção foi tratada em B: {e.Message}");        
            //}
        }
    }

    class C
    {
        public static void ExecutandoC()
        {
            throw new NotImplementedException("O método não foi implementado em C");
        }
    }
}