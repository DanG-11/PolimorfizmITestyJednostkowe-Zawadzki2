internal class Program
{
    class InsertSortKlasa
    {
        public int[] InsertSortZadanie(int[] TablicaDoPosortowania)
        {
            int[] TablicaPosortowana = new int[TablicaDoPosortowania.Length];
            for (int i = 0; i < TablicaDoPosortowania.Length; i++)
            {
                TablicaPosortowana[i] = TablicaDoPosortowania[i];

                for (int j = i; j > 0; j--)
                {
                    if (TablicaPosortowana[j] < TablicaPosortowana[j - 1])
                    {
                        int temp = TablicaPosortowana[j - 1];
                        TablicaPosortowana[j - 1] = TablicaPosortowana[j];
                        TablicaPosortowana[j] = temp;
                    }
                }
            }
            return TablicaPosortowana;
        }
    }

    public class BubbleSorter
    {
        public int[] Sort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
            return array;
        }
    }
    public class Aplikacja
    {
        private static void Main()
        {
            BubbleSorter bubbleSorter = new BubbleSorter();
            int[] array = { 64, 34, 25, 12, 22, 11, 90 };
            int[] sortedArray = bubbleSorter.Sort(array);
            Console.WriteLine("Sorted array: " + string.Join(", ", sortedArray));

            InsertSortKlasa insertSortKlasa = new InsertSortKlasa();
            int[] TablicaDoPosortowania = { 1, 4, 0, 5, 3 };
            int[] sortowanie = insertSortKlasa.InsertSortZadanie(TablicaDoPosortowania);
            foreach (int x in sortowanie)
            {
                Console.WriteLine(x);
            }
        }
    }
}