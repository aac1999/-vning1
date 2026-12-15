using System;
using System.Collections.Generic;
using System.Text;


namespace Övning1
{
    public class Registry
    {
        private List<Employee> employees = new List<Employee>();

        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }

        public void ShowEmployees()
        {
            foreach (Employee employee in employees)
            {
                Console.WriteLine("\nName: " + employee.Name);
                Console.WriteLine("Salary: " + employee.Salary + " kr");
                Console.WriteLine("------------------");
            }
        }
    }
}
