using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa el numero de lados: ");
        int lados = int.Parse(Console.ReadLine());

        int contador = 1;

        while (contador <= lados * lados)
        {
            Console.Write("3 ");
            if (contador % lados == 0) Console.WriteLine();
            contador++;
        }
    }
}
