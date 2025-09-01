Console.Write("Ingrese la velocidad en km/h: ");
double velocidad = Convert.ToDouble(Console.ReadLine());

// Se definen las variables
double distancia = 40;
double tiempo = distancia / velocidad;

Console.WriteLine($"El tiempo total del viaje es de {tiempo} horas");