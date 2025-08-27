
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
            Console.WriteLine("Enter Registration Number:");
            string registrationnumber = Console.ReadLine();

            Console.WriteLine("Enter Name:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter Department:");
            string department = Console.ReadLine();

            Console.WriteLine("Enter Session:");
            string session = Console.ReadLine();

            Console.WriteLine("Enter Address:");
            string address = Console.ReadLine();

            
            string query = $"INSERT INTO Student (registrationnumber, name, department, session, address) " +
                           $"VALUES ('{registrationnumber}', '{name}', '{department}', '{session}', '{address}')";

           
            int result = DatabaseHelper.Instance.Update(query);

            if (result > 0)
            {
                Console.WriteLine("Student added successfully!");
            }
            else
            {
                Console.WriteLine("Failed to add student.");
            }
        }

        public void deleteStudent()
        {
            Console.WriteLine("Enter Registration Number of student to delete:");
            string regnum = Console.ReadLine();

            
            string query = $"DELETE FROM Student WHERE registrationnumber = '{regnum}'";

            
            int result = DatabaseHelper.Instance.Update(query);

            if (result > 0)
            {
                Console.WriteLine("Student deleted successfully!");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }
        }


        public void EditStudent()
        {
            Console.WriteLine("Enter Registration Number of the student to edit:");
            string regNumber = Console.ReadLine();

            // SQL Query to fetch student by registration number
            string query = $"SELECT * FROM Student WHERE registrationnumber = '{regNumber}'";
            var reader = DatabaseHelper.Instance.getData(query);

            if (reader.Read())
            {
                // Student found, now ask for new details
                Console.WriteLine("Enter New Name :");
                string newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                {
                    // Update Name if provided
                    string updateQuery = $"UPDATE Student SET name = '{newName}' WHERE registrationnumber = '{regNumber}'";
                    DatabaseHelper.Instance.Update(updateQuery);
                }

                Console.WriteLine("Enter New Department :");
                string newDepartment = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newDepartment))
                {
                    // Update Department if provided
                    string updateQuery = $"UPDATE Student SET department = '{newDepartment}' WHERE registrationnumber = '{regNumber}'";
                    DatabaseHelper.Instance.Update(updateQuery);
                }

                Console.WriteLine("Enter New Session :");
                string newSession = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newSession))
                {
                    // Update Session if provided
                    string updateQuery = $"UPDATE Student SET session = '{newSession}' WHERE registrationnumber = '{regNumber}'";
                    DatabaseHelper.Instance.Update(updateQuery);
                }

                Console.WriteLine("Enter New Address (Leave empty to keep the current):");
                string newAddress = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newAddress))
                {
                    // Update Address if provided
                    string updateQuery = $"UPDATE Student SET address = '{newAddress}' WHERE registrationnumber = '{regNumber}'";
                    DatabaseHelper.Instance.Update(updateQuery);
                }

                Console.WriteLine("Student updated successfully!");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }

            reader.Close();
        }

        public void ViewAllStudents()
        {
            // SQL Select query to view all students
            string query = "SELECT * FROM Student";

            // Execute the query using DatabaseHelper
            var reader = DatabaseHelper.Instance.getData(query);

            while (reader.Read())
            {
                Console.WriteLine($"RegNum: {reader["registrationnumber"]}, Name: {reader["name"]}, Department: {reader["department"]}, Session: {reader["session"]}, Address: {reader["address"]}");
            }
            reader.Close();
        }
        public void SearchStudent()
        {
            Console.WriteLine("Enter Registration Number of the student to search:");
            string regNumber = Console.ReadLine();

            // SQL query to search for the student by registration number
            string query = $"SELECT registrationnumber, name, department, session, address FROM Student WHERE registrationnumber = '{regNumber}'";

            var reader = DatabaseHelper.Instance.getData(query);

            if (reader.Read())
            {
                // Fetch student details from the database
                string registrationNumber = reader.GetString(0);
                string name = reader.GetString(1);
                string department = reader.GetString(2);
                string session = reader.GetString(3);
                string address = reader.GetString(4);

                // Display the student details
                Console.WriteLine("Student Found:");
                Console.WriteLine($"Registration Number: {registrationNumber}");
                Console.WriteLine($"Name: {name}");
                Console.WriteLine($"Department: {department}");
                Console.WriteLine($"Session: {session}");
                Console.WriteLine($"Address: {address}");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }

            reader.Close();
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
            Console.WriteLine("Enter new course id : ");
            int courseId = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter new course name : ");
            string courseName = Console.ReadLine();

            // SQL Query to insert a new course into the database
            string query = $"INSERT INTO Course (id, name) VALUES ({courseId}, '{courseName}')";

            // Execute the query to insert the course
            int result = DatabaseHelper.Instance.Update(query);

            if (result > 0)
            {
                Console.WriteLine("Course added successfully!");
            }
            else
            {
                Console.WriteLine("Failed to add course.");
            }
        }

        public void deleteCourse()
        {
            Console.WriteLine("Enter course id : ");
            int courseId = int.Parse(Console.ReadLine());

            // SQL Query to delete the course from the database
            string query = $"DELETE FROM Course WHERE id = {courseId}";

            // Execute the query to delete the course
            int result = DatabaseHelper.Instance.Update(query);

            if (result > 0)
            {
                Console.WriteLine("Course deleted successfully!");
            }
            else
            {
                Console.WriteLine("Course not found!");
            }
        }

        public void EditCourse()
        {
            Console.WriteLine("Enter course id : ");
            int courseId = int.Parse(Console.ReadLine());

            // SQL Query to fetch course by id
            string query = $"SELECT * FROM Course WHERE id = {courseId}";
            var reader = DatabaseHelper.Instance.getData(query);

            if (reader.Read())
            {
                // Course found, now update its name
                Console.WriteLine("Enter New Course Name (Leave empty to keep current):");
                string newName = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(newName))
                {
                    // Update the course name if provided
                    string updateQuery = $"UPDATE Course SET name = '{newName}' WHERE id = {courseId}";
                    DatabaseHelper.Instance.Update(updateQuery);
                    Console.WriteLine("Course updated successfully!");
                }
                else
                {
                    Console.WriteLine("Course not updated (no new name provided).");
                }
            }
            else
            {
                Console.WriteLine("Course not found!");
            }

            reader.Close();
        }

        public void ViewAllCourses()
        {
            // SQL Query to fetch all courses
            string query = "SELECT * FROM Course";
            var reader = DatabaseHelper.Instance.getData(query);

            if (reader.HasRows)
            {
                Console.WriteLine("All Courses:");
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["id"]}, Name: {reader["name"]}");
                }
            }
            else
            {
                Console.WriteLine("No courses available.");
            }

            reader.Close();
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

            // Check if the student is already enrolled in the course
            string checkQuery = $"SELECT COUNT(*) FROM Enrollment WHERE studentregisnum = '{regis}' AND courseId = {newid}";
            var reader = DatabaseHelper.Instance.getData(checkQuery);
            reader.Read();
            int count = reader.GetInt32(0);
            reader.Close();

            if (count > 0)
            {
                Console.WriteLine("The student is already registered for this course.");
            }
            else
            {
                // Register the student in the course
                string insertQuery = $"INSERT INTO Enrollment (studentregisnum, courseId) VALUES ('{regis}', {newid})";
                int result = DatabaseHelper.Instance.Update(insertQuery);

                if (result > 0)
                {
                    Console.WriteLine("Student registered to course successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to register student.");
                }
            }
        }

        public void UnregisterStudentFromCourse()
        {
            Console.WriteLine("Enter Student Registration Number:");
            string studentRegisNum = Console.ReadLine();

            Console.WriteLine("Enter Course ID:");
            int Id = int.Parse(Console.ReadLine());

            // Check if the student is enrolled in the course
            string checkQuery = $"SELECT COUNT(*) FROM Enrollment WHERE studentregisnum = '{studentRegisNum}' AND courseId = {Id}";
            var reader = DatabaseHelper.Instance.getData(checkQuery);
            reader.Read();
            int count = reader.GetInt32(0);
            reader.Close();

            if (count > 0)
            {
                // Unregister the student from the course
                string deleteQuery = $"DELETE FROM Enrollment WHERE studentregisnum = '{studentRegisNum}' AND courseId = {Id}";
                int result = DatabaseHelper.Instance.Update(deleteQuery);

                if (result > 0)
                {
                    Console.WriteLine("Student unregistered from course successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to unregister student.");
                }
            }
            else
            {
                Console.WriteLine("No such registration found.");
            }
        }

        public void ViewAllRegistrations()
        {
            // SQL query to fetch all enrollments
            string query = "SELECT studentregisnum, courseId FROM Enrollment";
            var reader = DatabaseHelper.Instance.getData(query);

            if (reader.HasRows)
            {
                Console.WriteLine("All Registrations:");
                while (reader.Read())
                {
                    Console.WriteLine($"Student Registration Number: {reader["studentregisnum"]}, Course ID: {reader["courseId"]}");
                }
            }
            else
            {
                Console.WriteLine("No registrations found.");
            }

            reader.Close();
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
            Console.WriteLine("Enter Course ID:");
            int courseId = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Student Registration Number:");
            string studentRegisNum = Console.ReadLine();

            Console.WriteLine("Enter Status (Present/Absent):");
            string status = Console.ReadLine();

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Insert the attendance record into the database
            string query = $"INSERT INTO Attendence (courseid, studentregisnum, status, timestamp) " +
                           $"VALUES ({courseId}, '{studentRegisNum}', '{status}', '{timestamp}')";

            int result = DatabaseHelper.Instance.Update(query);

            if (result > 0)
            {
                Console.WriteLine("Attendance marked successfully!");
            }
            else
            {
                Console.WriteLine("Failed to mark attendance.");
            }
        }

        public void EditAttendance()
        {
            Console.WriteLine("Enter Course ID:");
            int courseId = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Student Registration Number:");
            string studentRegisNum = Console.ReadLine();

            // Check if the attendance record exists
            string checkQuery = $"SELECT COUNT(*) FROM Attendence WHERE courseid = {courseId} AND studentregisnum = '{studentRegisNum}'";
            var reader = DatabaseHelper.Instance.getData(checkQuery);
            reader.Read();
            int count = reader.GetInt32(0);
            reader.Close();

            if (count > 0)
            {
                // Retrieve the current status from the database
                string getStatusQuery = $"SELECT status FROM Attendence WHERE courseid = {courseId} AND studentregisnum = '{studentRegisNum}'";
                var statusReader = DatabaseHelper.Instance.getData(getStatusQuery);

                string currentStatus = "";
                if (statusReader.Read())
                {
                    currentStatus = statusReader.GetString(0); // Assuming "status" column is of type string
                }
                statusReader.Close();

                // Display the current status
                Console.WriteLine($"Current Status: {currentStatus}");
                Console.WriteLine("Enter New Status (Present/Absent):");
                string newStatus = Console.ReadLine();

                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Update the attendance record
                string updateQuery = $"UPDATE Attendence SET status = '{newStatus}', timestamp = '{timestamp}' " +
                                     $"WHERE courseid = {courseId} AND studentregisnum = '{studentRegisNum}'";

                int result = DatabaseHelper.Instance.Update(updateQuery);

                if (result > 0)
                {
                    Console.WriteLine("Attendance updated successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to update attendance.");
                }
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

            // Query to get attendance records for the given date
            string query = $"SELECT courseid, studentregisnum, status, timestamp FROM Attendence " +
                           $"WHERE timestamp LIKE '{date}%'";

            var reader = DatabaseHelper.Instance.getData(query);

            if (reader.HasRows)
            {
                Console.WriteLine("Attendance Records:");
                while (reader.Read())
                {
                    Console.WriteLine($"Course ID: {reader["courseid"]}, " +
                                      $"Student: {reader["studentregisnum"]}, " +
                                      $"Status: {reader["status"]}, " +
                                      $"Timestamp: {reader["timestamp"]}");
                }
            }
            else
            {
                Console.WriteLine("No attendance records found for the given date.");
            }

            reader.Close();
        }


    }


}




