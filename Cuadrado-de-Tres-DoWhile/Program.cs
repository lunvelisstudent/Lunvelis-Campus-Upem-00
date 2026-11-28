using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa el numero de lados: ");
        int lados = int.Parse(Console.ReadLine());

        if (lados > 0)
        {
            int contador = 1;

            do
            {
                Console.Write("3 ");
                if (contador % lados == 0) Console.WriteLine();
                contador++;
            }
            while (contador <= lados * lados);
        }
    }
}
