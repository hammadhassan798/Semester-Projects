using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tayyab
{
    internal class Program
    {
        public void menu()
        {
            Console.WriteLine("====Main Menu =====");
            Console.WriteLine("1.Student Management ");
            Console.WriteLine("2.Registration management");
            Console.WriteLine("3.Attendence Management ");
            Console.WriteLine("4.Exit");
            Console.WriteLine("Select option between (1-4)");

        }
        public void StudentMenu()
        {
            Console.WriteLine("1.Add Student  ");
            Console.WriteLine("2.Delete student ");
            Console.WriteLine("3.Edit Student ");
            Console.WriteLine("4.Search Sudent");
            Console.WriteLine("5.View all student ");
            Console.WriteLine("6.Back to main menu ");
            Console.WriteLine("Select option between (1-6)");
        }
        public void CourseMenu()
        {
            Console.WriteLine("1.Add Course  ");
            Console.WriteLine("2.Delete course");
            Console.WriteLine("3.Edit course ");
            Console.WriteLine("4.View all course ");
            Console.WriteLine("5.Back to main menu ");
            Console.WriteLine("Select option between (1-5)");
        }
        public void RegistrationMenu()
        {
            Console.WriteLine("1.Register Student to course  ");
            Console.WriteLine("2.Unregister student form course ");

            Console.WriteLine("3.View all registrations  ");
            Console.WriteLine("4.Back to main menu ");
            Console.WriteLine("Select option between (1-4)");
        }
        public void AttendenceMenu()
        {
            Console.WriteLine("1.MArk attendence ");
            Console.WriteLine("2.Edit Attendence ");
            Console.WriteLine("3.View attendence by date ");
            Console.WriteLine("4.Back to main menu ");
            Console.WriteLine("Select option between (1-4)");
        }
        static void Main(string[] args)
        {
            Program program = new Program();
            studentMangement studentManagement = new studentMangement();
            CourseManagement courseManagement = new CourseManagement();
            registrationMethod registrationManagement = new registrationMethod();
            AttendenceMangement attendanceManagement = new AttendenceMangement();

            bool exit = false;

            while (!exit)
            {
                program.menu();
                string mainChoice = Console.ReadLine();

                switch (mainChoice)
                {
                    case "1":
                        
                        bool studentExit = false;
                        while (!studentExit)
                        {
                            program.StudentMenu();
                            string studentChoice = Console.ReadLine();

                            switch (studentChoice)
                            {
                                case "1":
                                    studentManagement.addStudent();
                                    break;
                                case "2":
                                    studentManagement.deleteStudent();
                                    break;
                                case "3":
                                    studentManagement.EditStudent();
                                    break;
                                case "4":
                                    studentManagement.SearchStudent();
                                    break;
                                case "5":
                                    studentManagement.ViewAllStudents();
                                    break;
                                case "6":
                                    studentExit = true;
                                    break;
                                default:
                                    Console.WriteLine("Invalid option, please try again.");
                                    break;
                            }
                        }
                        break;

                    case "2":
                        
                        bool courseExit = false;
                        while (!courseExit)
                        {
                            program.CourseMenu();
                            string courseChoice = Console.ReadLine();

                            switch (courseChoice)
                            {
                                case "1":
                                    courseManagement.addCourse();
                                    break;
                                case "2":
                                    courseManagement.deleteCourse();
                                    break;
                                case "3":
                                    courseManagement.EditCourse();
                                    break;
                                case "4":
                                    courseManagement.ViewAllCourses();
                                    break;
                                case "5":
                                    courseExit = true;
                                    break;
                                default:
                                    Console.WriteLine("Invalid option, please try again.");
                                    break;
                            }
                        }
                        break;

                    case "3":
                        
                        Console.WriteLine("1. Registration Management");
                        Console.WriteLine("2. Attendance Management");
                        Console.WriteLine("3. Back to Main Menu");
                        string subChoice = Console.ReadLine();

                        if (subChoice == "1")
                        {
                            bool registrationExit = false;
                            while (!registrationExit)
                            {
                                program.RegistrationMenu();
                                string registrationChoice = Console.ReadLine();

                                switch (registrationChoice)
                                {
                                    case "1":
                                        registrationManagement.register();
                                        break;
                                    case "2":
                                        registrationManagement.UnregisterStudentFromCourse();
                                        break;
                                    case "3":
                                        registrationManagement.ViewAllRegistrations();
                                        break;
                                    case "4":
                                        registrationExit = true;
                                        break;
                                    default:
                                        Console.WriteLine("Invalid option, please try again.");
                                        break;
                                }
                            }
                        }
                        else if (subChoice == "2")
                        {
                            bool attendanceExit = false;
                            while (!attendanceExit)
                            {
                                program.AttendenceMenu();
                                string attendanceChoice = Console.ReadLine();

                                switch (attendanceChoice)
                                {
                                    case "1":
                                        attendanceManagement.markAttendence();
                                        break;
                                    case "2":
                                        attendanceManagement.EditAttendance();
                                        break;
                                    case "3":
                                        attendanceManagement.ViewAttendanceByDate();
                                        break;
                                    case "4":
                                        attendanceExit = true;
                                        break;
                                    default:
                                        Console.WriteLine("Invalid option, please try again.");
                                        break;
                                }
                            }
                        }
                        else if (subChoice == "3")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid option, please try again.");
                        }
                        break;

                    case "4":
                        
                        exit = true;
                        Console.WriteLine("Exiting the application. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option, please try again.");
                        break;
                }
            }
        }

    }
}   

