namespace Employee_Management_System
{
    public class Program
    {
        static void Main(string[] args)
        {
            Departments dept1 = new Departments(1, "IT");
            Staffs staff = new Staffs();

            
            staff.Add(new SalaryEmployees(101, "Mahmoud", "010", "Mahmoud@mail.com", dept1, "SSN123", 5000));
            staff.Add(new HourlyEmployees(102, "Mona", "011", "mona@mail.com", dept1, "SSN124", 50, 160));
            staff.Add(new ExecutiveEmployees(103, "Omar", "012", "Omar@mail.com", dept1, "SSN125", 8000, 2000));
            staff.Add(new Volunteers(201, "Sara", "013", "sara@mail.com", dept1, 1000));

            Console.WriteLine("=== All Members ===");
            staff.ShowAll();

            Console.WriteLine("\nTotal Payroll = " + staff.CallPayroll());
        }
    }
}
