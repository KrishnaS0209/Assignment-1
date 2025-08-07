using System;
class MAX
{
	public static void RUN()
	{
		int[] prices = { 123, 234, 456, 567, 678, 789 };
		int max = prices[0];
		for (int i =0; i<prices.Length; i++)
		{
			if (prices[i] > max)
			{
				max = prices[i];
			}
		}
		Console.WriteLine("The maximum price is: " + max);
	}
}


