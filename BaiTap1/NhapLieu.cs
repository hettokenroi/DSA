using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap1
{
    internal class NhapLieu
    {
        public static int NhapSo()
        {
            int x;
            while (!int.TryParse(Console.ReadLine(), out x))
            {
                Console.Write("Gia tri khong hop le, nhap lai: ");
            }
            return x;
        }
        public static float NhapSoThuc()
        {
            float x;
            while (!float.TryParse(Console.ReadLine()?.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out x))
            {
                Console.Write("Gia tri khong hop le, nhap lai: ");
            }
            return x;
        }
    }
}
