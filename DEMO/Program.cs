using DEMO.Built_in_interfaces;
using System.Diagnostics;
using System.Text;
namespace DEMO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region shallow and deep
            #region array of value type 
            //int[] arr01 = { 1,2,3};
            //int[] arr02 = new int[3];

            //Console.WriteLine($"arr01 {arr01.GetHashCode()}");
            //Console.WriteLine($"arr02 {arr02.GetHashCode()}");

            #region shallow 
            //arr02 = arr01;

            //Console.WriteLine("after sahllow ");
            //Console.WriteLine($"arr01 {arr01.GetHashCode()}");
            //Console.WriteLine($"arr02 {arr02.GetHashCode()}");
            //arr01[0] = 100;
            //Console.WriteLine($"arr01[0] {arr01[0]}");
            //Console.WriteLine($"arr02[0] {arr02[0]}");


            #endregion
            #region deep
            //arr02 =(int[]) arr01.Clone();

            //Console.WriteLine("after deep ");

            //Console.WriteLine($"arr01 {arr01.GetHashCode()}");
            //Console.WriteLine($"arr02 {arr02.GetHashCode()}");

            //arr01[0] = 100;
            //Console.WriteLine($"arr01[0] {arr01[0]}");
            //Console.WriteLine($"arr02[0] {arr02[0]}");

            #endregion
            #endregion
            #endregion

            #region array of reference type
            #region muttble
            //StringBuilder[] names01 = { new StringBuilder("omar") };
            //StringBuilder[] names02 =new StringBuilder[1];
            //Console.WriteLine($"names01 {names01.GetHashCode()}");
            //Console.WriteLine($"names02 {names02.GetHashCode()}");


            #region shallow 
            //Console.WriteLine("shallow");

            //names02 = names01;
            //Console.WriteLine($"names01 {names01.GetHashCode()}");
            //Console.WriteLine($"names02 {names02.GetHashCode()}");
            // Console.WriteLine(names01[0]);
            //Console.WriteLine(names02[0]);

            //names01[0].Append(" ahmed");
            //Console.WriteLine(names01[0]);
            //Console.WriteLine(names02[0]);
            #endregion
            //Console.WriteLine("deep");
            #region deep
            //names02 = (StringBuilder[])names01.Clone();
            //Console.WriteLine($"names01 {names01.GetHashCode()}");
            //Console.WriteLine($"names02 {names02.GetHashCode()}");
            //Console.WriteLine(names01[0]);
            //Console.WriteLine(names02[0]);
            //names01[0].Append("ahmed");
            //Console.WriteLine(names01[0]);
            //Console.WriteLine(names02[0]);
            #endregion










            #endregion
            #region immutable
            //string[] names01 = {"omar","amr" };
            //string[] names02 = new string[2];

            //Console.WriteLine($"names01 {names01.GetHashCode()}");
            //Console.WriteLine($"names02 {names02.GetHashCode()}");
            #region shallow 
            //names02 = names01;
            //Console.WriteLine($"names01 {names01.GetHashCode()}");
            //Console.WriteLine($"names02 {names02.GetHashCode()}");
            //Console.WriteLine(names01[0]);
            //Console.WriteLine(names02[0]);

            //names01[0] = "ahmed";
            //Console.WriteLine($"names01 {names01.GetHashCode()}");
            //Console.WriteLine($"names02 {names02.GetHashCode()}");
            //Console.WriteLine(names01[0]);
            //Console.WriteLine(names02[0]);
            #endregion
            #region deep
            //names02 = (string[])names01.Clone();

            //Console.WriteLine("after deep ");
            //Console.WriteLine($"names01 {names01.GetHashCode()}");
            //Console.WriteLine($"names02 {names02.GetHashCode()}");
            //Console.WriteLine(names01[0]);
            //Console.WriteLine(names02[0]);
            //names01[0] = "ahmed";
            //Console.WriteLine(names01[0]);
            //Console.WriteLine(names02[0]);
            #endregion
            #endregion
            #endregion

            #region iclonable
            //Employee emp01 =new Employee
            //{
            //    ID = 10,
            //    Name = "Omar",
            //    Salary = 5000
            //};
            //Employee emp02 = new Employee
            //{
            //    ID = 20,
            //    Name = "mona",
            //    Salary = 8000
            //};


            //Console.WriteLine($"emp01 {emp01.GetHashCode()}");
            //Console.WriteLine($"emp02 {emp02.GetHashCode()}");

            ////emp02 = (Employee)emp01.Clone() ;
            //emp02 = new Employee(emp01);
            //Console.WriteLine("after deep ");
            //Console.WriteLine($"frist employee{emp01}");

            //Console.WriteLine($"frist employe e{emp01.GetHashCode()}");

            //Console.WriteLine($"sec employee{emp02}");
            //Console.WriteLine($"sec employee{emp02.GetHashCode()}");



            #endregion

            Employee[] employees =
            {
                new Employee()
                {
                    ID = 10,
                    Name = "Omar",
                    Salary = 6000
                },
                new Employee()
                {
                    ID = 20,
                    Name = "ahmed ",
                    Salary = 10000
                },
                new Employee()
                {
                    ID = 30,
                    Name = "sama",
                    Salary = 4000
                },
                new Employee()
                {
                    ID = 40,
                    Name = "may",
                    Salary = 5000
                }
            };

            Array.Sort(employees);

            foreach (var emp in employees)
            {
                Console.WriteLine(emp);
            }


        }
    }
}
