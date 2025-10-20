using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        int[] arr = { 34, 7, 23, 32, 5, 62 };

        TestQuickSort(arr);
    }
}

static void TestQuickSort(int[] arr)
{
    Console.WriteLine("\n--- Quick Sort ---");
    Measure("Quick Sort", () =>
    {
        QuickSort(arr, 0, arr.Length - 1);
    });

    Console.WriteLine("Výsledek:");
    PrintArray(arr);
}

static void QuickSort(int[] arr, int left, int right)
{
    if (left >= right) return;
    int pivot = arr[(left + right) / 2];
    int index = Partition(arr, left, right, pivot);
    QuickSort(arr, left, index - 1);
    QuickSort(arr, index, right);
}
static int Partition(int[] arr, int left, int right, int pivot)
{
    while (left <= right)
    {
        while (arr[left] < pivot) left++;
        while (arr[right] > pivot) right--;
        if (left <= right)
        {
            int temp = arr[left];
            arr[left] = arr[right];
            arr[right] = temp;
            left++;
            right--;
        }
    }
    return left;
}

static void Measure(string label, Action action)
{
    var stopwatch = Stopwatch.StartNew();
    action();
    stopwatch.Stop();
    Console.WriteLine($"{label} trvalo: {stopwatch.ElapsedMilliseconds} ms");
}

static void PrintArray(int[] arr)
{
    Console.WriteLine(string.Join(", ", arr));
}
