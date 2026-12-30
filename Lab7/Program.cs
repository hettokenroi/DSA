using System;

namespace Lab7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayQueue s = new ArrayQueue(5);
            int n;
            ListQueue listQueue = new ListQueue();

            int choice;
            bool init = false;
            int x;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Khoi tao queue");
                Console.WriteLine("2. Nhap nhieu phan tu(>= 0) vao queue");
                Console.WriteLine("3. Xuat cac phan tu trong queue tu Front -> Rear");
                Console.WriteLine("4. Them 1 phan tu vao queue");
                Console.WriteLine("5. Lay 1 phan tu? tu` queue");
                Console.WriteLine("6. Kiem tra queue rong");
                Console.WriteLine("7. Kiem tra queue day");
                Console.WriteLine("8. Them phan tu(>= 0) vao ListQueue");
                Console.WriteLine("9. Lay 1 phan tu tu ListQueue");
                Console.WriteLine("10. Kiem tra ListQueue rong");
                Console.WriteLine("11. Xem phan tu dau ListQueue");
                Console.WriteLine("12. Xem phan tu cuoi ListQueue");
                Console.WriteLine("13. Thoat");
                Console.WriteLine("------------------------------------");
                Console.WriteLine("Ban chon: ");
                choice = NhapLieu.NhapSo();
                switch (choice) 
                {
                    case 1:
                        init = true;
                        Console.WriteLine("Queue da duoc khoi tao");
                        break;
                    case 2:
                        if (init)
                        {
                            Console.Write("Nhap so luong phan tu can nhap : ");
                            n = NhapLieu.NhapSo();
                            for (int i = 0; i < n; i++)
                            {
                                Console.Write($"Phan tu thu {i + 1}: ");
                                x = NhapLieu.NhapSo();
                                if (s.EnQueue(x) == false)
                                {
                                    Console.WriteLine("Queue da day, ket thuc");
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine($"Da them {x} vao Queue");
                                }
                            }
                        }
                        else
                            Console.WriteLine("Queue chua duoc khoi tao, vui long khoi tao queue.");
                        break;
                    case 3:
                        if (init)
                        {
                            Console.WriteLine("Cac phan tu trong queue tu Front -> Rear:");
                            s.Display();
                        }
                        else
                            Console.WriteLine("queue chua duoc khoi tao, vui long khoi tao queue.");
                        break;
                    case 4:
                        if (init)
                        {
                            Console.WriteLine("Nhap gia tri can them vao queue: ");
                            x = NhapLieu.NhapSo();
                            if (s.EnQueue(x))
                            {
                                Console.WriteLine("Da them vao queue thanh cong.");
                            }
                            else
                            {
                                Console.WriteLine("Queue da day, khong the them.");
                            }
                        }
                        else
                            Console.WriteLine("queue chua duoc khoi tao, vui long khoi tao queue.");
                        break;
                    case 5:
                        if (init)
                        {
                            if (s.DeQueue(out x))
                                Console.WriteLine($"Da lay {x} ra khoi queue");
                            else
                                Console.WriteLine("Queue rong, khong the lay ra.");
                        }
                        else
                            Console.WriteLine("queue chua duoc khoi tao, vui long khoi tao queue.");
                        break;
                    case 6:
                        if (init)
                        {
                            if (s.isEmpty())
                            {
                                Console.WriteLine("Queue rong");
                            }
                            else
                                Console.WriteLine("Queue khong rong");
                        }
                        else
                            Console.WriteLine("queue chua duoc khoi tao, vui long khoi tao queue.");
                        break;
                    case 7:
                        if (init)
                        {
                            if (s.isFull())
                            {
                                Console.WriteLine("Queue day");
                            }
                            else
                                Console.WriteLine("Queue chua day");
                        }
                        else
                            Console.WriteLine("queue chua duoc khoi tao, vui long khoi tao queue.");
                        break;
                    case 8:
                        if (init)
                        {
                            do
                            {
                                Console.Write("Moi nhap x (x < 0 de ket thuc): ");
                                x = NhapLieu.NhapSo();
                                if (x < 0)
                                    break;
                                listQueue.EnQueue(x);
                                Console.WriteLine($"Da them {x} vao ListQueue");
                            } while (true);
                        }
                        else
                            Console.WriteLine("queue chua duoc khoi tao, vui long khoi tao queue.");
                        break;
                    case 9:
                        if (init)
                        {
                            if (listQueue.DeQueue(out x))
                                Console.WriteLine($"Da lay {x} ra khoi ListQueue");
                            else
                                Console.WriteLine("ListQueue rong, khong the lay ra.");
                        }
                        else
                            Console.WriteLine("queue chua duoc khoi tao, vui long khoi tao queue.");
                        break;
                    case 10:
                        if (init)
                        {
                            if (listQueue.IsEmpty())
                                Console.WriteLine("ListQueue rong");
                            else
                                Console.WriteLine("ListQueue khong rong");
                        }
                        else
                            Console.WriteLine("queue chua duoc khoi tao, vui long khoi tao queue.");
                        break;
                    case 11:
                        if (init)
                        {
                            if (listQueue.Top(out x))
                                Console.WriteLine($"Phan tu dau ListQueue la: {x}");
                            else
                                Console.WriteLine("ListQueue rong, khong co phan tu dau.");
                        }
                        else
                            Console.WriteLine("queue chua duoc khoi tao, vui long khoi tao queue.");
                        break;
                    case 12:
                        if (init)
                        {
                            if (listQueue.Last(out x))
                                Console.WriteLine($"Phan tu cuoi ListQueue la: {x}");
                            else
                                Console.WriteLine("ListQueue rong, khong co phan tu cuoi.");
                        }
                        else
                            Console.WriteLine("queue chua duoc khoi tao, vui long khoi tao queue.");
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