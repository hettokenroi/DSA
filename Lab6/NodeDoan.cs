using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    internal class NodeDoan
    {
        private int left;
        private int right;
        private NodeDoan next;

        public int Left
        {
            get { return left; }
            set { left = value; }
        }
        public int Right
        {
            get { return right; }
            set { right = value; }
        }
        public NodeDoan Next
        {
            get { return next; }
            set { next = value; }
        }
        public NodeDoan(int left, int right)
        {
            this.left = left;
            this.right = right;
            next = null;
        }
    }
}
