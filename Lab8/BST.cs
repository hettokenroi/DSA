using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8
{
    internal class BST
    {
        private IntTNode root;
        int count;
        public int Count { get => count; }
        public BST()
        {
            root = null;
            count = 0;
        }

        public bool Insert(int x)
        {
            if (root == null)
            {
                root = new IntTNode(x);
                count++;
                return true;
            }
            bool kq = root.InsertData(x);
            if (kq) count++;
            return kq;
        }
        public void Input()
        {
            int x;
            do
            {
                Console.Write("Nhap gia tri can them vao cay BST(Gtri trung se ket thuc): " );
                x = NhapLieu.NhapSo();
                if (Insert(x) == false) break;
            } while (true);
        }
        public void processNLR()
        {
            if(root == null)
            {
                return;
            }
            root.NLR();
            Console.WriteLine();
        }
        public void processLNR()
        {
            if(root == null)
            {
                return;
            }root.LNR();
        }
        public void processLRN() 
        { 
            if(root == null)
            {
                return;
            }root.LRN();
        }
        public int CountLeaf()
        {
            if (root ==null)
            {
                return 0;
            }
            return root.getLeafCount();
        }

        public void ListByLevel(int level = 0)
        {
            if (root == null)
            {
                return;
            }
            Queue<Tuple<IntTNode, int>> list = new Queue<Tuple<IntTNode, int>>();
            list.Enqueue(Tuple.Create(root, level));
            int levelParent = level;
            Console.Write($"Level {level}: ");
            while (list.Count > 0)
            {
                Tuple<IntTNode, int> cur = list.Dequeue();
                int levelCurrent = cur.Item2;
                if (levelCurrent != levelParent)
                {
                    Console.WriteLine();
                    Console.Write($"Level {levelCurrent}: ");
                    levelParent = levelCurrent;
                }
                Console.Write($"{cur.Item1.data,4}");
                if (cur.Item1.Left != null) list.Enqueue(Tuple.Create(cur.Item1.Left, levelCurrent + 1));
                if (cur.Item1.Right != null) list.Enqueue(Tuple.Create(cur.Item1.Right, levelCurrent + 1));
            }
        }

        public IntTNode FindX(int x)
        {
            if (root == null) return null;
            return root.SearchNode(x);
        }

        public IntTNode FindMin()
        {
            if (root == null) return null;
            return root.LeftSmallest();
        }

        public IntTNode FindMax()
        {
            if (root == null) return null;
            return root.Righthighest();
        }


        public bool Remove(int x)
        {
            
            if (root == null)
                return false;
            bool kq;
            if (root.data == x)
            {
                IntTNode tmp = new IntTNode(0);
                tmp.Left = root;
                kq = root.Remove(x, tmp);
                root = tmp.Left;
                if (kq) count--;
                return kq;
            }
            kq = root.Remove(x, null);
            if (kq) count--;
            return kq;
        }

        

    }
}
