using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public abstract class Employees:StaffMembers
    {
        public string SSN { get; set; }

        public Employees(int id, string name, string phone, string email, Departments departments,string ssn)
            :base(id,name,phone ,email,departments)
        {
            SSN = ssn;
        }

    }


}
