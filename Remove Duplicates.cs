using System;
class RemoveDuplicates
{
    public static void RUN()
    {
        int[] ids = { 102, 215, 102, 324, 215 };
        List<int> unique = new List<int>();

        for (int i = 0; i < ids.Length; i++)
        {
            bool found = false;
            for (int j = 0; j < unique.Count; j++)
            {
                if (ids[i] == unique[j])
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                unique.Add(ids[i]);
            }
        }

        Console.WriteLine("Unique IDs:");
        for (int i = 0; i < unique.Count; i++)
        {
            Console.Write(unique[i] + " ");
        }
    }
}





