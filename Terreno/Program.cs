Console.Write("Ingrese la longitud del terreno en varas: ");
double longitud = Convert.ToDouble(Console.ReadLine());

// Calculo fijo del ancho
double ancho = 5;
double area_varas = longitud * ancho;
double area_manzanas = area_varas / 1428.8;

Console.WriteLine($"El area total del terreno es de: {area_manzanas} manzanas");