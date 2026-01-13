using System.Diagnostics;

public class Program
{
    public static void Main(string[] args)
    {
        var originalArray = new int[] { 5, 3, 8, 4, 2 };
        // BubbleSort(originalArray);
        QuickSort(originalArray, 0, originalArray.Length - 1);
        Console.WriteLine("Sorted array: " + string.Join(", ", originalArray));
    }

    public static void BubbleSort(int[] array)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        for (int i = 0; i< array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - i - 1; j++)
            {
                if (array[j] > array[j+1])
                {
                    (array[j], array[j+1]) = (array[j+1], array[j]);
                }
            }
        }
        stopwatch.Stop();
        Console.WriteLine($"BubbleSort took {stopwatch.ElapsedMilliseconds} ms");
    }

    public static void QuickSort(int[] array, int low, int high)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        if (low < high)
        {
            int pi = Partition(array, low, high);
            QuickSort(array, low, pi - 1);
            QuickSort(array, pi + 1, high);
        }
        stopwatch.Stop();
        Console.WriteLine($"QuickSort took {stopwatch.ElapsedMilliseconds} ms");
    }

    private static int Partition(int[] array, int low, int high)
    {
        int pivot = array[high];
        int i = (low - 1);
        for (int j = low; j < high; j++)
        {
            if (array[j] < pivot)
            {
                i++;
                (array[i], array[j]) = (array[j], array[i]);
            }
        }
        (array[i + 1], array[high]) = (array[high], array[i + 1]);
        return i + 1;
    }

    public static void MergeSort(int[] array, int left, int right)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        if (left < right)
        {
            int mid = (left + right) / 2;
            MergeSort(array, left, mid);
            MergeSort(array, mid + 1, right);
            Merge(array, left, mid, right);
        }
        stopwatch.Stop();
        Console.WriteLine($"MergeSort took {stopwatch.ElapsedMilliseconds} ms");
    }

    private static void Merge(int[] array, int left, int mid, int right)
    {
        int n1 = mid - left + 1;
        int n2 = right - mid;

        int[] L = new int[n1];
        int[] R = new int[n2];

        for (int i = 0; i < n1; i++)
            L[i] = array[left + i];
        for (int j = 0; j < n2; j++)
            R[j] = array[mid + 1 + j];

        int k = left;
        int ii = 0, jj = 0;
        while (ii < n1 && jj < n2)
        {
            if (L[ii] <= R[jj])
            {
                array[k] = L[ii];
                ii++;
            }
            else
            {
                array[k] = R[jj];
                jj++;
            }
            k++;
        }

        while (ii < n1)
        {
            array[k] = L[ii];
            ii++;
            k++;
        }

        while (jj < n2)
        {
            array[k] = R[jj];
            jj++;
            k++;
        }
    }
}