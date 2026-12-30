using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    class Node
    {
        private int data;
        public Node next;

        public int Data { get => data; set => data = value; }
        Node Next { get => next; set => next = value; }

        public Node(int x = 0)
        {
            data = x;
            next = null;
        }
    }
}
