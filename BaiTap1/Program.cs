using System;

namespace BaiTap1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MangSinhVien ds = new MangSinhVien();
            int choice;
            bool input = false;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Nhap danh sach sinh vien");
                Console.WriteLine("2. Xuat danh sach sinh vien");
                Console.WriteLine("3. Sap xep danh sach theo ho ten");
                Console.WriteLine("4. Thoat");
                Console.WriteLine("------------------------------------");
                Console.WriteLine("Ban chon: ");
                choice = NhapLieu.NhapSo();
                switch (choice)
                {
                    case 1:
                        ds.NhapDanhSachSinhVien();
                        input = true;
                        Console.WriteLine("Da nhap danh sach thanh cong");
                        break;
                    case 2:
                        if (input)
                            ds.XuatMang();
                        else
                            Console.WriteLine("Danh sach chua duoc nhap, vui long nhap danh sach.");
                        break;
                    case 3:
                        if (input)
                        {
                            ds.SelectionSort_HoTenSV();
                            Console.WriteLine("Danh sach sau khi sap xep: ");
                            ds.XuatMang();
                        }
                        else
                            Console.WriteLine("Danh sach chua duoc nhap, vui long nhap danh sach.");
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
