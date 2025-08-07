using System;
class COUNT
{
	public static void RUN()
	{
        int[] participantCodes = { 102, 215, 324, 453, 536 };
        int maleCount = 0, femaleCount = 0;

        for (int i = 0; i<participantCodes.Length; i++) {
            if (participantCodes[i] % 2 == 0)
                maleCount++;
            else
                femaleCount++;
        }

    Console.WriteLine("Males: " + maleCount);
    Console.WriteLine("Females: " + femaleCount);
	}
}

