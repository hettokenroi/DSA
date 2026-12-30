using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7
{
    internal class Node
    {
        public int data;
        public Node next;

        public Node( int data)
        {
            this.data = data;
            next = null;
        }
        public int Data
        {
            get => data;
            set => data = value;
        }
        internal Node Next
        {
            get => next;
            set => next = value;
        }
    }
}
