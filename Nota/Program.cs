int calificacion = 85;
Console.WriteLine("=== CENTRO DE CALIFICACIONES ===");
Console.WriteLine("Ingrese su calificacion: ");
calificacion = Convert.ToInt32(Console.ReadLine());

if (calificacion >= 70)
{
    Console.WriteLine("Aprobaste 🥳");
}
else if (calificacion >= 50 && calificacion <= 69)
{
    Console.WriteLine("Reparacion 😨");
}
else if (calificacion <= 50)
{
    Console.WriteLine("Reprobaste 😭");
}