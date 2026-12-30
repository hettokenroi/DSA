using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab8
{
    class IntTNode
    {
        public int data;
        private IntTNode left;
        private IntTNode right;

        public IntTNode(int x= 0)
        {
            data = x;
            left = right = null;
        }
        public IntTNode Left
        {
            get { return left; }
            set { left = value; }
        }
        public IntTNode Right
        {
            get { return right; }
            set { right = value; }
        }
        public bool InsertData(int x)
        {
            if (data == x)
            {
                return false;
            }
            if (data < x)
            {
                if (right == null)
                {
                    right = new IntTNode(x);
                    return true;
                }
                else
                {
                    return right.InsertData(x);
                }
            }
            else
                if (left == null)
                {
                    left = new IntTNode(x);
                    return true;
                }
                else
                    return left.InsertData(x);
        }
        public void NLR() //PreOrder
        {
            Console.Write(data + " ");
            if (left != null)
                left.NLR();
            if (right != null)
                right.NLR();
        } 
        public void LNR() //InOrder
        {
            if (left != null)
                left.LNR();
                Console.Write(data + " ");
            if (right != null)
                right.LNR();

        }
        public void LRN() //PostOrder
        {
            if (left != null)
                left.LRN();
            if (right != null)
                right.LRN();
            Console.Write(data + " ");
        }
        public int getLeafCount()
        {
            if (left == null && right == null)
            {
                return 1;
            }
            int countL = 0, countR = 0;
            if (left != null) 
                countL = left.getLeafCount();
            if (right != null)
                countR = right.getLeafCount();
            return countL+ countR;
        }
        public IntTNode SearchNode(int x)
        {
            
            
            if (data == x) return this;
            if (x < data) 
            {
                if (left == null) return null;
                return left.SearchNode(x);
            }
            else 
            {
                if (right == null) return null;
                return right.SearchNode(x);
            }
        }
        public IntTNode LeftSmallest()
        { 
            if (left == null) return this;
            return left.LeftSmallest();
        }

        public IntTNode Righthighest() 
        {
            if (right == null) return this;
            return right.Righthighest();
        }

        public int MinValue()
        {
            if (left == null)
                return data;
            return left.MinValue();
        }

        public bool Remove(int x, IntTNode parent)
        {
            if (x < this.data)
            {
                if (left != null)
                    return left.Remove(x, this);
                else
                    return false;
            }
            else if (x > this.data)
            {
                if (right != null)
                    return right.Remove(x, this);
                else
                    return false;
            }
            else
            {
                if (left != null && right != null)
                {
                    this.data = right.MinValue();
                    right.Remove(this.data, this);
                }
                else if (parent.left == this)
                    parent.left = (left != null) ? left : right;
                else if (parent.right == this)
                    parent.right = (left != null) ? left : right;
                return true;
            }
        }

    }
}
