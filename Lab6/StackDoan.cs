using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    internal class StackDoan
    {
        private NodeDoan top;

        public NodeDoan Top { get => top; set => top = value; }

        public StackDoan()
        {
            top = null;
        }
        public bool IsEmpty()
        {
            return top == null;
        }
        //push
        public bool Push(int l, int r)
        {
            NodeDoan newNode = new NodeDoan(l, r);
            newNode.Next = top;
            top = newNode;
            return true;
        }
        //pop
        public bool Pop(out int l, out int r)
        {
            if (IsEmpty()) { l = r = -1; return false; }
            l = top.Left;
            r = top.Right;
            top = top.Next;
            return true;
        }
    }
}
