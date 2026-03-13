using System;

class MergeArray
{
    static void Main()
    {
        int[] arr1 = { 1, 2, 3 };
        int[] arr2 = { 1, 2, 3 };

        int[] merge = new int[arr1.Length + arr2.Length];

        arr1.CopyTo(merge, 0);
        arr2.CopyTo(merge, arr1.Length);

        Array.Sort(merge);

        Console.WriteLine("Merged Array:");

        foreach (int num in merge)
        {
            Console.Write(num + " ");
        }
    }
}
