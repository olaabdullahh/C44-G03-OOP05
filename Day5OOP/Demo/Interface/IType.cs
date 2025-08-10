using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface
{
   public interface IType
    {
        //1. signature  for property
        public int MyProperty { get; set; }

        //2.signature for methods

        public void MyMethod();

        //3. defult implemanted methods

        public void Print() { // c# 8.0
            Console.WriteLine($"Hello");
        }

    }
}
