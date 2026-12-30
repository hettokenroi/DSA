using System;
using System.Collections.Generic;

namespace Lab8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BST tree = new BST();
            int x, choice;
            bool init = false;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Khoi tao cay");
                Console.WriteLine("2. Them lien tuc vao cay");
                Console.WriteLine("3. Them 1 gia tri vao cay");
                Console.WriteLine("4. Xuat ket qua tren cay (NLR)");
                Console.WriteLine("5. Xuat ket qua tren cay (LNR)");
                Console.WriteLine("6. Xuat ket qua tren cay (LRN)");
                Console.WriteLine("7. dem so node la co trong cay");
                Console.WriteLine();
                Console.WriteLine("8. Tim va tra ve node co gia tri X co trong cay");
                Console.WriteLine("9. Tim va tra ve node co gia tri be nhat co trong cay");
                Console.WriteLine("10. Tim va tra ve node co gia tri lon nhat co trong cay");
                Console.WriteLine("11. xoa gia tri X co trong cay");
                Console.WriteLine("12. Xuat cay theo tung muc (level)");
                Console.WriteLine("13. dem so node co trong cay");
                Console.WriteLine("14. Thoat");
                choice = NhapLieu.NhapSo();
                switch (choice)
                {
                    case 1:
                        init = true;
                        Console.WriteLine("Khoi tao cay thanh cong");
                        break;
                    case 2:
                        if (init)
                        {
                            tree.Input();
                        }
                        else
                            Console.WriteLine("Vui long khoi tao cay");
                        break;
                    case 3:
                        if (init)
                        {
                            Console.WriteLine("Nhap gia tri can them vao cay BST:");
                            x = NhapLieu.NhapSo();
                            if (tree.Insert(x))
                            {
                                Console.WriteLine($"Them {x} vao cay BST thanh cong");
                            }
                            else
                            {
                                Console.WriteLine($"Them {x} vao cay BST khong thanh cong");
                            }
                        }
                        else
                            Console.WriteLine("Vui long khoi tao cay");
                        break;
                    case 4:
                        if (init)
                        {
                            Console.WriteLine("Duyet cay theo thu tu truoc");
                            tree.processNLR();
                        }
                        else
                        {
                            Console.WriteLine("vui long khoi tao cay");
                        }
                        break;
                    case 5:
                        if (init)
                        {
                            Console.WriteLine("Duyet cay theo thu tu giua");
                            tree.processLNR();
                        }
                        else
                        {
                            Console.WriteLine("vui long khoi tao cay");
                        }
                        break;
                    case 6:
                        if (init)
                        {
                            Console.WriteLine("Duyet cay theo thu tu sau");
                            tree.processLRN();
                        }
                        else
                        {
                            Console.WriteLine("vui long khoi tao cay");
                        }
                        break;
                    case 7:
                        if (init)
                        {
                            Console.WriteLine($"Cay co {tree.CountLeaf()} node la");
                        }
                        else
                        {
                            Console.WriteLine("vui long khoi tao cay");
                        }
                        break;
                    case 8:
                        if (init)
                        {
                            Console.WriteLine("Nhap gia tri X can tim: ");
                            x = NhapLieu.NhapSo();
                            if (tree.FindX(x) != null )
                            {
                                Console.WriteLine($"Tim thay {x} trong cay");
                            }
                            else
                            {
                                Console.WriteLine($"Khong tim thay {x} trong cay");
                            }
                        }
                        else
                        {
                            Console.WriteLine("vui long khoi tao cay");
                        }
                        break;

                    case 9:
                        if (init)
                        {
                            IntTNode min = tree.FindMin();
                            if (min != null)
                                Console.WriteLine($"Gia tri nho nhat trong cay la: {min.data}");
                            else
                                Console.WriteLine("Cay rong");
                        }
                        else
                        {
                            Console.WriteLine("vui long khoi tao cay");
                        }
                        break;
                    case 10:
                        if (init)
                        {
                            IntTNode max = tree.FindMax();
                            if (max != null)
                                Console.WriteLine($"Gia tri lon nhat trong cay la: {max.data}");
                            else
                                Console.WriteLine("Cay rong");
                        }
                        else
                        {
                            Console.WriteLine("vui long khoi tao cay");
                        }
                        break;
                    case 11:
                        if (init)
                        {
                            Console.WriteLine($"Nhap gia tri X can xoa trong cay:");
                            x = NhapLieu.NhapSo();
                            if (tree.Remove(x))
                            {
                                Console.WriteLine($"Da xoa {x} khoi cay");
                                tree.processNLR();
                            }
                            else
                                Console.WriteLine($"Khong tim thay {x} trong cay");
                        }
                        else
                        {
                            Console.WriteLine("vui long khoi tao cay");
                        }
                        break;
                    case 12:
                        if (init)
                        {
                            Console.WriteLine("Xuat cay theo tung muc");
                            tree.ListByLevel();
                        }
                        else
                        {
                            Console.WriteLine("vui long khoi tao cay");
                        }
                        break;
                    case 13:
                        if (init)
                        {
                            Console.WriteLine($"Cay co {tree.Count} node");
                        }
                        else
                        {
                            Console.WriteLine("vui long khoi tao cay");
                        }
                        break;
                    default:
                        Console.WriteLine("Ket thuc chuong trinh");
                        return;

                }
                Console.ReadLine();
            } while (true);
        }
    }
}