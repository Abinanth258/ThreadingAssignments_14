using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleAppEmployeeRepository.Model
{
    public class EmployeeRepository
    {
        private readonly string filePath = "employees.json";
        private readonly object lockObj = new object(); 
        // For thread safety
        private List<Employee> employees = new List<Employee>();

        public EmployeeRepository()
        {
            LoadFromFile(); 
            // Load employees at startup
        }

        // Load employees
        // 

        private void LoadFromFile()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    employees = JsonSerializer.Deserialize<List<Employee>>(json);
                }
            }
            catch
            {
                Console.WriteLine("Error loading file!");
            }
        }

        // Save employees to JSON file
        private void SaveToFile()
        {
            try
            {
                string json = JsonSerializer.Serialize(employees, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, json);
            }
            catch
            {
                Console.WriteLine("Error saving file!");
            }
        }

        // Add employee (Thread-safe)
        public void AddEmployee(Employee emp)
        {
            lock (lockObj)
            {
                Thread.Sleep(500); 
                // Simulate processing
                employees.Add(emp);
                SaveToFile();
                Console.WriteLine("Employee Added!");
            }
        }

        // Edit employee age
        public void EditEmployee(string name, int newAge)
        {
            lock (lockObj)
            {
                Thread.Sleep(500);
                var emp = employees.Find(e => e.Name == name);
                if (emp != null)
                {
                    emp.Age = newAge;
                    SaveToFile();
                    Console.WriteLine("Employee Updated!");
                }
                else
                {
                    Console.WriteLine("Employee Not Found!");
                }
            }
        }

        // List all employees
        public void ListEmployees()
        {
            lock (lockObj)
            {
                Thread.Sleep(500);
                Console.WriteLine("\n--- Employee List ---");
                foreach (var e in employees)
                    Console.WriteLine($"{e.Name} | {e.Age} | {e.City}");
            }
        }

        // Search by name or age
        public void Search(string name, int? age)
        {
            lock (lockObj)
            {
                Thread.Sleep(500);
                var result = employees.FindAll(e =>
                    (name != null && e.Name.Contains(name)) ||
                    (age != null && e.Age == age));

                Console.WriteLine("\n--- Search Result ---");
                foreach (var e in result)
                    Console.WriteLine($"{e.Name} | {e.Age} | {e.City}");
            }
        }
    }
}