using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prakt4._4
{
    public static class Array4
    {
        public static int[] Numbers = new int[] { 4, 5, 2, 3, 8, 7, 6, 1 };
        public static int Max;
        public static int Min;

        public static void FindMinMax()
        {
            Console.WriteLine($"Finds the maximum and minimum values using a linear method.");

            Min = Numbers[0];
            Max = Numbers[0];

            for (int i = 0; i < Numbers.Length; i++)
            {
                if (Max < Numbers[i])
                    Max = Numbers[i];
                if (Min > Numbers[i])
                    Min = Numbers[i];
            }
            Console.WriteLine($"Min value - {Min}, max value - {Max};");
        }

        public static int BinarySearch(int[] array, int target)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                int guess = array[mid];

                if (guess == target)
                {
                    return mid;
                }

                if (guess < target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return -1;
        }
    }
}



