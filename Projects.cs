using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public class Projects
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public double CurrentCost { get; set; }
        public Employees Manager { get; set; }
        private List<Budgets> budgets = new List<Budgets>();

        public Projects(int id,string location,double currentcost, Employees manger)
        {
            Id = id;
            Location = location;
            CurrentCost = currentcost;
            Manager = manger;
        }
        public void AddBudget(Budgets budget) => budgets.Add(budget);

        public double TotalBudget() => budgets.Sum(b => b.Value);

        public void Print()
        {
            Console.WriteLine($"Project ID: {Id}, Location: {Location}, Cost: {CurrentCost}, Manager: {Manager.Name}");
            foreach (var b in budgets)
                Console.WriteLine($"   {b}");
        }

    }
}
