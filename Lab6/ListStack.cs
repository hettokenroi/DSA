using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{   
    class ListStack
    {
        Node top;
        internal Node Top { get => top; set => top = value; }
        public ListStack()
        {
            top = null;

        }
        public bool isEmpty()
        {
            return top == null;
        }
        public bool Push(int x)
        {
            Node newNode = new Node(x);
            if (isEmpty())
                top = newNode;
            else
            {
                newNode.next = top;
                top = newNode;
            }
            return true;
        }
        //pop
        public bool Pop(out int data)
        {
            if (isEmpty()) { data = -1; return false; }
            data = top.Data;
            top = top.next;
            return true;
        }
        // top/peek
        public bool Peek(out int data)
        {
            if (isEmpty()) { data = -1; return false; }
            data = top.Data;
            return true;
        }
    }
}
