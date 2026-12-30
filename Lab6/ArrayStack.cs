using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    class ArrayStack
    {
        //properties
        private int[] stkArray;
        private int stkMax;
        private int stkTop;
        // get/set
        public int[] StkArray { get => stkArray; set => stkArray = value; }
        public int StkMax 
        { 
            get => stkMax;
            set {
                if (value > 0 && value <= 100)               
                    stkMax = value;              
                else           
                    stkMax = 0;              
            } 
        }
        public int StkTop { get => stkTop; set => stkTop = value; }
        //constructor
        public ArrayStack(int max = 0)
        {
            StkMax = max;
            StkArray = new int[StkMax];
            StkTop = -1;
        }
        //IsEmpty, IsFull
        public bool isEmpty()
        {
            return stkTop == -1;
        }
        public bool isFull()
        {
            return stkTop == stkMax - 1;
        }
        //push
        public bool push(int x)
        {
            if (isFull())
            {
                return false;
            }
            stkArray[++stkTop] = x; 
            return true;
            //stkTop++;
            //stkArray[stkTop] = x;
        }

        //pop
        public bool pop(out int data)
        {
            if (isEmpty()) { data = -1; return false; }
            data = stkArray[stkTop--];
            return true;
        }
        // top/peek
        public bool top(out int data)
        {
            if (isEmpty()) { data = -1; return false; }
            data = stkArray[StkTop];
            return true;
        }

        
    }
}
