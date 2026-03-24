using System;

class Program
{
    static void Main()
    {
        int ile = int.Parse(Console.ReadLine());
        double suma = 0;

        for (int i = 0; i < ile; i++)
        {
            suma += double.Parse(Console.ReadLine());
        }

        double srednia = suma / ile;
        Console.WriteLine(srednia);

        if (srednia >= 3.0) Console.WriteLine("Zdał");
        else Console.WriteLine("Nie zdał");
    }
}
