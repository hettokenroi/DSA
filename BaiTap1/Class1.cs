using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap1
{
    internal class MangSinhVien
    {
        //Fields
        private SinhVien[] a;

        //Constructors
        public MangSinhVien()
        { }
        //Methods
        public bool KiemTraKichThuoc(int n)
        {
            if (n <= 0 || n > 1000000)
                return false;
            else
                return true;
        }

        public void NhapMang()
        {
            int n;
            do
            {
                Console.WriteLine("Nhap so luong sinh vien (0<n<=1.000.000): ");
                n = NhapLieu.NhapSo();
            }
            while (!KiemTraKichThuoc(n));
            a = new SinhVien[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Nhap thong tin sinh vien thu {i + 1}: ");
                a[i] = new SinhVien();
                a[i].Nhap();
            }
        }

        public void XuatMang()
        {
            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine($"Thong tin sinh vien thu {i + 1}: ");
                a[i].Xuat();
            }
        }
        public bool TonTai(string msx, int vt)
        {
            for (int i = 0; i < vt; i++)
            {
                if (a[i].MaSo.CompareTo(msx) == 0)
                    return true;
            }
            return false;
        }

        public void NhapDanhSachSinhVien()
        {
            int n;
            do
            {
                Console.WriteLine("Nhap so luong sinh vien (0<n<=1.000.000): ");
                n = NhapLieu.NhapSo();
            }
            while (!KiemTraKichThuoc(n));
            a = new SinhVien[n];
            for (int i = 0; i < n; i++)
            {
                {
                    Console.WriteLine($"Nhap thong tin sinh vien thu {i + 1}: ");
                    a[i] = new SinhVien();
                    a[i].Nhap();
                }
                while (i > 0 && TonTai(a[i].MaSo, i))
                {
                    Console.WriteLine("Nhap lai ma so sv: ");
                    a[i].MaSo = Console.ReadLine();
                }
            }
        }

        public void SelectionSort_HoTenSV()
        {
            for (int i = 0; i < a.Length; i++)
            {
                int vtmin = i;
                for (int j = i + 1; j < a.Length; j++)
                {
                    if (string.Compare(a[vtmin].HoTen, a[j].HoTen, StringComparison.Ordinal) > 0)
                    {
                        vtmin = j;
                    }
                }
                var temp = a[i];
                a[i] = a[vtmin];
                a[vtmin] = temp;
            }
        }
    }
}
