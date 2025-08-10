using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface
{
    class Type : IType
    {
        private int myProperty;
        public int MyProperty { get { return myProperty; } set { myProperty = value; } }

        public void MyMethod()
        {
            Console.WriteLine("jlkjlkjlkj");
        }

    }
}
