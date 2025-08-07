using System;

class Sum
{
    public static void RUN()
    {
        int[] transactions = { 200, -150, 340, 500, -100 };
        int sum = 0;

        for (int i = 0; i < transactions.Length; i++)
        {
            sum += transactions[i];
        }

        Console.WriteLine("Total sum of transactions: " + sum);
    }
}
