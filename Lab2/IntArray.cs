using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class IntArray
    {
        public static int Maxsize = 1000000;

        private int[] arr;

        public int[] Arr
        {
            get { return arr; }
            set { arr = value; }
        }

        public IntArray()
        {
            arr = new int[0];
        }

        public IntArray(int k)
        {
            if (k >= 1 && k <= Maxsize)
            {
                arr = new int[k];
                Random rnd = new Random();
                for (int i = 0; i < k; i++)
                {
                    arr[i] = rnd.Next(201);
                }
            }
            else
                arr = new int[0];
        }
        public IntArray(int[] a)
        {
            int N = a.Length;
            arr = new int[N];
            for (int i = 0; i < N; i++)
            {
                arr[i] = a[i];
            }
        }

        public void TaoMangTang(int k)
        {
            if (k < 1 || k > Maxsize)
                return;
            arr = new int[k];
            Random rnd = new Random();
            arr[0] = rnd.Next(10);
            for (int i = 1; i < k; i++)
            {
                arr[i] = arr[i - 1] + rnd.Next(1, 10);
            }
        }

        public void Output()
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }

        /*--------------- LinearSearch --------------*/
        public int LinearSearch(int x)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x)
                    return i;
            }
            return -1;
        }

        /*--------------- SentinelSearch --------------*/
        public int SentinelSearch(int x)
        {
            int n = arr.Length;
            int[] b = new int[n + 1];
            for (int i = 0; i < n; i++)
            {
                b[i] = arr[i];
            }
            b[n] = x;
            int j = 0;
            while (b[j] != x)
            {
                j++;
            }
            if (j == n)
                return -1;
            return j;
        }

        /*--------------- BinarySearch --------------*/
        public int BinarySearch(int x)
        {
            int left = 0;
            int right = arr.Length - 1;
            while (left <= right)
            {
                int middle = left + (right - left) / 2;
                if (arr[middle] == x)
                    return middle;
                if (arr[middle] < x)
                    left = middle + 1;
                else
                    right = middle - 1;
            }
            return -1;
        }
    }
}
