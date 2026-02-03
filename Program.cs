using PersonalProject_2026_C_.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace PersonalProject_2026_C_
{
    internal class Program
    {
        static List<Employee> employees = new List<Employee>();
        static FileHandler fileHandler = new FileHandler();

        enum Menu
        {
            Add_Employee = 1,
            Remove_Employee,
            Already_Employee,
            Exit 
        }

        [STAThread] 
        /* 
         * this means that this app uses ONE main thread, need it when using forms 
         * this will also help the form not break
         * 
         */
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false); //got this straight from google, ww3 schools, go google again tho 

            employees = fileHandler.ReadUsers();

            bool running = true;

            while (running)  
            {
                Console.WriteLine("============================== \n");
                Console.WriteLine(" ----- Welcome To AGym ----- \n");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Remove Employee");
                Console.WriteLine("3. Already Employee (Login)");
                Console.WriteLine("4. Exit");
                Console.WriteLine("\n==============================");
                Console.Write("Choice: ");


                if (int.TryParse(Console.ReadLine(), out int option) && option >= 1 && option <= 4) 
                //error handling, common way, easier imo. Can't remember how else. Make a note !!! Do not forget when you come back to this
                {   
                    switch ((Menu)option)
                {
                    case Menu.Add_Employee:
                            AddEmployees();
                        break;
                    case Menu.Remove_Employee:
                            RemoveEmployees();
                            break;
                        case Menu.Already_Employee:
                            Already_Employee();
                            break;
                        case Menu.Exit:
                            running = false;
                            Console.WriteLine("Goodbye!");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Option, Please try again");
                } 
            }
        }

        static void AddEmployees()
        {
            string name;
            bool move = true; 

            while (move)
            {
                Console.Write("Name : ");
                name = Console.ReadLine();
               // alternative : if (name.ToLower() == "exit") break 

                Console.Write("Password: ");
                string password = Console.ReadLine();

                employees.Add(new Employee(name, password));
                fileHandler.SaveUsers(employees);
                Console.WriteLine("Added.");

                Console.WriteLine("Do you wish to continue? Y/N");
                string answer = Console.ReadLine();
                if ( answer == "N" || answer == "n" ) // could have used break too, 
                {
                    move = false;
                    Console.Clear();
                }

            } 


        }

        static void RemoveEmployees() 
        {
            /*
             * plan : make the employees names in an array and remove that way 
             * 
             * alternative plan : I don't have one, must be an easier way tho
             */
            if (employees.Count == 0) { Console.WriteLine("No employees."); return; }
            for (int i = 0; i < employees.Count; i++)
                Console.WriteLine((i + 1) + ". " + employees[i].EmpName);

            Console.Write("Number to remove: ");
            int num = int.Parse(Console.ReadLine());

            employees.RemoveAt(num - 1);
            fileHandler.SaveUsers(employees);
            Console.WriteLine("Removed.");

            Console.WriteLine("Press enter to continue. ");

            Console.Clear();
        }

        static void Already_Employee()
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine() ?? "";


            foreach (var e in employees)
            {
                if (e.EmpName == name)
                {
                    Application.Run(new Login(name));
                    return;
                }
            }
            Console.WriteLine("Employee not found.");
        }
    }
}
