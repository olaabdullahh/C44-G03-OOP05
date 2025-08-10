using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface_Exmple01
{
    class TypeA : ISeries
    {
        //private int current;
        //public int Current { get; set; }
        //public void GetNext()
        //{
        //    if (current == 0)
        //    {
        //        current++;
        //    }
        //}
        public int Current { get; set; }

        public void GetNext()
        {
            Current += 2;
        }
    }
}
