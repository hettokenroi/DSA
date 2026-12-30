using Lab6;
using System;
using System.Collections.Generic;

namespace lab6 
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayStack s = new ArrayStack(100);
            ListStack c = new ListStack();
            int choice;
            bool init = false;
            int x;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Khoi tao stack");
                Console.WriteLine("2. Them vao stack");
                Console.WriteLine("3. Lay ra tu stack");
                Console.WriteLine("4. Xem tren dinh stack");
                Console.WriteLine("5. Them vao ListStack");
                Console.WriteLine("6. Lay ra tu ListStack");
                Console.WriteLine("7. Xem tren dinh ListStack");
                Console.WriteLine("8. QuickSort mang dung StackDoan");
                Console.WriteLine("9. Thoat");
                Console.WriteLine("------------------------------------");
                Console.WriteLine("Ban chon: ");
                choice = NhapLieu.NhapSo();
                switch(choice)
                {
                    case 1:
                        init = true;
                        Console.WriteLine("Stack da khoi tao");
                        break;
                    case 2:
                        if (init)
                        {
                            Console.WriteLine("Nhap gia tri can them vao stack: ");
                            x = NhapLieu.NhapSo();
                            if (s.push(x))
                            {
                                Console.WriteLine("Da them vao stack thanh cong.");
                            }
                            else
                            {
                                Console.WriteLine("Stack da day, khong the them.");
                            }
                        }
                        else
                            Console.WriteLine("stack chua duoc khoi tao, vui long khoi tao stack.");
                        break;
                    case 3:
                        if (init)
                        {
                            if (s.pop(out x))
                                Console.WriteLine($"Gia tri lay ra duoc tu stack la: {x}");
                            else
                                Console.WriteLine("Khong the lay ra duoc tu stack.");
                        }
                        else                      
                            Console.WriteLine("stack chua duoc khoi tao, vui long khoi tao stack.");                       
                        break;
                    case 4:
                        if (init)
                        {
                            if (s.top(out x))
                                Console.WriteLine($"Gia tri tren dinh stack la: {x}");
                            else
                                Console.WriteLine("Khong the xem duoc gia tri tren dinh stack.");
                        }
                        else
                            Console.WriteLine("stack chua duoc khoi tao, vui long khoi tao stack.");
                        break;
                    case 5:
                        if (init)
                        {
                            Console.WriteLine("Nhap gia tri can them vao ListStack: ");
                            x = NhapLieu.NhapSo();
                            c.Push(x);
                            Console.WriteLine("Da them vao ListStack thanh cong.");
                        }
                        else
                            Console.WriteLine("stack chua duoc khoi tao, vui long khoi tao stack.");
                        break;
                    case 6:
                        if (init)
                        {
                            if (c.Pop(out x))
                                Console.WriteLine($"Gia tri lay ra duoc tu ListStack la: {x}");
                            else
                                Console.WriteLine("Khong the lay ra duoc tu ListStack.");
                        }
                        else
                            Console.WriteLine("stack chua duoc khoi tao, vui long khoi tao stack.");
                        break;
                    case 7:
                        if (init)
                        {
                            if (c.Peek(out x))
                                Console.WriteLine($"Gia tri tren dinh ListStack la: {x}");
                            else
                                Console.WriteLine("Khong the xem duoc gia tri tren dinh ListStack.");
                        }
                        else
                            Console.WriteLine("stack chua duoc khoi tao, vui long khoi tao stack.");
                        break;
                    case 8:
                        {
                            Console.Write("Nhap so luong phan tu cua mang (1 - 100): ");
                            int n = NhapLieu.NhapSo();
                            while (n < 1 || n > 100)
                            {
                                Console.Write("So luong phai tu 1 den 100, nhap lai: ");
                                n = NhapLieu.NhapSo();
                            }
                            int[] a = new int[n];
                            for (int i = 0; i < n; i++)
                            {
                                Console.Write($"Phan tu thu {i + 1}: ");
                                a[i] = NhapLieu.NhapSo();
                            }
                            IntArray arr = new IntArray(a);
                            arr.QuickSort();
                            arr.PrintSortedArray();
                            break;
                        }
                    default:
                        Console.WriteLine("Ket thuc chuong trinh");
                        return;
                }
                Console.ReadLine();
            } while (true);
        }
    }
}