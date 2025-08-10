using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface_Exmple02
{
    class Car : Vehciel, IMoveOnGround
    {
        public void Backward()
        {
            Console.WriteLine("For Car BackWard");
        }

        public void Forward()
        {
            Console.WriteLine("For Car ForWard");
        }

        public void Left()
        {
            Console.WriteLine("For Car Left");
        }

        public void Right()
        {
            Console.WriteLine("For Car Right");
        }
    }
}
