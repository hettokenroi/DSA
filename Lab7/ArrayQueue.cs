using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7
{
    internal class ArrayQueue
    {
        private int[] qArray;
        private int qMax;
        private int qFront, qRear;

        public int[] QArray
        {
            get => qArray; 
            set => qArray = value;
        }
        public int QMax
        {
            get => qMax;
            set
            {
                if (value <= 0 || value > 100)
                {
                    qMax = 0;
                }
                else
                {
                    qMax = value;
                }
            }
        }
        public int QFront
        {
            get => qFront;
            set => qFront = value; 
        }
        public int QRear
        {
            get => qRear;
            set => qRear = value;
        }
        public ArrayQueue(int max = 0)
        {
            QMax = max;
            qArray = new int[qMax];
            qFront = qRear = -1;
        }
        public bool isEmpty()
        {
            return (qRear == -1 && qFront == -1);
        }
        public bool isFull()
        {
            return qMax == 0 || (qFront == 0 && qRear == qMax - 1) || (qRear == qFront -1) ;
        }
        public bool EnQueue(int x)
        {
            if (isFull())  return false; 
            if (isEmpty()) 
            {
                qFront = qRear = 0;
            }
            else
            {
                if (qRear == qMax - 1)
                {
                    qRear = 0;
                }
                else
                {
                    qRear++;
                }
            }
            qArray[qRear] = x;
            return true;
        }
        public bool DeQueue(out int outItem)
        {
            outItem = 0;
            if (isEmpty()) return false;
            outItem = qArray[qFront];
            if (qFront == qRear)
                qFront = qRear = -1;
            else if (qFront == qMax - 1)
                qFront = 0;
            else
                qFront++;
            return true;
        }
        public bool Top(out int topItem)
        {
            topItem = 0;
            if (isEmpty()) return false;
            topItem = qArray[qFront];
            return true;
        }
        public void Display()
        {
            if (qFront == -1)
                Console.WriteLine("Queue rong");
            else
            {
                int i = qFront;
                while (i != qRear)
                {
                    Console.Write($"{qArray[i]} ");
                    if (i == qMax - 1)
                        i = 0;
                    else
                        i++;
                }
                Console.WriteLine(qArray[qRear]);
            }
        }
    }
}
