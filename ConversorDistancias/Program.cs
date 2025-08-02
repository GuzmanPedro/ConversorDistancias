using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Conversor de Distancias ===");
        Console.WriteLine("1. Kilómetros a Millas");
        Console.WriteLine("2. Millas a Kilómetros");
        Console.Write("Seleccione una opción (1 o 2): ");
        int opcion = int.Parse(Console.ReadLine());

        if (opcion == 1)
        {
            Console.Write("Ingrese la distancia en kilómetros: ");
            double km = double.Parse(Console.ReadLine());

            Kilometros distanciaKm = new Kilometros(km);
            Millas distanciaMillas = distanciaKm.A_Millas();

            Console.WriteLine($"{km} km = {distanciaMillas.Valor:F4} millas");
        }
        else if (opcion == 2)
        {
            Console.Write("Ingrese la distancia en millas: ");
            double mi = double.Parse(Console.ReadLine());

            Millas distanciaMillas = new Millas(mi);
            Kilometros distanciaKm = distanciaMillas.A_Kilometros();

            Console.WriteLine($"{mi} millas = {distanciaKm.Valor:F4} km");
        }
        else
        {
            Console.WriteLine("Opción inválida.");
        }
    }
}
