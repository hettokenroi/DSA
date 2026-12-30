using Lab3;
using System;
using System.Collections;

namespace Lab3
{
    internal class Program
    {
        static void TestInterchangeSort()
        {
            IntArray objA = new IntArray(8);
            Console.WriteLine("1. Array before sorted");
            objA.Output();
            objA.InterchangeSort();
            Console.WriteLine("After sorted by INTERCHANGESORT");
            objA.Output();
        }
        static void TestBubbleSort()
        {
            IntArray objA = new IntArray(8);
            Console.WriteLine("2. Array before sorted");
            objA.Output();
            objA.BubbleSort();
            Console.WriteLine("After sorted by Bubblesort");
            objA.Output();
        }
        static void TestSelectionSort()
        {
            IntArray objA = new IntArray(8);
            Console.WriteLine("3. Array before sorted");
            objA.Output();
            objA.SelectionSort();
            Console.WriteLine("After sorted by Selectionsort");
            objA.Output();
        }
        static void TestInsertionSort()
        {
            IntArray objA = new IntArray(8);
            Console.WriteLine("4. Array before sorted");
            objA.Output();
            objA.InsertionSort();
            Console.WriteLine("After sorted by InsertionSort");
            objA.Output();
        }
        static void TestQuickSort()
        {
             
            IntArray objA = new IntArray(8);
            Console.WriteLine("Array before sorted");
            objA.Output();
            objA.QuickSort(0,7);
            Console.WriteLine("5. After sorted by QuickSort");
            objA.Output();
        }

        static void TestShellSort()
        {
            IntArray objA = new IntArray(8);
            Console.WriteLine("1. Array before sorted");
            objA.Output();
            objA.ShellSort();
            Console.WriteLine("After sorted by ShellSort");
            objA.Output();
        }
        static void TestShakerSort()
        {
            IntArray objA = new IntArray(8);
            Console.WriteLine("1. Array before sorted");
            objA.Output();
            objA.ShakerSort();
            Console.WriteLine("After sorted by Shaker");
            objA.Output();
        }
        static void TestMergeSort()
        {

            IntArray objA = new IntArray(8);
            Console.WriteLine("Array before sorted");
            objA.Output();
            objA.MergeSortArray(0, 7);
            Console.WriteLine("5. After sorted by MergeSort");
            objA.Output();
        }
        static void Main(string[] args)
        {
            //TestInterchangeSort();
            //Console.WriteLine();

            //TestBubbleSort();
            //Console.WriteLine();

            //TestSelectionSort();
            //Console.WriteLine();

            //TestInsertionSort();
            //Console.WriteLine();
            Console.WriteLine("--------------QuickSort--------------");
            TestQuickSort();
            Console.WriteLine();

            Console.WriteLine("--------------ShellSort--------------");
            TestShellSort();
            Console.WriteLine();

            Console.WriteLine("--------------ShakerSort--------------");
            TestShakerSort();
            Console.WriteLine();

            Console.WriteLine("--------------MergeSort--------------");
            TestMergeSort();
            Console.WriteLine( );
        }

    }
}
