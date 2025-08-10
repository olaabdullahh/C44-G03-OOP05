using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    class TypeD : TypeC
    {
        public int D {  get; set; }
        public TypeD( int a, int b, int c , int d):base(a,b,c)
        { 
        D = d;
        }

        public new void MyFun01()
        {
            Console.WriteLine("i am type D [Child]");
        }
        public new virtual void MyFun02()
        {
            Console.WriteLine($"D = {D} ");
        }
    }
}
