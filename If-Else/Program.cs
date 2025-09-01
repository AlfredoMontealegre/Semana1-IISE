int num;
Console.WriteLine("Programa de positivdad de un valor");
Console.Write("Digita un numero: ");
num = Convert.ToInt32(Console.ReadLine());
if (num == 0)
{
    Console.WriteLine("El numero es cero");
}
else if (num > 0)
{
    Console.WriteLine("El numero es positivo");
}
else
{
    Console.WriteLine("El numero es negativo");
}