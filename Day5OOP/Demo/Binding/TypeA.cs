using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    class TypeA
    {

        public TypeA(int a) {
        A = a;
        }

        public int A { get; set; }

        // static polymorphism
        public void MyFun01()
        {
            Console.WriteLine("I am Type A [Base]");
        }

        // dynamic polymorphism
        public virtual void MyFun02()
        {
            Console.WriteLine($"Type A, A = {A}");
        }

    }
}
