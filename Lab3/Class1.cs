using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class IntArray
    {
        public static int Maxsize = 1000000;

        public int[] arr;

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
        public IntArray(IntArray obj)
        {
            int N = obj.arr.Length;
            this.arr = new int[N];
            for (int i = 0; i < N; i++)
            {
                this.arr[i] = obj.arr[i];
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
        /*--------------- InterchangeSort --------------*/
        public void InterchangeSort()
        {
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[i])
                    {
                        HoanVi(ref arr[i], ref arr[j]);
                    }
                }
            }
        }
        /*--------------- BubbleSort --------------*/
        public void BubbleSort()
        {
            for (int i = 0; i < arr.Length-1; i++)
            {
                for (int j = 0; j < arr.Length-1-i; j++)
                {
                    if (arr[j] > arr[j+1])
                    {
                        HoanVi(ref arr[j], ref arr[j+1]);
                    }
                }
            }
        }
        /*---------------SelectionSort--------------*/
        public void SelectionSort()
        {
            int n = arr.Length;
            for (int i = 0; i < n; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    //Tìm min [i,n]
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                if (minIndex != i)
                {                  
                    HoanVi(ref arr[i], ref arr[minIndex]);
                }
            }
        }


        /*---------------InsertionSort--------------*/
        public void InsertionSort()
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                //Chen a[i] vao day 0-> i-1
                int arri = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > arri)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = arri;
            }
        }

       /*--------------- QUICK SORT--------------*/
        
        public void QuickSort(int l, int r)
        {
            if (l < r)
            {
                int pivot = Partition(l, r);
                QuickSort(l, pivot - 1);
                QuickSort(pivot + 1, r);
            }
        }
        public int Partition(int l, int r)
        {
            int a = arr[r];
            int i = l - 1;
            for (int j = l; j < r; j++)
            {
                if (arr[j] < a)
                {
                    i++;
                    HoanVi(ref arr[i], ref arr[j]);
                }
            }
            HoanVi(ref arr[i + 1], ref arr[r]);
            return i + 1;
        }
        /*--------------- SHELLSORT --------------*/
        public void ShellSort()
        {
            int n = arr.Length;
            int i, j, pos, temp;
            pos = 3;
            while (pos > 0)
            {
                for (i = 0; i < n; i++)
                {
                    j = i;
                    temp = arr[i];
                    while ((j >= pos) && (arr[j - pos] > temp))
                    {
                        arr[j] = arr[j - pos];
                        j = j - pos;
                    }
                    arr[j] = temp;
                }
                if (pos / 2 != 0)
                    pos = pos / 2;
                else if (pos == 1)
                    pos = 0;
                else
                    pos = 1;
            }
        }
        /*--------------- SHAKERSORT --------------*/
        public void ShakerSort()
        {
            int n = arr.Length;
            bool isSwapped = true;
            int start = 0;
            int end = arr.Length;

            while (isSwapped == true)
            {
                isSwapped = false;

                for (int i = start; i < end - 1; ++i)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        int temp = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = temp;
                        isSwapped = true;
                    }
                }

                if (isSwapped == false)
                    break;

                isSwapped = false;

                end = end - 1;

                for (int i = end - 1; i >= start; i--)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        int temp = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = temp;
                        isSwapped = true;
                    }
                }
                start = start + 1;
            }
        }
        /*--------------- MERGESORT --------------*/
        public void MergeArray( int left, int middle, int right)
        {
            int n = arr.Length;
            var leftArrayLength = middle - left + 1;
            var rightArrayLength = right - middle;
            var leftTempArray = new int[leftArrayLength];
            var rightTempArray = new int[rightArrayLength];
            int i, j;

            for (i = 0; i < leftArrayLength; ++i)
                leftTempArray[i] = arr[left + i];
            for (j = 0; j < rightArrayLength; ++j)
                rightTempArray[j] = arr[middle + 1 + j];

            i = 0;
            j = 0;
            int k = left;

            while (i < leftArrayLength && j < rightArrayLength)
            {
                if (leftTempArray[i] <= rightTempArray[j])
                {
                    arr[k++] = leftTempArray[i++];
                }
                else
                {
                    arr[k++] = rightTempArray[j++];
                }
            }

            while (i < leftArrayLength)
            {
                arr[k++] = leftTempArray[i++];
            }

            while (j < rightArrayLength)
            {
                arr[k++] = rightTempArray[j++];
            }
        }
        public int[] MergeSortArray( int left, int right)
        {
            if (left < right)
            {
                int middle = left + (right - left) / 2;
                MergeSortArray(left, middle);
                MergeSortArray( middle + 1, right);
                MergeArray(left, middle, right);
            }
            return arr;
        }

        /*-----------Hoan Vi------------*/
        static void HoanVi(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }
    }
}
