using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DEMO.Built_in_interfaces
{
    internal class Employee:ICloneable, IComparable<Employee>
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public decimal Salary { get; set; }
        public Employee()
        {

        }
        public Employee(Employee employee)
        {
            ID = employee.ID;
            Name = employee.Name;
            Salary = employee.Salary;
        }
        public object Clone()
        {
            return new Employee() { ID = this.ID, Name = this.Name, Salary = this.Salary };
        }

        public override string ToString()
        {
            return $"id {ID} name {Name} salary {Salary:c}";
        }

        public int CompareTo(Employee? emp02)
        {
            if (Salary>emp02?.Salary)
            return 1;
            else if (Salary < emp02?.Salary)
                return -1;
            else
                return 0;
        }
    }
}
