Console.Write("Ingrese la velocidad: ");
double velocidad = Convert.ToDouble(Console.ReadLine());

Console.Write("Ingrese el tiempo en horas: ");
double tiempo = Convert.ToDouble(Console.ReadLine());

double distancia = velocidad * tiempo;

Console.WriteLine($"La distancia total recorrida es de {distancia} km");