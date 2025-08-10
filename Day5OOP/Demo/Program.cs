using Demo.Interface_Exmple01;
using Demo.Interface;
using Demo.Interface_Exmple01;
using Demo.Interface_Exmple02;

namespace Demo
{
    internal class Program
    {
        public static void PrintWithInterface(ISeries series)
        {
            if (series != null) {
                for (int i = 0; i <= 5; i++)
                {
                    Console.WriteLine($"{series.Current}");
                    series.GetNext();
                }
                series.Reset();
            }
            else
            {
                return;
            }
        }
        static void Main(string[] args)
        {
            #region Binding
            //TypeA A = new TypeB(1,2);
            //A.A = 1;
            ////A.B = 2; // invalid
            //A.MyFun01(); // A
            //A.MyFun02(); // B


            //TypeA typeARef = new TypeC(1, 2, 3); // type A indirect parent
            //typeARef.A = 10;
            ////typeARef.B = 20; // invalid
            ////typeARef.C = 30; // invalid
            //typeARef.MyFun01(); // type A / static binding
            //typeARef.MyFun02(); // type C / dynamic Binding


            //TypeB typeBRef = new TypeC(1, 2, 3);
            //typeBRef.A = 10;
            //typeBRef.B = 20;
            ////typeBRef.C = 30; // invalid

            //typeBRef.MyFun01(); // B
            //typeBRef.MyFun02(); // C

            //TypeA typeRef = new TypeD(1,2,3,4);
            //typeRef.MyFun01(); A
            //typeRef.MyFun02(); C

            //TypeA typeA = new TypeE(1,2,3,4,5) ;
            //TypeB typeB = new TypeE(1, 2, 3, 4, 5);
            //TypeC typeC = new TypeE(1, 2, 3, 4, 5);
            //TypeD typeD = new TypeE(1, 2, 3, 4, 5);



            //typeA.MyFun02(); // C
            //typeB.MyFun02(); // C
            //typeC.MyFun02(); // C
            //typeD.MyFun02(); // E


            #endregion

            #region Interface
            //IType typeRef;
            // declare reference from type IType
            //CLR will allocate 4 byte at heap

            //typeRef = new IType(); // invalid

            //typeRef = new Demo.Interface.Type();
            //typeRef.MyProperty = 1;
            //typeRef.MyMethod();
            //typeRef.Print();


            //Demo.Interface.Type type = new Demo.Interface.Type();
            //type.MyProperty = 1;
            //type.MyMethod();
            //type.Print(); // iinvalid

            #endregion


            #region Exmple01 Interface
            //TypeA typeRef = new TypeA();
            //TypeB typeRefB = new TypeB();

            //PrintWithInterface(typeRef);
            //PrintWithInterface(typeRefB);

            #endregion

            #region Interface Exmple02
            //Car car = new Car();
            //car.speed = 50;
            //car.Backward();
            //car.Forward();
            //car.Left();
            //car.Right();



            //AirPlane airPlane = new AirPlane();

            //airPlane.speed = 500;
            //airPlane.Forward();
            //airPlane.Backward(); // invalid [implemented explicitly]
            //airPlane.Left(); // invalid [implemented explicitly]
            //airPlane.Right(); // invalid [implemented explicitly]

            //IMoveOnAir onAir = new AirPlane();
            //onAir.Forward();
            //onAir.Backward();
            //onAir.Left();
            //onAir.Right();

            //IMoveOnGround onGround = new AirPlane();
            //onGround.Forward();
            //onGround.Backward();
            //onGround.Left();
            //onGround.Right();



            #endregion





        }
    }
}
