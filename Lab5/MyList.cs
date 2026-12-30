using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class MyList
    {
        private IntNode first;
        private IntNode last;

        public IntNode First
        {
            get { return first; }
            set { first = value; }
        }
        public IntNode Last
        {
            get { return last; }
            set { last = value; }
        }
        public int Count
        {
            get
            {
                if (IsEmpty())
                    return 0;
                int count = 0;

                IntNode p = first;
                while (p != null)
                {
                    count++;
                    p = p.Next;
                }
                return count;
            }
        }
        public MyList()
        {
            first = last = null;
        }

        public bool IsEmpty()
        {
            return first == null; /*first = null && last = null*/
        }
        public void AddFirst(IntNode newNode)
        {
            if (IsEmpty())
                first = last = newNode;
            else
            {
                newNode.Next = first;
                first = newNode;
            }
        }

        public void AddLast(IntNode newNode)
        {
            if (IsEmpty())
                first = last = newNode;
            else
            {
                last.Next = newNode;
                last = newNode;
            }
        }
        public void Input()
        {
            int x;
            do
            {
                Console.Write("Gia tri (Nhap 0 de ket thuc): ");
                int.TryParse(Console.ReadLine(), out x);
                if (x == 0)
                    return;
                IntNode newNode = new IntNode(x);
                AddLast(newNode);
            }
            while (true);
        }
        public void showList()
        {
            if (IsEmpty())
                Console.WriteLine("Danh sach rong");
            else
            {

                IntNode cur = first;
                while (cur != null)
                {
                    Console.Write(cur.Data + " -> ");
                    cur = cur.Next;
                }
                Console.WriteLine("null");
            }
        }
        public void InsertFirst(int x)
        {
            IntNode newNode = new IntNode(x);
            if (IsEmpty())
                first = last = newNode;
            else
            {
                newNode.Next = first;
                first = newNode;
            }
        }
        public void InsertLast(int x)
        {
            IntNode newNode = new IntNode(x);
            if (IsEmpty())
                first = last = newNode;
            else
            {
                last.Next = newNode;
                last = newNode;
            }
        }

        public IntNode SearchX(int x)
        {
            IntNode p = first;
            while (p != null && p.Data != x)
            {
                p = p.Next;
            }
            return p;
        }

        public IntNode GetMax()
        {
            IntNode max = first;
            if (max == null)
            {
                return null;
            }
            IntNode p = max.Next;
            while (p != null)
            {
                if (p.Data > max.Data)
                {
                    max = p;
                }
                p = p.Next;
            }
            return max;
        }
        public IntNode GetMin()
        {
            IntNode min = first;
            if (min == null)
            {
                return null;
            }
            IntNode p = min.Next;
            while (p != null)
            {
                if (p.Data < min.Data)
                {
                    min = p;
                }
                p = p.Next;
            }
            return min;
        }
        public MyList GetEvenList()
        {
            MyList evenList = new MyList();
            IntNode p = first;
            while (p != null)
            {
                if (p.Data % 2 == 0)
                {
                    IntNode newNode = new IntNode(p.Data);
                    evenList.AddLast(newNode);
                }
                p = p.Next;
            }
            return evenList;
        }
        public MyList GetOddList()
        {
            MyList oddList = new MyList();
            IntNode p = first;
            while (p != null)
            {
                if (p.Data % 2 != 0)
                {
                    IntNode newNode = new IntNode(p.Data);
                    oddList.AddLast(newNode);
                }
                p = p.Next;
            }
            return oddList;
        }
        public IntNode nodeQ(IntNode p)
        {
            if (p == first)
                return null;
            IntNode q = first;
            while (q.Next != p)
                q = q.Next;
            return q;
        }
        public void RemoveAt(IntNode p)
        {
            if (p == first && p == last)
                first = last = null;
            else if (p == last)
            {
                IntNode q = nodeQ(p);
                q.Next = null;
                last = q;
            }
            else
            {
                IntNode pSau1 = p.Next;
                IntNode pSau2 = pSau1.Next;
                p.Data = pSau1.Data;
                p.Next = pSau2;
                if (pSau1 == last)
                    last = p;
                p = pSau1;
            }
            p = null;
        }
        public bool RemoveX()
        {
            int x = NhapLieu.NhapSo();
            IntNode pX = SearchX(x);
            if (pX == null)
                return false;
            RemoveAt(pX);
            Console.WriteLine($"Danh sach sau khi xoa phan tu: {x}");
            return true;
        }
        //-------------Insert-------------
        public void Swap(IntNode a, IntNode b)
        {
            int temp = a.Data;
            a.Data = b.Data;
            b.Data = temp;
        }
        public void InsertAfterP(IntNode p, IntNode pNew)
        {
            if (p == last)
                AddLast(pNew);
            else
            {
                pNew.Next = p.Next;
                p.Next = pNew;
            }
        }
        public void InsertBeforeP(IntNode p, IntNode pNew)
        {
            InsertAfterP(p, pNew);
            Swap(p, pNew);
        }
        public void ChenXSauY()
        {
            Console.Write("Nhap gia tri can chen x = ");
            int x = NhapLieu.NhapSo();
            IntNode pX = new IntNode(x);
            Console.Write("Chen sau phan tu y = ");
            int y = NhapLieu.NhapSo();
            IntNode pY = SearchX(y);
            if (pY == null)
                AddFirst(pX);
            else
                InsertAfterP(pY, pX);
        }
        public void ChenXTruocY()
        {
            Console.Write("Nhap gia tri can chen x = ");
            int x = NhapLieu.NhapSo();
            IntNode pX = new IntNode(x);
            Console.Write("Chen truoc phan tu y = ");
            int y = NhapLieu.NhapSo();
            IntNode pY = SearchX(y);
            if (pY == null)
                AddFirst(pX);
            else
                InsertBeforeP(pY, pX);
        }
    }
}
