using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public class Volunteers:StaffMembers
    {
        public double Value { get; set; }
        public Volunteers(int id, string name, string phone, string email, Departments departments,double value)
            :base(id,name,phone,email,departments)
        {
            Value = value;
        }
        public override double Pay() => Value;

        public override void Print()
        {
            Console.WriteLine($"[Volunteers] {Name}, Value = {Value}");
        }

    }
}
