using Lab5;
using System;
using System.Security.Cryptography;

namespace lab5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyList list = new MyList();
            int choice;
            bool input = false;
            int x;

            do
            {
                Console.Clear();
                Console.WriteLine("---------------------------------------");
                Console.WriteLine("| 1. Khoi tao danh sach               |");
                Console.WriteLine("| 2. Hien thi danh sach               |");
                Console.WriteLine("| 3. Them vao dau DSLK                |");
                Console.WriteLine("| 4. Them vao cuoi DSLK               |");
                Console.WriteLine("| 5. So luong phan tu trong DSLK      |");
                Console.WriteLine("| 6. Nhap phan tu can tim trong DSLK  |");
                Console.WriteLine("| 7. Tim phan tu lon nhat trong DSLK  |");
                Console.WriteLine("| 8. Tim phan tu nho nhat trong DSLK  |");
                Console.WriteLine("| 9. Ds so chan trong DSLK            |");
                Console.WriteLine("| 10. Ds so le trong DSLK             |");
                Console.WriteLine("| 11. Xoa phan tu co gia tri x        |");
                Console.WriteLine("| 12. Chen x sau phan tu y            |");
                Console.WriteLine("| 13. Chen x truoc phan tu y          |");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine(" n. Thoat \nBan chon:");

                int.TryParse(Console.ReadLine(), out choice);
                switch (choice)
                {
                    case 1:
                        input = true;
                        Console.WriteLine("Da khoi tao danh sach thanh cong");
                        break;
                    case 2:
                        if (input)
                        {
                            Console.WriteLine("Danh sach hien tai la: ");
                            list.showList();
                        }
                        else
                            Console.WriteLine("Danh sach chua duoc khoi tao, vui long khoi tao danh sach: ");
                        break;
                    case 3:
                        if (input)
                        {
                            Console.WriteLine("Nhap 1 gia tri can them vao dau danh sach:");
                            x = NhapLieu.NhapSo();
                            list.InsertFirst(x);
                        }
                        else
                            Console.WriteLine("Danh sach chua duoc khoi tao, vui long khoi tao danh sach: ");
                        break;
                    case 4:
                        if (input)
                        {
                            Console.WriteLine("Nhap 1 gia tri can them vao cuoi danh sach:");
                            x = NhapLieu.NhapSo();
                            list.InsertLast(x);
                        }
                        else
                            Console.WriteLine("Danh sach chua duoc khoi tao, vui long khoi tao danh sach: ");
                        break;
                    case 5:
                        if (input)
                            Console.WriteLine($"Danh sach hien dang co {list.Count}");
                        else
                            Console.WriteLine("Danh sach chua duoc khoi tao, vui long khoi tao danh sach: ");
                        break;
                    case 6:
                        if (input)
                        {
                            Console.WriteLine("Nhap 1 gia tri can tim kiem trong danh sach: ");
                            x = NhapLieu.NhapSo();
                            if (list.SearchX(x) == null)
                            {
                                Console.WriteLine($"{x} không có trong dslk");
                            }
                            else
                            {
                                Console.WriteLine($"{x} có trong dslk");
                            }
                        }
                        else
                            Console.WriteLine("Danh sach chua duoc khoi tao, vui long khoi tao danh sach: ");
                        break;
                    case 7:
                        if (!list.IsEmpty())
                        {
                            IntNode max = list.GetMax();
                            Console.WriteLine($"Gia tri lon nhat trong ds la: {max.Data}");
                        }
                        else
                            Console.WriteLine("Danh sach chua duoc khoi tao.Vui long khoi tao danh sach");
                        break;
                    case 8:
                        if (!list.IsEmpty())
                        {
                            IntNode min = list.GetMin();
                            Console.WriteLine($"Gia tri nho nhat trong ds la: {min.Data}");
                        }
                        else
                            Console.WriteLine("Danh sach chua duoc khoi tao.Vui long khoi tao danh sach");
                        break;
                    case 9:
                        {
                            if (!list.IsEmpty())
                            {
                                MyList evenList = list.GetEvenList();
                                if (evenList.First != null)
                                {
                                    Console.WriteLine("DS cac so chan:");
                                    evenList.showList();
                                }
                                else
                                    Console.WriteLine("DS khong co so chan");
                            }
                            else
                                Console.WriteLine("Danh sach chua duoc khoi tao.Vui long khoi tao danh sach");
                            break;
                        }
                    case 10:
                        {
                            if (!list.IsEmpty())
                            {
                                MyList oddList = list.GetOddList();
                                if (oddList.First != null)
                                {
                                    Console.WriteLine("DS cac so le:");
                                    oddList.showList();
                                }
                                else
                                    Console.WriteLine("DS khong co so le");
                            }
                            else
                                Console.WriteLine("Danh sach chua duoc khoi tao.Vui long khoi tao danh sach");
                            break;
                        }
                    case 11:
                        if (input)
                        {
                            Console.WriteLine("Xoa phan tu co gia tri x:");
                            if (list.RemoveX())
                                list.showList();
                            else
                                Console.WriteLine("Khong tim thay phan tu can xoa");
                        }
                        else
                            Console.WriteLine("Danh sach chua duoc khoi tao, vui long khoi tao danh sach: ");
                        break;
                    case 12:
                        if (input)
                        {
                            list.ChenXSauY();
                            list.showList();
                        }
                        else
                            Console.WriteLine("Danh sach chua duoc khoi tao, vui long khoi tao danh sach: ");
                        break;
                    case 13:
                        if (input)
                        {
                            list.ChenXTruocY();
                            list.showList();
                        }
                        else
                            Console.WriteLine("Danh sach chua duoc khoi tao, vui long khoi tao danh sach: ");
                        break;

                    default:
                        Console.WriteLine("Ban chon thoat\n");
                        return;
                }
                Console.ReadLine();
            } while (true);

        }
    }
}