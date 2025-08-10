using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    class TypeC : TypeB
    {
        public int C {  get; set; }
        public TypeC(int a , int b , int c):base(a,b)
        { 
            C = c;
        }
        public new void MyFun01()
        {
            Console.WriteLine("I am TypeC [Child]");
        }
        public override void MyFun02()
        {
            //base.MyFun02(); // typeB
            Console.WriteLine($"TypeC A ={A} , B = {B} , C = {C}");
        }
    }
}
