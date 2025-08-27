
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MySqlX.XDevAPI;
using System.Xml.Linq;

namespace tayyab
{
    public class Student
    {
        public string registrationnumber { get; set; }
        public string name { get; set; }
        public string department { get; set; }
        public string session { get; set; }
        public string address { get; set; }

    }
    public class studentMangement
    {
        public List<Student> students = new List<Student>();
        public void addStudent()
        {
            Student newStudent = new Student();
            //string query = $"INSERT INTO Student VALUES  ('{registrationnumber}', '{name}', '{department}', '{session}','{address}')";
            //DatabaseHelper.Instance.Update(query);
            Console.WriteLine("Enter Registration Number:");
            newStudent.registrationnumber = Console.ReadLine();

            Console.WriteLine("Enter Name:");
            newStudent.name = Console.ReadLine();

            Console.WriteLine("Enter Department:");
            newStudent.department = Console.ReadLine();

            Console.WriteLine("Enter Session:");
            newStudent.session = Console.ReadLine();

            Console.WriteLine("Enter Address:");
            newStudent.address = Console.ReadLine();

            students.Add(newStudent);
            Console.WriteLine("Student added successfully!");
        }
        public void deleteStudent()
        {
            //string query = $"DELETE FROM Student WHERE RegNo = '{registrationnumber}'";
            //DatabaseHelper.Instance.Update(query);
            Console.WriteLine("Enter registrationname of student : ");
            string regnum = Console.ReadLine();
            Student student = students.FirstOrDefault(s => s.registrationnumber == regnum);
            if (student != null)
            {
                students.Remove(student);
                Console.WriteLine("Student deleted successfully!");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }

        }

        public void EditStudent()
        {
            //string query = $"UPDATE Student SET Name = '{name}', WHERE RegNo = '{registrationnumber}'";
            //DatabaseHelper.Instance.Update(query);
            Console.WriteLine("Enter Registration Number of the student to edit:");
            string regNumber = Console.ReadLine();

            Student studentToEdit = students.FirstOrDefault(s => s.registrationnumber == regNumber);

            if (studentToEdit != null)
            {
                Console.WriteLine("Enter New Name :");
                string newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                    studentToEdit.name = newName;

                Console.WriteLine("Enter New Department :");
                string newDepartment = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newDepartment))
                    studentToEdit.department = newDepartment;

                Console.WriteLine("Enter New Session :");
                string newSession = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newSession))
                    studentToEdit.session = newSession;

                Console.WriteLine("Enter New Address (Leave empty to keep the current):");
                string newAddress = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newAddress))
                    studentToEdit.address = newAddress;

                Console.WriteLine("Student updated successfully!");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }
        }
        public void SearchStudent()
        {
            //string query = $"SELECT * FROM Student WHERE RegNo  = '{registrationnumber}'";
            //var reader = DatabaseHelper.Instance.getData(query);
            Console.WriteLine("Enter Registration Number of the student to search:");
            string regNumber = Console.ReadLine();

            Student studentToSearch = students.FirstOrDefault(s => s.registrationnumber == regNumber);

            if (studentToSearch != null)
            {
                Console.WriteLine("Student Found:");
                Console.WriteLine($"Registration Number: {studentToSearch.registrationnumber}");
                Console.WriteLine($"Name: {studentToSearch.name}");
                Console.WriteLine($"Department: {studentToSearch.department}");
                Console.WriteLine($"Session: {studentToSearch.session}");
                Console.WriteLine($"Address: {studentToSearch.address}");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }

        }
        public void ViewAllStudents()
        {
            //string query = "SELECT * FROM Student";
            //var reader = DatabaseHelper.Instance.getData(query);
            if (students.Count > 0)
            {
                Console.WriteLine("All Students:");
                foreach (var student in students)
                {
                    Console.WriteLine($"Registration Number: {student.registrationnumber}");
                    Console.WriteLine($"Name: {student.name}");
                    Console.WriteLine($"Department: {student.department}");
                    Console.WriteLine($"Session: {student.session}");
                    Console.WriteLine($"Address: {student.address}");
                }
            }
            else
            {
                Console.WriteLine("No students found!");
            }
        }

    }

    public class Course
    {
        public int id;
        public string name;
    }
    public class CourseManagement
    {
        public List<Course> course = new List<Course>();
        public void addCourse()
        {
            Course newcourse = new Course();
            Console.WriteLine("Enter new course id  : ");
            newcourse.id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter new course name : ");
            newcourse.name = Console.ReadLine();
            course.Add(newcourse);
            Console.WriteLine("Done");
        }
        public void deleteCourse()
        {
            Console.WriteLine("Enter course name : ");
            string oldname = Console.ReadLine();
            Console.WriteLine("Enter course id : ");
            int id = int.Parse(Console.ReadLine());
            Course remove = course.FirstOrDefault(c => c.id == id);
            course.Remove(remove);
            Console.WriteLine("Done");

        }
        public void EditCourse()
        {
            Console.WriteLine("Enter course id : ");
            int Id = int.Parse(Console.ReadLine());
            Course edit = course.FirstOrDefault(c => c.id == Id);
            Console.WriteLine("Enter New Course Name (Leave empty to keep current):");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
            {
                edit.name = newName;
                Console.WriteLine("Course updated successfully!");
            }
            else
            {
                Console.WriteLine("Course not found!");
            }

        }

        public void ViewAllCourses()
        {
            if (course.Count > 0)
            {
                Console.WriteLine("All Courses:");
                foreach (var course in course)
                {
                    Console.WriteLine($"ID: {course.id}, Name: {course.name}");
                }
            }
            else
            {
                Console.WriteLine("No courses available.");
            }
        }
    }
    public class Enrollment
    {
        public string studentregisnum;
        public int courseId;
    }
    public class registrationMethod
    {
        public List<Enrollment> enrollments = new List<Enrollment>();
        public void register()
        {
            Console.WriteLine("Enter Student registration number : ");
            string regis = Console.ReadLine();
            Console.WriteLine("Enter course id : ");
            int newid = int.Parse(Console.ReadLine());
            bool alreadyEnrolled = enrollments.Any(e => e.studentregisnum == regis && e.courseId == newid);

            if (alreadyEnrolled)
            {
                Console.WriteLine("The student is already registered for this course.");
            }
            else
            {
                enrollments.Add(new Enrollment { studentregisnum = regis, courseId = newid });
                Console.WriteLine("Student registered to course successfully!");
            }
        }
        public void UnregisterStudentFromCourse()
        {
            Console.WriteLine("Enter Student Registration Number:");
            string studentRegisNum = Console.ReadLine();

            Console.WriteLine("Enter Course ID:");
            int Id = int.Parse(Console.ReadLine());

            Enrollment enrollmentToRemove = enrollments.FirstOrDefault(e => e.studentregisnum == studentRegisNum && e.courseId == Id);

            if (enrollmentToRemove != null)
            {
                enrollments.Remove(enrollmentToRemove);
                Console.WriteLine("Student unregistered from course successfully!");
            }
            else
            {
                Console.WriteLine("No such registration found.");
            }
        }
        public void ViewAllRegistrations()
        {
            if (enrollments.Count > 0)
            {
                Console.WriteLine("All Registrations:");
                foreach (var enrollment in enrollments)
                {
                    Console.WriteLine($"Student Registration Number: {enrollment.studentregisnum}, Course ID: {enrollment.courseId}");
                }
            }
            else
            {
                Console.WriteLine("No registrations found.");
            }
        }
    }
    public class Attendence
    {
        public int courseid;
        public string studentregisnum;
        public string timeStamp;
        public string status;

    }
    public class AttendenceMangement
    {
        public List<Attendence> attences = new List<Attendence>();
        public void markAttendence()
        {
            Attendence newAttendance = new Attendence();
            Console.WriteLine("Enter Course ID:");
            newAttendance.courseid = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Student Registration Number:");
            newAttendance.studentregisnum = Console.ReadLine();

            Console.WriteLine("Enter Status (Present/Absent):");
            newAttendance.status = Console.ReadLine();

            newAttendance.timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            attences.Add(newAttendance);
            Console.WriteLine("Attendance marked successfully!");
        }
        public void EditAttendance()
        {
            Console.WriteLine("Enter Course ID:");
            int courseId = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Student Registration Number:");
            string studentRegisNum = Console.ReadLine();

            var record = attences.FirstOrDefault(a => a.courseid == courseId && a.studentregisnum == studentRegisNum);

            if (record != null)
            {
                Console.WriteLine($"Current Status: {record.status}");
                Console.WriteLine("Enter New Status (Present/Absent):");
                string newStatus = Console.ReadLine();

                record.status = newStatus;
                record.timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                Console.WriteLine("Attendance updated successfully!");
            }
            else
            {
                Console.WriteLine("No matching attendance record found.");
            }
        }
        public void ViewAttendanceByDate()
        {
            Console.WriteLine("Enter Date (yyyy-MM-dd):");
            string date = Console.ReadLine();

            var recordsByDate = attences.Where(a => a.timeStamp.StartsWith(date)).ToList();

            if (recordsByDate.Count > 0)
            {
                Console.WriteLine("Attendance Records:");
                foreach (var record in recordsByDate)
                {
                    Console.WriteLine($"Course ID: {record.courseid}, " +
                        $"Student: {record.studentregisnum}, " +
                        $"Status: {record.status}, " +
                        $"Timestamp: {record.timeStamp}");
                }
            }
            else
            {
                Console.WriteLine("No attendance records found for the given date.");
            }
        }
    }


}



