using System;
using System.Collections.Generic;

namespace Crud
{
    public class Teacher
    {
        public int Id { get; set; } // get sy hum retriev kr skty aur set sy value dy skty
        public string Name { get; set; } 
        public string Description { get; set; } 
        public int Salary { get; set; } 
    }

    //  manage a list of teachers
    public class TeacherManager
    {
        private List<Teacher> teachers = new List<Teacher>(); 

       
        public void AddTeacher(int id, string name, string description, int salary)
        {
            Teacher teacher = new Teacher
            {
                Id = id,
                Name = name,
                Description = description,
                Salary = salary
            };
            teachers.Add(teacher);
            Console.WriteLine("Teacher added successfully!");
        }

       
        public void ViewTeachers()
        {
            if (teachers.Count == 0)
            {
                Console.WriteLine("No teachers found.");
                return;
            }

            Console.WriteLine("\nTeacher Records:");
            foreach (var teacher in teachers)
            {
                Console.WriteLine($"ID: {teacher.Id}, Name: {teacher.Name}, Description: {teacher.Description}, Salary: {teacher.Salary}");
            }
        }


        public void UpdateTeacher(int id, string name, string description, int salary)
        {
            Teacher teacher = teachers.Find(t => t.Id == id);

            if (teacher != null)
            {
                teacher.Name = name;
                teacher.Description = description;
                teacher.Salary = salary;
                Console.WriteLine("Teacher updated successfully!");
            }
            else
            {
                Console.WriteLine("Teacher not found.");
            }
        }

       
        public void DeleteTeacher(int id)
        {
            Teacher teacher = teachers.Find(t => t.Id == id);

            if (teacher != null)
            {
                teachers.Remove(teacher);
                Console.WriteLine("Teacher deleted successfully!");
            }
            else
            {
                Console.WriteLine("Teacher not found.");
            }
        }
    }
}