namespace ConsoleApp32
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 5, 2, 8, 1, 4 };

            ArrayHelper.Sort(numbers, new IntComparer());

            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }

    interface IComparer<T>
    {
        int Compare(T x, T y);
    }

    class IntComparer : IComparer<int>
    {
        public int Compare(int x, int y)
        {
            if (x > y)
                return 1;
            if (x < y)
                return -1;

            return 0;
        }
    }

    static class ArrayHelper
    {
        public static void Sort<T>(T[] array, IComparer<T> comparer)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (comparer.Compare(array[i], array[j]) > 0)
                    {
                        T temp = array[i];
                        array[i] = array[j];
                        array[j] = temp;
                    }
                }
            }
        }
    }
}