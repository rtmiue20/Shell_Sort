using DSA_B2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_Shell_Sort
{
    internal class Sort
    {
        public static void ShellSort<T>(IList<T> list) where T : IComparable 
            // kiểu T phải hỗ trợ so sánh
        {
            // 2. Một chuỗi khoảng cách
            int n = list.Count; // số phần tử trong danh sách
            int h = 1; //gap = 1 : khoảng cách, giá trị ban đầu của chuỗi Knuth(3h+1) ( 1,4,13,40,...)
            while (h < n / 3) { h = 3 * h + 1; } // Tìm giá trị h lớn nhất phù hợp với danh sách
            // 3. Một vòng lặp ben ngoài để lặp qua các khoảng cách theo thứ tự giảm dần về 1 
            while (h >= 1)
            {
                // 4. Một vòng lặp Insert Sort bên trong
                for (int i = h; i < n; i++)
                {
                    T temp = list[i];
                    int j = i;
                    while (j >= h && list[j - h].CompareTo(temp) > 0)
                    {
                        list[j] = list[j - h];
                        j -= h;
                    }
                    list[j] = temp;
                }
                h = h / 3;
            }
        }

        public static void Main(string[] args)
        {
            // 1. Một mảng để sắp xếp
            int[] arr = new int[300];
            Random rand = new Random();
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rand.Next(0, 1000);
            }

            Console.WriteLine("Original array (sample):");
            Console.WriteLine(string.Join(" ", arr));
            Console.WriteLine();
            Timing t = new Timing();
            t.StartTime();

            for (int i = 0; i < 10000; i++)
            {
                int[] arrCopy = new int[arr.Length];
                Array.Copy(arr, arrCopy, arr.Length);
                ShellSort(arrCopy);
            }

            t.StopTime();
            Console.WriteLine($"Time taken for sorting 10000 times: {t.Result().TotalMilliseconds} ms (CPU Time)");

            Console.WriteLine("\nSorting original array for display...");
            ShellSort(arr);

            Console.WriteLine("Sorted array (sample):");
            Console.WriteLine(string.Join(" ", arr));
        }
    }
}
