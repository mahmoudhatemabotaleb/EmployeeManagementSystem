using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public abstract class StaffMembers
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public Departments Departments { get; set; }

        public StaffMembers(int id, string name,string phone,string email , Departments departments)
        {
            Id = id;
            Name = name;
            Phone = phone;
            Email = email;
            Departments = departments;
        }
        public abstract double Pay();
        public abstract void Print();
    }
}
