using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public class HourlyEmployees:Employees
    {
        public double Rate { get; set; }
        public int Hours { get; set; }

        public HourlyEmployees(int id, string name, string phone, string email, Departments departments, string ssn,double rate,int hours)
            :base(id,name, phone, email, departments,ssn)
        {
            Rate = rate;    
            Hours = hours;
        }
        public override double Pay() => Rate*Hours;
        public override void Print()
        {
            Console.WriteLine($"[Hourly Employees]{Name},pay={Pay()}");
        }


    }
}
