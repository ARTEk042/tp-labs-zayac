
using System;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    const int SIZE = 10_000_000;

    static async Task Main()
    {
                Console.WriteLine();

        Console.Write("Введите количество потоков (1-64): ");

        if (!int.TryParse(Console.ReadLine(), out int threads) ||
            threads < 1 || threads > 64)
        {
            Console.WriteLine("Некорректное количество потоков.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Создание массива...");

        Random random = new Random(42);
        int[] original = new int[SIZE];

        for (int i = 0; i < SIZE; i++)
            original[i] = random.Next(0, 1000000);

        Console.WriteLine($"Размер массива: {SIZE:N0}");
        Console.WriteLine();

        int[] array1 = (int[])original.Clone();

        Stopwatch sw = Stopwatch.StartNew();

        Array.Sort(array1);

        sw.Stop();
        long arraySortTime = sw.ElapsedMilliseconds;

        int[] array2 = (int[])original.Clone();
        int[] temp2 = new int[SIZE];

        sw.Restart();

        MergeSort(array2, temp2, 0, SIZE - 1);

        sw.Stop();
        long sequentialTime = sw.ElapsedMilliseconds;

        int[] array3 = (int[])original.Clone();
        int[] temp3 = new int[SIZE];

        sw.Restart();

        await ParallelMergeSort(
            array3, temp3, 0, SIZE - 1, threads);

        sw.Stop();
        long parallelTime = sw.ElapsedMilliseconds;

        bool correct1 = IsSorted(array1);
        bool correct2 = IsSorted(array2);
        bool correct3 = IsSorted(array3);

        Console.WriteLine("РЕЗУЛЬТАТЫ СОРТИРОВКИ");
        Console.WriteLine("| Алгоритм             | Время (мс) | Ускорение |");

        Console.WriteLine(
            $"| Array.Sort           | {arraySortTime,10} |     -     |");

        Console.WriteLine(
            $"| Merge Sort           | {sequentialTime,10} |     1     |");

        double speedup = parallelTime == 0
            ? 0
            : (double)sequentialTime / parallelTime;

        Console.WriteLine(
            $"| Parallel Merge Sort  | {parallelTime,10} | {speedup,8:F2}x |");

        Console.WriteLine("-----------------------------------------------");

        Console.WriteLine();
        Console.WriteLine($"Количество потоков: {threads}");
        Console.WriteLine($"Array.Sort: {(correct1 ? "OK" : "ОШИБКА")}");
        Console.WriteLine($"Merge Sort: {(correct2 ? "OK" : "ОШИБКА")}");
        Console.WriteLine($"Parallel Merge Sort: {(correct3 ? "OK" : "ОШИБКА")}");

        Console.WriteLine();
        Console.WriteLine("Работа программы завершена.");
    }

    static void MergeSort(int[] array, int[] temp, int left, int right)
    {
        if (left >= right)
            return;

        int middle = left + (right - left) / 2;

        MergeSort(array, temp, left, middle);
        MergeSort(array, temp, middle + 1, right);

        Merge(array, temp, left, middle, right);
    }

    static async Task ParallelMergeSort(
        int[] array, int[] temp,
        int left, int right, int workers)
    {
        if (left >= right)
            return;

        if (workers <= 1)
        {
            MergeSort(array, temp, left, right);
            return;
        }

        int middle = left + (right - left) / 2;

        int leftWorkers = workers / 2;
        int rightWorkers = workers - leftWorkers;

        Task leftTask = Task.Run(() =>
            ParallelMergeSort(
                array, temp, left, middle, leftWorkers));

        Task rightTask = Task.Run(() =>
            ParallelMergeSort(
                array, temp, middle + 1, right, rightWorkers));

        await Task.WhenAll(leftTask, rightTask);

        Merge(array, temp, left, middle, right);
    }

    static void Merge(
        int[] array, int[] temp,
        int left, int middle, int right)
    {
        int i = left;
        int j = middle + 1;
        int k = left;

        while (i <= middle && j <= right)
        {
            if (array[i] <= array[j])
                temp[k++] = array[i++];
            else
                temp[k++] = array[j++];
        }

        while (i <= middle)
            temp[k++] = array[i++];

        while (j <= right)
            temp[k++] = array[j++];

        for (int p = left; p <= right; p++)
            array[p] = temp[p];
    }

    static bool IsSorted(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i - 1] > array[i])
                return false;
        }

        return true;
    }
}
