using ConsoleAppEmployeeRepository.Model;

namespace ConsoleAppEmployeeRepository
{
    internal class Program
    {
        static EmployeeRepository repo = new EmployeeRepository();

        static void Main()
        {
            while (true)
            {
                Console.WriteLine(" Employee Management");
                Console.WriteLine("1.Add Employee");
                Console.WriteLine("2.Edit Employee Age");
                Console.WriteLine("3.List Employees");
                Console.WriteLine("4 Search Employee");
                Console.WriteLine("5 Exit");
                Console.Write("Enter choice: ");

                //getting the choice fom the user
                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid Input!");
                    continue;
                }

                if (choice == 1)//if choicis 1
                {
                    //get user information
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Age: ");
                    int age = int.Parse(Console.ReadLine());
                    Console.Write("City: ");
                    string city = Console.ReadLine();
                    //using thread add employes
                    Thread t = new Thread(() =>
                        repo.AddEmployee(new Employee { Name = name, Age = age, City = city }));
                    t.Start();
                    t.Join();
                }

                else if (choice == 2)//choice 2 to edit data
                {
                    Console.Write("Enter Name: ");
                    string name = Console.ReadLine();
                    Console.Write("New Age: ");
                    int age = int.Parse(Console.ReadLine());
                    //edit the given changes 
                    Thread t = new Thread(() => repo.EditEmployee(name, age));
                    t.Start();
                    t.Join();
                }

                else if (choice == 3)
                {//print the listemploee
                    Thread t = new Thread(repo.ListEmployees);
                    t.Start();
                    t.Join();
                }

                else if (choice == 4)
                {
                    Console.Write("Search Name : ");
                    string name = Console.ReadLine();
                    Console.Write("Search Age : ");
                    string ageInput = Console.ReadLine();
                    //if it is null it doesnt chang anything
                    int? age = null;
                    if (int.TryParse(ageInput, out int a)) age = a;
                    //search the employee using the nae and age
                    Thread t = new Thread(() => repo.Search(string.IsNullOrEmpty(name) ? null : name, age));
                    t.Start();
                    t.Join();
                }

                else if (choice == 5)
                {
                    break;
                }

            }

            Console.ReadKey();
        }
    }
}