using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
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
    }
}
