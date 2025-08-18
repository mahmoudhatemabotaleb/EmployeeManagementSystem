using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    public class Budgets
    {
        public int Id { get; set; }
        public double Value { get; private set; }

        public Budgets(int id,double value)
        {
            Id  = id;       
            Value = value;
        }
        public void IncreaseBudgets(double amount) => Value += amount;

        public override string ToString() => $"Budget ID: {Id}, Value: {Value}";
    }
}
