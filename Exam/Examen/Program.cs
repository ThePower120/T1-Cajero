using System;

public class Examen
{
    public static void Main(string[] args)
    {
Console.WriteLine("Ingrese el valor de la entrada");
int entrada = int.Parse(Console.ReadLine());
for(int i = entrada; i < 100; i++)
{
    bool numPrimo = true;
    if (i <= 1)
    {
        numPrimo = false;
    }
    else
    {
    for (int j = 2 ; j < i; j ++)
    {
        if(i % j == 0 )
        {
            numPrimo = false;
            break;
        }
    }
    }
    if (numPrimo == true)
    {
         Console.WriteLine("Su valor final de entrada es " + i);
         break;
    }
}
    }
}