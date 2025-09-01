Console.Write("Ingrese la longitud: ");
double longitud = Convert.ToDouble(Console.ReadLine());

Console.Write("Ingrese el ancho: ");
double ancho = Convert.ToDouble(Console.ReadLine());

Console.Write("Ingrese la altura: ");
double altura = Convert.ToDouble(Console.ReadLine());

double volumen = longitud * ancho * altura;

Console.WriteLine($"El volumen total de agua es {volumen} metros cubicos");