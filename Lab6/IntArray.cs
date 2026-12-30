using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    internal class IntArray
    {
        private int[] arr;

        public IntArray(int[] a)
        {
            arr = new int[a.Length];
            for (int i = 0; i < a.Length; i++)
                arr[i] = a[i];
        }

        public void QuickSort()
        {
            StackDoan stack = new StackDoan();
            stack.Push(0, arr.Length - 1);

            while (!stack.IsEmpty())
            {
                stack.Pop(out int left, out int right);

                if (left < right)
                {
                    int p = Partition(left, right);
                    stack.Push(left, p - 1);
                    stack.Push(p + 1, right);
                }
            }
        }

        private int Partition(int left, int right)
        {
            int pivot = arr[right];
            int i = left - 1;
            for (int j = left; j < right; j++)
            {
                if (arr[j] < pivot)
                {
                    i++;
                    HoanVi(ref arr[i], ref arr[j]);
                }
            }
            HoanVi(ref arr[i + 1], ref arr[right]);
            return i + 1;
        }

        public void HoanVi(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        public void PrintSortedArray()
        {
            Console.WriteLine("Sorted Array:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }
    }
}
