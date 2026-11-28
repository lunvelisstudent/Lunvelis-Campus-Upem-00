using System;

class Program
{
    static void Main()
    {
        // ===== Parte 1: Validación de la entrada =====
        const int IntentosMaximos = 3;
        int intentos = 0;
        int numero = 0;
        bool valido = false;

        Console.WriteLine("=== Analizador de dígitos ===");

        while (!valido && intentos < IntentosMaximos)
        {
            Console.Write("Ingresa un número entero mayor que 0: ");
            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out numero))
            {
                intentos++;
                Console.WriteLine("Entrada inválida. Te quedan " + (IntentosMaximos - intentos) + " intentos.");
            }
            else if (numero <= 0)
            {
                intentos++;
                Console.WriteLine("El número debe ser mayor que 0. Te quedan " + (IntentosMaximos - intentos) + " intentos.");
            }
            else
            {
                valido = true;
            }
        }

        if (!valido)
        {
            Console.WriteLine("Se agotaron los intentos. Fin del programa.");
            return;
        }

        // ===== Parte 2: Análisis de dígitos =====
        int original = numero; // copia, porque el ciclo modifica "numero"

        int cantidad = 0;
        int suma = 0;
        int mayor = 0;
        int pares = 0;
        int impares = 0;
        long invertido = 0;

        while (numero > 0)
        {
            int digito = numero % 10;   // último dígito

            cantidad++;
            suma += digito;

            if (digito > mayor)
                mayor = digito;

            if (digito % 2 == 0)
                pares++;
            else
                impares++;

            invertido = invertido * 10 + digito;

            numero = numero / 10;       // quitar el último dígito
        }

        // ===== Parte 3: Resultado =====
        bool esPalindromo = (original == invertido);

        Console.WriteLine();
        Console.WriteLine("Número analizado: " + original);
        Console.WriteLine("Cantidad de dígitos: " + cantidad);
        Console.WriteLine("Suma de dígitos: " + suma);
        Console.WriteLine("Dígito mayor: " + mayor);
        Console.WriteLine("Dígitos pares: " + pares);
        Console.WriteLine("Dígitos impares: " + impares);
        Console.WriteLine("Número invertido: " + invertido);

        if (esPalindromo)
            Console.WriteLine("¿Es palíndromo?: Sí");
        else
            Console.WriteLine("¿Es palíndromo?: No");
    }
}
