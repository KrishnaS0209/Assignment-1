using System;
class Reverse
{
    public static void RUN()
    {
        int[] searchHistory = { 101, 202, 303, 404, 505 };

        Console.WriteLine("Reversed search history:");
        for (int i = searchHistory.Length - 1; i >= 0; i--)
        {
            Console.Write(searchHistory[i] + " ");
        }
    }
}


