using System.Collections;

namespace Prakt4._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Array4.FindMinMax();

            int[] bigArray = new int[100];
            for (int i = 0; i < bigArray.Length; i++)
            {
                bigArray[i] = i * 3;
            }

            int numberToFind = 9;
            Console.WriteLine($"Searching for {numberToFind} in sorted array.");

            int foundIndex = Array4.BinarySearch(bigArray, numberToFind);

            if (foundIndex != -1)
            {
                Console.WriteLine($"SUCCESS: Element {numberToFind} found at index {foundIndex}.");
            }
            else
            {
                Console.WriteLine($"FAILURE: Element {numberToFind} was NOT found.");
            }
        }
    }
}
