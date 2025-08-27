using Crud;
using System;

class Program
{
    static void Main(string[] args)
    {
        TeacherManager manager = new TeacherManager();

        while (true)
        {
            Console.WriteLine("\nTeacher Management System:");
            Console.WriteLine("1. Add a New Teacher");
            Console.WriteLine("2. View All Teachers");
            Console.WriteLine("3. Update a Teacher");
            Console.WriteLine("4. Delete a Teacher");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Teacher ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Enter Teacher Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter Teacher Description: ");
                    string description = Console.ReadLine();

                    Console.Write("Enter Teacher Salary: ");
                    int salary = int.Parse(Console.ReadLine());

                    manager.AddTeacher(id, name, description, salary);
                    break;

                case 2:
                    manager.ViewTeachers();
                    break;

                case 3:
                    Console.Write("Enter Teacher ID to Update: ");
                    id = int.Parse(Console.ReadLine());

                    Console.Write("Enter New Name: ");
                    name = Console.ReadLine();

                    Console.Write("Enter New Description: ");
                    description = Console.ReadLine();

                    Console.Write("Enter New Salary: ");
                    salary = int.Parse(Console.ReadLine());

                    manager.UpdateTeacher(id, name, description, salary);
                    break;

                case 4:
                    Console.Write("Enter Teacher ID to Delete: ");
                    id = int.Parse(Console.ReadLine());
                    manager.DeleteTeacher(id);
                    break;

                case 5:
                    Console.WriteLine("Exiting the program...");
                    return;

                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }
        }
    }
}
