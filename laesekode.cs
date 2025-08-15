using System;

public class ArrayEksempel
{
    public static void Main(string[] args)
    {
        int[] tal = { 1, 2, 3, 4, 5 };

        Console.WriteLine("Tal i array:");

        for (int i = 0; i < tal.Length; i++)
        {
            Console.WriteLine(tal[i]);
        }

        int sum = 0;
        foreach (int talVaerdi in tal)
        {
            sum += talVaerdi;
        }

        Console.WriteLine("Summen af tallene er: " + sum);
    }
}