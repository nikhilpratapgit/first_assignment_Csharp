// See https://aka.ms/new-console-template for more information

using System;
using System.Collections;
using System.Numerics;

public class First
{
    public static void Main()
    {
        int[] dataset1 = { 1, 2, 3, 4, 5 };
        int[] dataset2 = { 3, 4, 5, 6, 7 };

        int[] ans = new int[3];

        for (int i = 0; i < dataset1.Length; i++)
        {
            for (int j = 0; j < dataset2.Length; j++)
            {
                if (dataset1[i] == dataset2[j])
                {
                    ans[j] = dataset2[j];
                    break;
                }
            }
        }

        for (int i = 0; i < ans.Length; i++)
        {
            Console.WriteLine(ans[i]);
        }
        //Console.WriteLine("Hello, World!");
        //1 - Sum of array elements
        //int[] arr = { 200, 54, 36, 67 };
        //int sum = 0;
        //for(int i = 0; i < arr.Length; i++)
        //{
        //    sum += arr[i];
        //}
        //Console.WriteLine(sum);

        //2 - Calculate Average
        //float[] scores = { 85.5f, 90.3f, 78.4f, 88.9f, 92.1f };
        //float sum = 0;
        //for(int i=0; i<scores.Length; i++)
        //{
        //    sum += scores[i];
        //}
        //float result =  sum / scores.Length;
        //Console.WriteLine(result);

        //3 - Find largest Element
        //int[] prices = { 1500, 2300, 999, 3200, 1750 };

        //int max = 0;
        //for(int i=0; i<prices.Length; i++)
        //{
        //    if (prices[i] > max)
        //    {
        //        max = prices[i];
        //    }
        //}
        //Console.WriteLine(max);

        //4 - Count Male and Female
        // int[] participantCodes = { 102, 215, 324, 453, 536 };

        //int male = 0;
        //int female  = 0;

        //for(int i=0; i<participantCodes.Length; i++)
        //{
        //    if(participantCodes[i] % 2 == 0)
        //    {
        //        male++;f
        //    }
        //    else
        //    {
        //        female++;
        //    }
        //}
        //Console.WriteLine(male + " " + female);

        //5 - Reverse an array
        //int[] searchHistory = { 101, 202, 303, 404, 505 };

        //int s = 0;
        //int e  = searchHistory.Length - 1;

        //while(s < e)
        //{
        //    int temp = searchHistory[s];
        //    searchHistory[s] = searchHistory[e];
        //    searchHistory[e] = temp;
        //    s++;
        //    e--;
        //}

        //for(int i=0; i<searchHistory.Length; i++)
        //{
        //    Console.Write(searchHistory[i] + "  ");
        //}

        //6 - Multiply by factor 
        //int[] measurements = { 2, 4, 6, 8 }; 
        //int factor = 3;

        //for(int i=0; i<measurements.Length; i++)
        //{
        //    measurements[i] *= factor;
        //}

        //for(int i=0; i<measurements.Length; i++)
        //{
        //    Console.WriteLine(measurements[i]);
        //}

        //7 - Search an Element
        //int[] bookCodes = { 101, 203, 304, 405, 506 };
        //int searchCode = 304;

        //for(int i=0; i<bookCodes.Length; i++)
        //{
        //    if(bookCodes[i] == searchCode)
        //    {
        //        searchCode = i;
        //    }
        //}
        //Console.WriteLine(searchCode);

        //8 - Find Second largest element in an array
        //int[] grades = { 56, 78, 89, 45, 67 };
        //int first = 0;
        //int second = 0;

        //for(int i=0; i<grades.Length; i++)
        //{
        //    if(grades[i] > first)
        //    {
        //        first = grades[i];
        //    }
        //}
        //for(int j=0; j<grades.Length; j++)
        //{
        //    if(grades[j] > second && grades[j] < first)
        //    {
        //        second = grades[j];
        //    }
        //}

        //Console.WriteLine(first);
        //Console.WriteLine(second);

        //9 - Remove all duplicates
        //int[] ids = { 102, 215, 102, 324, 215 };
        //int xor = 0;

        //for(int i=0; i<ids.Length; i++)
        //{
        //    xor = xor ^ ids[i];
        //}
        //Console.WriteLine(xor);
    }
}


