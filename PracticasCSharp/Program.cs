int temperatura = 700;
if (temperatura >= 800)
{
    Console.WriteLine("PELIGRO: Apagar reactor");
}
else if (temperatura >= 600)
{
    Console.WriteLine("ADVERTENCIA: Temperatura elevada");
}
else
{
    Console.WriteLine("Reactor funcionando normalmente");

}