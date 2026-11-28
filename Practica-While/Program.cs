using System;

class Program
{
    static void Main()
    {
        const int IntentosMaximos = 3;
        int intentos = 0, numero = 0;

        while (numero <= 0 && intentos < IntentosMaximos)
        {
            Console.Write("Ingresa un número entero mayor que 0: ");
            if (!int.TryParse(Console.ReadLine(), out numero))
                Console.WriteLine("Entrada inválida. Te quedan " + (IntentosMaximos - ++intentos) + " intentos.");
            else if (numero <= 0)
                Console.WriteLine("El número debe ser mayor que 0. Te quedan " + (IntentosMaximos - ++intentos) + " intentos.");
        }

        if (numero <= 0)
        {
            Console.WriteLine("Se agotaron los intentos. Fin del programa.");
            return;
        }

        int original = numero, cantidad = 0, suma = 0, mayor = 0, pares = 0, impares = 0;
        long invertido = 0;

        while (numero > 0)
        {
            int d = numero % 10;
            cantidad++;
            suma += d;
            if (d > mayor) mayor = d;
            if (d % 2 == 0) pares++; else impares++;
            invertido = invertido * 10 + d;
            numero /= 10;
        }

        Console.WriteLine("\nNúmero analizado: " + original);
        Console.WriteLine("Cantidad de dígitos: " + cantidad);
        Console.WriteLine("Suma de dígitos: " + suma);
        Console.WriteLine("Dígito mayor: " + mayor);
        Console.WriteLine("Dígitos pares: " + pares);
        Console.WriteLine("Dígitos impares: " + impares);
        Console.WriteLine("Número invertido: " + invertido);
        Console.WriteLine("¿Es palíndromo?: " + (original == invertido ? "Sí" : "No"));
    }
}
