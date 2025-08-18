using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public class SalaryEmployees:Employees
    {
        public double Salary {  get; set; }

        public SalaryEmployees(int id, string name, string phone, string email, Departments departments, string ssn,double salary)
            :base(id, name, phone, email, departments, ssn)
        {
            Salary = salary;
        }
        public override double Pay()=> Salary;
        public override void Print()
        {
            Console.WriteLine($"[SalaryEmployees]{Name},pay={Pay()}");
        }
    }
}
