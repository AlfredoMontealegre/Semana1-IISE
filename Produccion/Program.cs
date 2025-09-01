Console.Write("Ingrese el volumen: ");
double litros_vaca = Convert.ToDouble(Console.ReadLine());

Console.Write("Ingrese el número total de vacas ordeñadas: ");
int num_vacas = Convert.ToInt32(Console.ReadLine());

double litros_total = litros_vaca * num_vacas;
double baldes = litros_total / 20;

Console.WriteLine($"La cantidad total de baldes de leche son {baldes}");