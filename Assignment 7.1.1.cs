/* Assignment 7.1.1
1. You are a student who has recently taken an exam with your classmates. However, the professor has not yet provided the students with a sorted list of exam scores. To make things easier, you write a program to sort exam scores in ascending order using the selection sort algorithm. This way, you can obtain the sorted list of scores and see how you performed compared to your classmates. Also, you choose selection sort since that is an easy way of implementation.
*/
namespace Assignment_7._1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { 85, 42, 96, 73, 58, 91, 67, 88, 79, 100 };

            Console.WriteLine("Original Scores:");
            PrintArray(scores);

            SelectionSort(scores);

            Console.WriteLine("\nSorted Scores:");
            PrintArray(scores);
            
            /* Output:
            Original Scores:
            85 42 96 73 58 91 67 88 79 100
            Sorted Scores:
            42 58 67 73 79 85 88 91 96 100
            */
        }

        static void SelectionSort(int[] array)
        {
            int n = array.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < n; j++)
                {
                    if (array[j] < array[minIndex])
                    {
                        minIndex = j;
                    }
                }

                // Swap the found minimum element with the first element
                int temp = array[minIndex];
                array[minIndex] = array[i];
                array[i] = temp;
            }
        }

        static void PrintArray(int[] array)
        {
            foreach (int score in array)
            {
                Console.Write(score + " ");
            }
            Console.WriteLine();
        }
    }
}

