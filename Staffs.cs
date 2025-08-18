using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public class Staffs
    {
        private List<StaffMembers> members= new List<StaffMembers>();

        public int Count => members.Count;

        public void Add(StaffMembers member)=>members.Add(member);

        public void Delete(int id)=>members.RemoveAll(x=>x.Id==id);
        
        public StaffMembers Search(int id)=> members.FirstOrDefault(x => x.Id == id);

        public void ShowAll()
        {
            foreach (var member in members)
                member.Print();
        }
        public double CallPayroll() => members.Sum(m => m.Pay());
    }
}
