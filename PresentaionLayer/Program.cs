using EntityLayer;
using BAL;
namespace PresentaionLayer
{
    internal class Program
    {
        static BAL.BAL bal = new BAL.BAL();
        static void Main(string[] args)
        {
            string ch = "y";
            while (ch == "y")
            {
                int choice = Menu();
                switch (choice)
                {
                    case 1:
                        {
                            Console.WriteLine("Enter name");
                            string name = Console.ReadLine();
                            Console.WriteLine("enter Address");
                            string address = Console.ReadLine();
                            Console.WriteLine("Enter Age");
                            int age = byte.Parse(Console.ReadLine());
                            Console.WriteLine("ENter dept");
                            string dept = Console.ReadLine();
                            Employee employee = new Employee()
                            {
                                Name = name,
                                Address = address,
                                Age = age,
                                Dept = dept
                            };
                            bal.AddEmployye(employee); break;
                        }
                    case 2:
                        {
                            Console.WriteLine("Enter id for which to edit record");
                            int id = byte.Parse(Console.ReadLine());
                            Console.WriteLine("enter new Address");
                            string address = Console.ReadLine();
                            Console.WriteLine("ENter new dept");
                            string dept = Console.ReadLine();
                            Employee employee = new Employee()
                            {
                                Id = id,
                                Address = address,

                                Dept = dept
                            };


                            bal.EditEmployee(id, employee); break;
                        }
                    case 3:
                        {
                            Console.WriteLine("Enter id for which to delete record");
                            int id = byte.Parse(Console.ReadLine());
                            bal.DeleteEmployee(id); break;
                        }
                    case 4:
                        {

                            Console.WriteLine("Enter id for which to search record");
                            int id = byte.Parse(Console.ReadLine());
                            Employee employee = bal.GetEmployeeById(id);
                            if (employee == null)
                                Console.WriteLine("No record with this ID");
                            else
                                Console.WriteLine(employee.Id + " " + employee.Name + " " + employee.Address + " " + employee.Dept + " " + employee.Age);

                            break;
                        }
                    case 5:
                        {
                            List<Employee> employees = bal.GetEmployees();
                            if (employees.Count == 0)
                                Console.WriteLine("There are no records");
                            else
                                foreach (Employee employee in employees)
                                {
                                    Console.WriteLine(employee.Id + " " + employee.Name + " " + employee.Address + " " + employee.Dept + " " + employee.Age);
                                }
                            break;
                        }
                    case 6:
                        int count = bal.GetEmployeesCount();
                        Console.WriteLine("Number of Employees are " + count); break;
                    default:
                        Console.WriteLine("invalid choice");
                        break;
                }
                Console.WriteLine("Repeat ?? ");
                ch = Console.ReadLine();
            }

            static int Menu()
            {
                Console.WriteLine("1. Add Records");
                Console.WriteLine("2. Edit Record");
                Console.WriteLine("3. Delete Record");
                Console.WriteLine("4. Search Record");
                Console.WriteLine("5. List of Records");
                Console.WriteLine("6. Show Count of Employees");
                Console.WriteLine("Enter your choice");
                return (byte.Parse(Console.ReadLine()));
            }
        }
    }
}
