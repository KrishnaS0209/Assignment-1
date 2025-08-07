using System;
class SecondSmallest
{
    public static void RUN()
    {
        int[] grades = { 56, 78, 89, 45, 67 };

        for (int i = 0; i < grades.Length - 1; i++)
        {
            for (int j = i + 1; j < grades.Length; j++)
            {
                if (grades[i] > grades[j])
                {
                    int temp = grades[i];
                    grades[i] = grades[j];
                    grades[j] = temp;
                }
            }
        }

        Console.WriteLine("Second smallest grade: " + grades[1]);
    }
}




