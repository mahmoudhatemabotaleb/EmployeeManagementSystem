using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public class ExecutiveEmployees:Employees
    {
        public double Salary { get; set; }
        public double Bonus { get; set; }

        public ExecutiveEmployees(int id, string name, string phone, string email, Departments departments, string ssn, double salary, double bonus)
            : base(id, name, phone, email, departments, ssn)
        {
            Salary = salary;
            Bonus = bonus;
        }

        public override double Pay() => Salary + Bonus;

        public override void Print()
        {
            Console.WriteLine($"[Executive Employees] {Name}, Pay = {Pay()}");
        }
    }
}
