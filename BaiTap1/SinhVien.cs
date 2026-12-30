using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap1
{
    internal class SinhVien
    {
        //Fields
        private string maSo;
        private string hoTen;
        private string chuyenNganh;
        private int namSinh;
        private float diemTB;
        private string loai;

        //Properties
        public string MaSo
        {
            get { return maSo; }
            set { maSo = value; }
        }
        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }
        public string ChuyenNganh
        {
            get { return chuyenNganh; }
            set { chuyenNganh = value; }
        }
        public int NamSinh
        {
            get { return namSinh; }
            set
            {
                if (KiemTraNamSinh(value))
                    namSinh = value;
            }
        }

        public float DiemTB
        {
            get { return diemTB; }
            set
            {
                if (KiemTraDiemTB(value))
                    diemTB = value;
            }
        }

        public string Loai
        {
            get { return loai; }
            set { loai = value; }
        }
        //Constructors
        public SinhVien() { }
        public SinhVien(string ms, string ht, string cn, int ns, float dtb)
        {
            this.maSo = ms;
            this.hoTen = ht;
            this.chuyenNganh = cn;
            this.namSinh = ns;
            this.diemTB = dtb;
            XepLoai();
        }
        public SinhVien(SinhVien sv)
        {
            maSo = sv.maSo;
            hoTen = sv.hoTen;
            chuyenNganh = sv.chuyenNganh;
            namSinh = sv.namSinh;
            diemTB = sv.diemTB;
            loai = sv.loai;
        }

        //Methods
        public bool KiemTraNamSinh(int ns)
        {
            int cur = DateTime.Now.Year;
            if (cur - ns < 17 || cur - ns > 70)
                return false;
            else
                return true;
        }

        public bool KiemTraDiemTB(float dtb)
        {
            if (dtb < 0 || dtb > 10)
                return false;
            else
                return true;
        }

        public void XepLoai()
        {
            if (diemTB < 5)
            {
                loai = "Kem";
            }
            else if (diemTB >= 5 && diemTB < 7)
            {
                loai = "Trung binh";
            }
            else if (diemTB >= 7 && diemTB < 8)
            {
                loai = "Kha";
            }
            else
            {
                loai = "Gioi";
            }
        }
        public void Nhap()
        {
            Console.Write("Nhap ma so SV: ");
            maSo = Console.ReadLine();
            Console.Write("Nhap ho ten SV: ");
            hoTen = Console.ReadLine();
            Console.Write("Nhap chuyen nganh SV: ");
            chuyenNganh = Console.ReadLine();
            Console.Write("Nhap nam sinh SV: ");
            namSinh = NhapLieu.NhapSo();
            while (!(KiemTraNamSinh(namSinh)))
            {
                Console.Write("Nam sinh khong hop le (17 - 70 tuoi), nhap lai: ");
                namSinh = NhapLieu.NhapSo();
            }
            Console.Write("Nhap diem TB SV: ");
            diemTB = NhapLieu.NhapSoThuc();
            while (!(KiemTraDiemTB(diemTB)))
            {
                Console.Write("Diem TB phai tu 0 den 10, nhap lai: ");
                diemTB = NhapLieu.NhapSoThuc();
            }
            XepLoai();
        }

        public void Xuat()
        {
            Console.WriteLine($"MSSV: {maSo}");
            Console.WriteLine($"Ho ten: {hoTen}");
            Console.WriteLine($"Chuyen nganh: {chuyenNganh}");
            Console.WriteLine($"Nam sinh: {namSinh}");
            Console.WriteLine($"Diem TB: {diemTB}");
            Console.WriteLine($"Loai: {loai}");
        }

    }
}
