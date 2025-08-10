using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface_Exmple02
{
    class AirPlane : Vehciel, IMoveOnGround, IMoveOnAir
    {
        void IMoveOnGround.Backward()
        {
            Console.WriteLine("Backward on Ground"); 
        }

        void IMoveOnAir.Backward()
        {
            Console.WriteLine("Backward on Air");
        }

       public void Forward()
        {
            Console.WriteLine("Forward on Ground");
        }

     

        void IMoveOnGround.Left()
        {
            Console.WriteLine("Left on Ground");
        }

        void IMoveOnAir.Left()
        {
            Console.WriteLine("Left on Air");
        }

        void IMoveOnGround.Right()
        {
            Console.WriteLine("Right on Ground");
        }

        void IMoveOnAir.Right()
        {
            Console.WriteLine("Right on Air");
        }
    }
}
