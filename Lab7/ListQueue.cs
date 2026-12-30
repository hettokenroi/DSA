using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7
{
    internal class ListQueue
    {
        Node front;
        Node rear;
       
        public Node Front
        {
            get => front;
            set => front = value;
        }
        public Node Rear
        {
            get => rear;
            set => rear = value;
        }

        public ListQueue()
        {
            front = null;
            rear = null;
        }
        public bool IsEmpty()
        {
            return front == null;
        }
        public bool EnQueue( int newItem)
        {
            Node qNew = new Node(newItem);
            if(rear == null)
            {
                front = rear = qNew;
            }
            else
            {
                rear.next = qNew;
                rear = qNew;
            }
            return true;
        }
        public bool DeQueue(out int outItem)
        {
            if (IsEmpty())
            {
                outItem = 0;
                return false;
            }
            outItem = front.Data;
            front = front.next;
            if(front == null)
                rear = null;
            return true;
        }
        public bool Top(out int outItem)
        {
            if (IsEmpty())
            {
                outItem = 0;
                return false;
            }
            outItem = front.Data;
            return true;
        }
        public bool Last(out int lastItem)
        {
            if (IsEmpty())
            {
                lastItem = 0;
                return false;
            }
            lastItem = rear.Data;
            return true;

        }
    }
}
