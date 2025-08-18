using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public class CommissionEmployees:Employees
    {
        public double Target { get; set; }

        public CommissionEmployees(int id, string name, string phone, string email, Departments departments, string ssn,double target)
            :base(id, name, phone, email, departments, ssn)
        {
            Target = target;
        }
        public override double Pay() => Target * 0.05;

        public override void Print()
        {
            Console.WriteLine($"[Commission Employee] {Name}, Pay = {Pay()}");
        }


    }
}
