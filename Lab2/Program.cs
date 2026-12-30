using System;

namespace Lab2
{
    internal class Program
    {
        static void XuatKetQua(int x, int vt)
        {
            if (vt == -1)
                Console.WriteLine($"Khong tim thay {x} trong mang");
            else
                Console.WriteLine($"Tim thay {x} tai vi tri {vt}");
        }
        static void TestLinearSearch()
        {
            IntArray objA = new IntArray(8);
            Console.WriteLine("1. Mang ngau nhien:");
            objA.Output();
            Console.Write("Nhap gia tri can tim: ");
            int x = NhapLieu.NhapSo();
            XuatKetQua(x, objA.LinearSearch(x));
        }
        static void TestSentinelSearch()
        {
            IntArray objA = new IntArray(8);
            Console.WriteLine("2. Mang ngau nhien:");
            objA.Output();
            Console.Write("Nhap gia tri can tim: ");
            int x = NhapLieu.NhapSo();
            XuatKetQua(x, objA.SentinelSearch(x));
        }
        static void TestBinarySearch()
        {
            IntArray objA = new IntArray();
            objA.TaoMangTang(8);
            Console.WriteLine("3. Mang tang dan:");
            objA.Output();
            Console.Write("Nhap gia tri can tim: ");
            int x = NhapLieu.NhapSo();
            XuatKetQua(x, objA.BinarySearch(x));
        }
        static void Main(string[] args)
        {
            Console.WriteLine("--------------LinearSearch--------------");
            TestLinearSearch();
            Console.WriteLine();

            Console.WriteLine("--------------SentinelSearch--------------");
            TestSentinelSearch();
            Console.WriteLine();

            Console.WriteLine("--------------BinarySearch--------------");
            TestBinarySearch();
            Console.WriteLine();
        }
    }
}
