using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public class Departments
    {
        public int Id { get; set; }
        public string Name { get; set; }


        public Departments(int id , string name)
        {
            Id = id;
            Name = name;
        }
        public override string ToString()
        {
            return $"Departments ID :{Id},Name:{Name}";
        }
    }

}
