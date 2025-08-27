#include <iostream>
#include <iomanip>
#include <cctype>
#include <limits>
#include <cstdlib>
#include <fstream>
using namespace std;

// global declarations
const int maxColumns = 2;
const int maxRows = 100;
string adminId = "Zulfiqar";
string adminPassword = "Zulfiqar12";
string courses[maxRows] = {"programming fundamentals", "aict", "calculus", "discreate math "};
string studentNames[maxRows][maxColumns];      // name and pasword
string studentAttendence[maxRows][maxColumns]; // student name and attendence
string studentGrade[maxRows][maxColumns];      // student name and grade
string teacherNames[maxRows][maxColumns];      // teacher name and password
string role[maxRows];
string teacherSalary[maxRows][maxColumns]; // subject
int studentMarks[100][100];

void storeData();
void loadData();
// functions prototypes of students

int calculateTotalMarks(int numStudents, int numCourses);
string enterStudentMarks();
string viewMarksStudent();
string studentgrade(int calulateTotalMarks);
string singupStudent();
int studentMainScreen();
int studentMainMenu();
bool isStudent();
string studentChangePassword(string, string);
bool nameValidation(string name);
bool isAlphabet(const string &input);

void printGrade();
void printStudent();
string enterStudent();
string displayStudentAttendence();
int displayStudentMarks();
int signupMenu();
int signinScreen();
int signinfunction();
string signupScreen();

// function prototypes of admin

int adminMainMenu();
int adminMainScreen();
bool isAdmin();
void printAdminScreen();
string enterSalary();
string adminChangeCourses();

// function prototypes of teachers

int signUpTeacher();
int teacherMainMenu();
int teacherMainScreen();
bool isTeacher();
void printTeacher();
string enterTeacher();
string updateTeacherIdendity();
string veiwSalary();

// maininterface

int mainMenu();
void printhead();
void pauseScreen();

int getValidInput(int main, int max, const string &prompt);

// prototypes for student scholarships

int printScholarMainMenu();
int printScholarMainScreen();
void printScholarShip();
string printDeleteMessage();
string printAttendenceMessage();
string printNotFound();
string printSubjectNotFound();
// main function

int main()
{

    system("cls");

    system("Color 70");
    printhead();
    cout << "Be aware entering any other option will cause a wrong output " << endl;
    cout << "_______________________________________________________________" << endl;
    loadData();
    int start;
    while (true)
    {
        start = signupMenu();
        if (start == 1)
        {
            system("cls");
            string signup = signupScreen();
            cout << signup << endl;
        }
        else if (start == 2)
        {
            system("cls");
            int sigin = signinScreen();
            cout << sigin << endl;

            // cout << endl;
            // signinfunction();
        }
        else if (start == 3)
        {
            break;
        }
        else
        {
            cout << "Invalid input : " << start << endl;
        }
    }
    storeData();
    return 0;
}

void storeData()
{
    ofstream studentFile, attendenceFile, gradeFile, teacherFile, salaryFile,studentPassword,teacherPassword,studentAttendenceName,gradeFileName,salaryFileName;
    studentFile.open("studentData.txt", ios::out);
    if (!studentFile.is_open())
    {
        cout << "Error : files are not open for write data ." << endl;
    }
    else
    {
        for (int i = 0; studentNames[i][0] != "\0"; i++)
        {
            studentFile << studentNames[i][0]  << endl;
        }
        studentFile.close();
    }

     studentPassword.open("studentPassword.txt", ios::out);
    if (!studentPassword.is_open())
    {
        cout << "Error : files are not open for write data ." << endl;
    }
    else
    {
        for (int i = 0; studentNames[i][1] != "\0"; i++)
        {
            studentPassword << studentNames[i][1]  << endl;
        }
        studentPassword.close();
    }


    attendenceFile.open("studentAttendence.txt", ios::out);
    if (!attendenceFile.is_open())
    {
        cout << "Error : files are not open for write data ." << endl;
    }
    else
    {
        for (int i = 0; studentAttendence[i][1] != "\0"; i++)
        {
            attendenceFile << studentAttendence[i][1] << endl;
        }
        attendenceFile.close();
    }


    studentAttendenceName.open("studentAttendenceName.txt", ios::out);
    if (!studentAttendenceName.is_open())
    {
        cout << "Error : files are not open for write data ." << endl;
    }
    else
    {
        for (int i = 0; studentAttendence[i][0] != "\0"; i++)
        {
            studentAttendenceName<< studentAttendence[i][0] << endl;
        }
        studentAttendenceName.close();
    }




    gradeFile.open("studentGrade.txt", ios::out);
    if (!gradeFile.is_open())
    {
        cout << "Error : files are not open for write data ." << endl;
    }
    else
    {
        for (int i = 0; studentGrade[i][1] != "\0"; i++)
        {
            gradeFile << studentGrade[i][1] << endl;
        }
        gradeFile.close();
    }

     gradeFileName.open("studentGradeName.txt", ios::out);
    if (!gradeFileName.is_open())
    {
        cout << "Error : files are not open for write data ." << endl;
    }
    else
    {
        for (int i = 0; studentGrade[i][0] != "\0"; i++)
        {
            gradeFileName << studentGrade[i][0] << endl;
        }
        gradeFileName.close();
    }

    teacherFile.open("teacherDataName.txt", ios::out);
    if (!teacherFile.is_open())
    {
        cout << "Error : files are not open for write data ." << endl;
    }
    else
    {
        for (int i = 0; teacherNames[i][0] != "\0"; i++)
        {
            teacherFile << teacherNames[i][0] << endl;
        }
        teacherFile.close();
    }

     teacherPassword.open("teacherPassword.txt", ios::out);
    if (!teacherPassword.is_open())
    {
        cout << "Error : files are not open for write data ." << endl;
    }
    else
    {
        for (int i = 0; teacherNames[i][1] != "\0"; i++)
        {
            teacherPassword << teacherNames[i][1] << endl;
        }
        teacherPassword.close();
    }




    salaryFile.open("teacherSalary.txt", ios::out);
    if (!salaryFile.is_open())
    {
        cout << "Error : files are not open for write data ." << endl;
    }
    else
    {
        for (int i = 0; teacherSalary[i][1] != "\0"; i++)
        {
            salaryFile << teacherSalary[i][1] << "," << teacherSalary[i][1] << endl;
        }
        salaryFile.close();
    }


 salaryFileName.open("teacherSalaryName.txt", ios::out);
    if (!salaryFileName.is_open())
    {
        cout << "Error : files are not open for write data ." << endl;
    }
    else
    {
        for (int i = 0; teacherSalary[i][0] != "\0"; i++)
        {
            salaryFileName << teacherSalary[i][0]<< endl;
        }
        salaryFileName.close();
    }

}
void loadData()
{
    string data;
    ifstream studentFile, attendenceFile, gradeFile, teacherFile, teacherSalaryFile;
    studentFile.open("studentData.txt", ios::in);
    if (!studentFile.is_open())
    {
        cout << "Not open " << endl;
    }
    else
    {
        int i = 0;
        while (getline(studentFile, data))
        {
            bool foundComma = false;
            string name = "", password = "";
            for (int x = 0; data[x] != '\0'; x++)
            {
                if (data[x] == ',')
                {
                    foundComma = true;
                }
                else if (!foundComma)
                {
                    name += data[x];
                }
                else
                {
                    password += data[x];
                }
            }

            studentNames[i][0] = name;
            studentNames[i][1] = password;
            i++;
        }
        studentFile.close();
    }
    attendenceFile.open("studentAttendence.txt", ios::in);
    if (!attendenceFile.is_open())
    {
        cout << "Not open " << endl;
    }
    else
    {
        int i = 0;
        while (getline(attendenceFile, data))
        {

            string name = "", attendence = "";
            bool foundComma = false;
            for (int x = 0; data[x] != '\0'; x++)
            {
                if (data[x] == ',')
                {
                    foundComma = true;
                }
                else if (!foundComma)
                {
                    name += data[x];
                }
                else
                {
                    attendence += data[x];
                }
            }
            studentAttendence[i][0] = name;
            studentAttendence[i][1] = attendence;
            i++;
        }
        attendenceFile.close();
    }
    gradeFile.open("studentGrade.txt", ios::in);
    if (!gradeFile.is_open())
    {
        cout << "Not open " << endl;
    }
    else
    {
        int i = 0;
        while (getline(gradeFile, data))
        {
            string name = "", grade = "";
            bool foundComma = false;
            for (int x = 0; data[x] != '\0'; x++)
            {
                if (data[x] == ',')
                {
                    foundComma = true;
                }
                else if (!foundComma)
                {
                    name += data[x];
                }
                else
                {
                    grade += data[x];
                }
            }
            studentGrade[i][0] = name;
            studentGrade[i][1] = grade;
            i++;
            gradeFile.close();
        }
        teacherFile.open("teacherData.txt", ios::in);
        if (!teacherFile.is_open())
        {
            cout << "Not open" << endl;
        }
        else
        {
            int i = 0;
            while (getline(teacherFile, data))
            {

                string name = "", password = "";
                bool foundComma = false;
                for (int x = 0; data[x] != '\0'; x++)
                {
                    if (data[x] == ',')
                    {
                        foundComma = true;
                    }
                    else if (!foundComma)
                    {
                        name += data[x];
                    }
                    else
                    {
                        password += data[x];
                    }
                }
                teacherNames[i][0] = name;
                teacherNames[i][1] = password;
            }
            i++;
            teacherFile.close();
        }

        teacherSalaryFile.open("teacherSalary.txt", ios::in);
        if (!teacherSalaryFile.is_open())
        {
            cout << "Do not open " << endl;
        }
        else
        {

            int i = 0;
            while (getline(teacherSalaryFile, data))
            {
                string name = "", salary = "";
                bool foundComma = false;
                for (int x = 0; data[x] != '\0'; x++)
                {
                    if (data[x] == ',')
                    {
                        foundComma = true;
                    }
                    else if (!foundComma)
                    {
                        name += data[x];
                    }
                    else
                    {
                        salary += data[x];
                    }
                }
                teacherSalary[i][0] = name;
                teacherSalary[i][1] = salary;
                i++;
            }
            teacherSalaryFile.close();
        }
    }
}
    int mainMenu()
    {
        int option;
        cout << "Enter one of the following options " << endl;
        cout << "1.Are you Admin " << endl;
        cout << "2.Are you a student " << endl;
        cout << "3.Are you teacher " << endl;
        cout << "4.Exit " << endl;
        cout << "________________________________________________" << endl;
        option = getValidInput(1, 4, "Select an option : ");
        return option;
    }

    // check the student is fount if not then give him chance to be sigin

    bool isStudent()
    {
        string enterStudentId, entereStudentPassword;
        cout << "Enter student Id : ";
        cin >> enterStudentId;
        cout << "Enter student password : ";
        cin >> entereStudentPassword;
        bool studentFound = false;
        for (int i = 0; studentNames[i][0] != "\0"; i++)
        {

            if (!studentNames[i][0].empty())
            { // Ensure row is initialized
                if (studentNames[i][0] == enterStudentId && studentNames[i][1] == entereStudentPassword)
                {
                    cout << "Student found!" << endl;
                    return true;
                }
            }
        }
        char signup;
        cout << "Student not found, want to signup ?(y/n) : ";
        cin >> signup;
        if (signup == 'y' || signup == 'Y')
        {
            singupStudent();
            return true;
        }
        return false;
    }

    // check for admin if exist

    bool isAdmin()
    {
        string enterAdminId, enterAdminPassword;
        cout << "Enter Admin ID:";
        cin >> enterAdminId;
        cout << "Enter AdminPassword: ";
        cin >> enterAdminPassword;
        if (adminId == enterAdminId && adminPassword == enterAdminPassword)
        {
            return true;
        }
        return false;
    }

    // check for teacher if exist else give him option to login

    bool isTeacher()
    {
        string enterTeacherId, enterTeacherPassword;
        cout << "Enter teacher ID : ";
        cin >> enterTeacherId;
        cout << "Enter teacher password : ";
        cin >> enterTeacherPassword;
        bool teacherFound = false;
        for (int i = 0; teacherNames[i][0] != "\0"; i++)
        {
            if (enterTeacherId == teacherNames[i][0] && enterTeacherPassword == teacherNames[i][1])
            {
                return true;
            }
        }
        char signupTeacher;
        cout << "Teacher not found of name : " << enterTeacherId << endl;
        // cout << "You want to sigup an account (y/n) : ";
        // cin >> signupTeacher;
        // if (signupTeacher == 'y' || signupTeacher == 'Y')
        // {
        //     signUpTeacher();
        //     return true;
        // }
        return false;
    }

    // for admin options

    int adminMainMenu()
    {
        int option;
        cout << "1.View Teachers " << endl;
        cout << "2.View Students " << endl;
        cout << "3.Delete Teachers " << endl;
        cout << "4.Delete Students " << endl;
        cout << "5.Enter New Teacher " << endl;
        cout << "6.Enter New Student " << endl;
        cout << "7.Change courses : " << endl;
        cout << "8.Upgrade Acoount : " << endl;
        cout << "9.Enter Salary : " << endl;
        cout << "10.Exit " << endl;
        cout << "_________________________________________________" << endl;

        option = getValidInput(1, 10, "Select an option : ");
        return option;
    }

    // for admin main purpose

    int adminMainScreen()
    {
        system("cls");
        printAdminScreen();
        int option;
        while (true)
        {
            option = adminMainMenu();
            if (option == 1)
            {
                system("cls");
                cout << setw(30) << "Teacher Names" << setw(30) << "Teacher Passwords " << endl;
                for (int i = 0; teacherNames[i][0] != "\0"; i++)
                {
                    cout << setw(30) << teacherNames[i][0] << setw(30) << teacherNames[i][1] << endl;
                }
            }
            else if (option == 2)
            {
                system("cls");
                cout << setw(30) << "Student Names" << setw(30) << "Student Passwords " << endl;
                for (int i = 0; studentNames[i][0] != "\0"; i++)
                {
                    cout << setw(30) << studentNames[i][0] << setw(30) << studentNames[i][1] << endl;
                }
            }
            else if (option == 3)
            {
                system("cls");
                string delTeacher;
                cout << "Enter the name of teacher your want to delete : ";
                cin >> delTeacher;
                bool foundTeacher = false;
                for (int i = 0; teacherNames[i][0] != "\0"; i++)
                {
                    if (delTeacher == teacherNames[i][0])
                    {
                        foundTeacher = true;
                        for (int x = i; teacherNames[x][0] != "\0"; x++)
                        {
                            teacherNames[x][0] = teacherNames[x + 1][0];
                            teacherNames[x][1] = teacherNames[x + 1][1];
                        }
                        break;
                    }
                }
                if (foundTeacher)
                {
                    cout << delTeacher << " is deleted " << endl;
                    pauseScreen();
                }
                else
                {
                    cout << delTeacher << " does not found " << endl;
                    pauseScreen();
                }
            }
            else if (option == 4)
            {
                system("cls");
                string delStudent;
                cout << "Enter the name of student your want to delete : ";
                cin >> delStudent;
                bool foundStudent = false;
                for (int i = 0; studentNames[i][0] != "\0"; i++)
                {
                    if (delStudent == studentNames[i][0])
                    {
                        foundStudent = true;
                        for (int x = i; studentNames[x][0] != "\0"; x++)
                        {
                            studentNames[x][0] = studentNames[x + 1][0];
                            studentNames[x][1] = studentNames[x + 1][1];
                            studentGrade[x][0] = studentGrade[x + 1][0];
                            for (int y = 0; y < 100; y++)
                            {
                                studentMarks[x][y] = studentMarks[x + 1][y];
                            }
                        }
                        break;
                    }
                }
                if (foundStudent)
                {
                    cout << delStudent << " is deleted " << endl;
                    pauseScreen();
                }
                else
                {
                    cout << delStudent << " does not found " << endl;
                    pauseScreen();
                }
            }
            else if (option == 5)
            {
                system("cls");
                string enter = enterTeacher();
                cout << enter << endl;
            }
            else if (option == 6)
            {
                system("cls");
                enterStudent();
            }
            else if (option == 7)
            {
                system("cls");
                string course = adminChangeCourses();
                cout << course << endl;
            }
            else if (option == 8)
            {
                system("cls");
                string newAdminPassword;
                cout << "Enter new password for Admin: ";
                cin >> newAdminPassword;
                adminPassword = newAdminPassword;
                cout << "Password updated successfully!" << endl;
            }
            else if (option == 9)
            {
                system("cls");
                string salary = enterSalary();
                cout << salary << endl;
            }
            else if (option == 10)
            {
                system("cls");

                return 0;
            }
            else
            {
                system("cls");
                cout << "Invalid number entered : " << option << endl;
            }
        }
    }
    string adminChangeCourses()
    {
        string adminName, admiinPassword;
        string desireCourse;
        string enterCourse;
        cout << "Enter your name as an admin : ";
        getline(cin, adminName);
        cout << "Enter your password : ";
        getline(cin, admiinPassword);
        if (adminName == adminId && admiinPassword == adminPassword)
        {
            cout << "Enter name of course you want to change :  ";
            getline(cin, desireCourse);
            for (int i = 0; courses[i] != "\0"; i++)
            {
                if (desireCourse == courses[i])
                {
                    cout << "Enter new course : ";
                    getline(cin, enterCourse);
                    courses[i] = enterCourse;
                    return "Successfully changed  ";
                }
            }

            return "Enter course does not found ";
        }
        else
        {
            return " You entered worng imformations ";
        }
        pauseScreen();
    }

    // for student grades

    // student main purpose

    int studentMainScreen()
    {

        int option;
        while (true)
        {
            system("cls");
            printStudent();
            option = studentMainMenu();
            if (option == 1)
            {
                system("cls");
                cout << "Courses of the semester are : " << endl;
                for (int i = 0; courses[i] != "\0"; i++)
                {
                    cout << setw(30) << courses[i] << endl;
                    cout << string(60, '-');
                }
                pauseScreen();
            }
            else if (option == 2)
            {
                system("cls");

                string showAttendence = displayStudentAttendence();
                cout << showAttendence << endl;
                pauseScreen();
            }
            else if (option == 3)
            {
                system("cls");
                int marks = displayStudentMarks();
                cout << marks << endl;
                pauseScreen();
            }
            else if (option == 4)
            {
                system("cls");

                printGrade();
                cout << setw(30) << "Courses" << setw(30) << "Grade" << endl;
                for (int i = 0; studentNames[i][0] != "\0"; i++)
                {
                    int totalMarks = 0;
                    for (int j = 0; courses[j] != "\0"; j++)
                    {
                        totalMarks += studentMarks[i][j];
                    }
                    string grade = studentgrade(totalMarks);
                    cout << setw(30) << studentNames[i][0] << setw(30) << grade << endl;
                }
                pauseScreen();
            }
            else if (option == 5)
            {
                system("cls");

                printScholarMainScreen();
                pauseScreen();
            }
            else if (option == 6)
            {
                system("cls");
                string studentoldName, studentOldPassword;
                cout << "Enter you name : ";
                getline(cin, studentoldName);
                cout << "Enter your password :";
                getline(cin, studentOldPassword);
                string result = studentChangePassword(studentoldName, studentOldPassword);
                cout << result << endl;
                pauseScreen();
            }
            else if (option == 7)
            {
                system("cls");

                break;
            }
            else
            {
                system("cls");

                cout << "You entered wrong option : " << option << endl;
            }
        }
    }

    string studentgrade(int calculateTotalMarks)
    {
        if (calculateTotalMarks >= 90 && calculateTotalMarks < 100)
        {
            return "A";
        }
        if (calculateTotalMarks >= 80 && calculateTotalMarks < 90)
        {
            return "B";
        }
        if (calculateTotalMarks >= 70 && calculateTotalMarks < 80)
        {
            return "C";
        }
        if (calculateTotalMarks >= 60 && calculateTotalMarks < 70)
        {
            return "D";
        }
        if (calculateTotalMarks >= 50 && calculateTotalMarks < 60)
        {
            return "E";
        }
        if (calculateTotalMarks >= 40 && calculateTotalMarks < 50)
        {
            return "F";
        }

        else
        {
            return "f";
        }
    }
    string studentChangePassword(string studentoldName, string studentOldPassword)
    {
        bool flag = false;
        int count = 0;
        string studentNewNAme;
        string newStudentPassword;
        for (int i = 0; studentNames[i][0] != "\0"; i++)
        {
            if (studentoldName == studentNames[i][0] && studentOldPassword == studentNames[i][1])
            {
                flag = true;
                break;
            }
            count++;
        }
        if (flag)
        {
            cout << "Enter your new Name : ";

            getline(cin, studentNewNAme);
            if (nameValidation(studentNewNAme))
            {
                studentNames[count][0] = studentNewNAme;
                // getline(cin, studentNames[count]);
                cout << "Enter your new password : ";
                getline(cin, newStudentPassword);
                studentNames[count][1] = newStudentPassword;

                return " Your password has been changes successfully ";
            }
            else
            {
                return "Wrong NAme ";
            }
        }
        if (!flag)
        {
            return "Your existing account does not found ";
        }
    }

    // for student attendence

    string displayStudentAttendence()
    {
        string newName, NewPassword;
        bool flag = false;
        cout << "Enter your name : ";
        getline(cin, newName);
        cout << "Enter your password : ";
        getline(cin, NewPassword);

        for (int i = 0; studentNames[i][0] != "\0"; i++)
        {
            if (newName == studentNames[i][0] && NewPassword == studentNames[i][1])
            {
                cout << setw(20) << left << "Student Name" << setw(20) << "Attendance" << setw(20) << "Course" << endl;
                cout << string(60, '-') << endl;
                for (int j = 0; courses[j] != "\0"; j++)
                {
                    cout << setw(20) << left << studentNames[i][0] << setw(20) << studentAttendence[i][j] << setw(20) << courses[j] << endl;
                    cout << string(60, '-') << endl; // Divider between students
                }
                flag = true;
                break;
            }
        }
        if (!flag)
        {
            cout << "Not found : " << newName << endl;
            return " Not found ";
        }
        return "Above is the attendence ";
    }

    int calculateTotalMarks(int numStudents, int numCourses)
    {
        for (int i = 0; studentNames[i][0] != "\0"; i++)
        {
            int total = 0;
            for (int j = 0; courses[j] != "\0"; j++)
            {
                total += studentMarks[i][j]; // Add marks for each subject
            }
            cout << "Total marks for " << studentNames[i][0] << ": " << total << endl;
        }
    }

    // FOR TEACHER WHO ENRER MARKS OF EACH STUDENT

    string enterStudentMarks()
    {
        string teacherSubject;
        cout << "Enter your subject : ";
        getline(cin, teacherSubject);
        bool foundSubject = false;
        for (int i = 0; courses[i] != "\0"; i++)
        {
            if (teacherSubject == courses[i])
            {
                foundSubject = true;
                for (int x = 0; studentNames[x][0] != "\0"; x++)
                {
                    cout << "Enter marks of the student  " << studentNames[x][0] << " of subject " << courses[i] << " : ";
                    cin >> studentMarks[x][i];
                }
                cout << endl;
                return "Entered successfully ";
            }
        }
    }
    // for student marks display

    int displayStudentMarks()
    {
        string newName, NewPassword;
        bool flag = false;
        cout << "Enter your name : ";
        getline(cin, newName);
        cout << "Enter your password : ";
        getline(cin, NewPassword);

        for (int i = 0; studentNames[i][0] != "\0"; i++)
        {
            if (newName == studentNames[i][0] && NewPassword == studentNames[i][1])
            {
                cout << setw(20) << left << "Student Name" << setw(20) << "Marks" << setw(20) << "Course" << endl;
                cout << string(60, '-') << endl;
                for (int j = 0; courses[j] != "\0"; j++)
                {
                    cout << setw(20) << left << studentNames[i][0] << setw(20) << studentMarks[i][j] << setw(20) << courses[j] << endl;
                    cout << string(60, '-') << endl; // Divider between students
                }
                flag = true;
                break;
            }
            // else
            // {
            //     cout << "Does not found : " << newName << endl;
            //     break;
            // }
        }
        if (!flag)
        {
            cout << "Does not found : " << newName << endl;
        }
        return 0;
    }

    // for enter new student

    string enterStudent()
    {
        string studentName, studentPassword;
        cout << "Enter student name : ";
        getline(cin, studentName);
        cout << "Enter student password : ";
        getline(cin, studentPassword);
        bool studentFound = false;
        for (int i = 0; studentNames[i][0] != "\0"; i++)
        {
            if (studentName == studentNames[i][0] && studentPassword == studentNames[i][1])
            {
                studentFound = true;
                cout << studentName << " is already exist with password " << studentPassword << endl;
                break;
            }
        }
        int studentIndx = 0;
        while (studentNames[studentIndx][0] != "\0")
        {
            studentIndx++;
        }
        if (studentFound == false)
        {
            studentNames[studentIndx][0] = studentName;
            studentNames[studentIndx][1] = studentPassword;
            cout << studentName << " is added with password " << studentPassword << endl;
            pauseScreen();
            adminMainScreen();
            return 0;
        }
    }
    // for signupstudents if exist else registerion

    string singupStudent()
    {
        bool studentExist = false;
        string newStudentName, newStudentPassword;
        cout << "Enter Your Accound name : ";
        getline(cin, newStudentName);
        bool isValid = nameValidation(newStudentName);
        if (isValid == true)
        {

            cout << "Enter your password : ";

            getline(cin, newStudentPassword);
            for (int i = 0; i < maxRows; i++)
            {

                if (newStudentName == studentNames[i][0] || newStudentPassword == studentNames[i][1])
                {
                    studentExist = true;
                    return "Already Exist with this attributes : " + newStudentName + " and " + newStudentPassword;
                }
            }
            if (studentExist == false)
            {
                int studentIndx = 0;
                while (studentNames[studentIndx][0] != "\0")
                {
                    studentIndx++;
                }
                studentNames[studentIndx][0] = newStudentName;
                studentNames[studentIndx][1] = newStudentPassword;
                studentAttendence[studentIndx][0] = newStudentName;
                studentGrade[studentIndx][1] = "Not ";
                for (int i = 0; i < 100; i++)
                {
                    studentMarks[studentIndx][i] = 0; // Initialize marks to 0
                }
                cout << "Student account created successfully " << endl;
                pauseScreen();
                studentMainScreen();
            }
        }
        else
        {
            return "Invalid input " + newStudentName;
        }
    }

    // FOR STUDENT OPTIONS

    int studentMainMenu()
    {
        int option;
        cout << "Enter one of the following options : " << endl;
        cout << "1.Courses " << endl;
        cout << "2.Attendence " << endl;
        cout << "3.Marks " << endl;
        cout << "4.Grade " << endl;
        cout << "5.ScholarShips. " << endl;

        cout << "6.Update your Account " << endl;
        cout << "7.Exit .   " << endl;
        cout << "______________________________________________________" << endl;
        option = getValidInput(1, 7, "Select an option : ");
        return option;
    }

    // FOR TEACHER OPTIONS

    int teacherMainMenu()
    {
        int option;
        cout << "Enter one of the following options : " << endl;
        cout << "1.Delete Students " << endl;
        cout << "2.View Students " << endl;
        cout << "3.View Marks of students ." << endl;
        cout << "4.Enter Attendence of Students ." << endl;
        cout << "5.Enter Marks of the students . " << endl;
        cout << "6.Update your password  " << endl;
        cout << "7.View Salary " << endl;
        cout << "8.Exit ." << endl;
        cout << "_________________________________________________________" << endl;
        option = getValidInput(1, 8, "Select an option : ");
        return option;
    }

    // CALCULTING MARKS OF STUDENT

    string enterSalary()
    {
        string teacherName, teacherPassword;
        cout << "Enter teacher name : ";
        getline(cin, teacherName);
        cout << "Enter teacher password : ";
        getline(cin, teacherPassword);
        bool found = false;
        for (int i = 0; teacherNames[i][0] != "\0"; i++)
        {
            if (teacherName == teacherNames[i][0] && teacherPassword == teacherNames[i][1])
            {
                cout << "Enter salary of " << teacherNames[i][0];
                cin >> teacherSalary[i][0];
                found = true;
                break;
            }
        }
        if (found)
        {
            return "Entered succesfully ";
        }
        else
        {
            return " Enter teacher name is not found ";
        }
    }
    // FOR DISPLAY STUDENT MAARKS

    string viewMarksStudent()
    {
        string viewSubject;
        cout << "Enter your subject : ";
        getline(cin, viewSubject);
        bool studentFound = false;
        for (int i = 0; courses[i] != "\0"; i++)
        {
            if (viewSubject == courses[i])
            {
                cout << "Marks of the students in " << viewSubject << endl;
                cout << viewSubject << endl;
                for (int x = 0; studentNames[x][0] != "\0"; x++)
                {
                    cout << setw(30) << studentNames[x][0] << setw(30) << studentMarks[i][x] << endl;
                }
                return "Marks  ";
            }
        }
    }

    // FOR TEACHER EXISTANCE IF NO THEN REGISTRATION
    int signUpTeacher()
    {
        bool teacherFound = false;
        string newTeacherName, NewTeacherPassword;
        cout << "Enter your name : ";

        getline(cin, newTeacherName);
        bool isvalid = nameValidation(newTeacherName);
        if (isvalid)
        {
            cout << "Enter your pasword : ";
            getline(cin, NewTeacherPassword);
            for (int i = 0; teacherNames[i][0] != "\0"; i++)
            {
                if (newTeacherName == teacherNames[i][0] && NewTeacherPassword == teacherNames[i][1])
                {
                    teacherFound = true;
                    cout << teacherNames[i][0] << " is already exist " << endl;
                    return 0;
                }
            }
        }
        else
        {
            cout << "Not valid name " << endl;
        }

        // if (teacherFound == false)
        // {
        //     int teacherIndx;
        //     for (teacherIndx = 0; teacherNames[teacherIndx][0] != "\0"; teacherIndx++)
        //     {
        //         // find the empy index;
        //     }
        //     teacherNames[teacherIndx][0] = newTeacherName;
        //     teacherPasswords[teacherIndx][1] == NewTeacherPassword;
        //     cout << "  New Teacher account has been created sucessfully;  " << endl;
        //     pauseScreen();
        //     teacherMainScreen();
        // }
    }

    string updateTeacherIdendity()
    {
        string foundName, foundPassword;
        cout << "Enter your name : ";
        getline(cin, foundName);
        bool isvalid = nameValidation(foundName);
        if (isvalid)
        {
            cout << "Enter your password : ";
            getline(cin, foundPassword);

            for (int i = 0; teacherNames[i][0] != "\0"; i++)
            {
                if (foundName == teacherNames[i][0] && foundPassword == teacherNames[i][1])
                {
                    string newName, newPassword;
                    cout << "Enter  new Name : ";

                    getline(cin, newName);
                    cout << "Enter new password : ";
                    getline(cin, newPassword);
                    teacherNames[i][0] = newName;
                    teacherNames[i][1] == newPassword;
                    return "Congratulations account is upgraded ";
                }
                else
                {
                    return "No teacher found of name : " + teacherNames[i][0];
                }
            }
        }
        else
        {
            cout << "Invalid : " << foundName << endl;
        }
    }
    // FOR ADMIN WHO ENTERED NEW TEACHER

    string enterTeacher()
    {
        string teacherName, teacherPassword;
        cout << "Enter teacher name : ";
        getline(cin, teacherName);
        bool isValid = nameValidation(teacherName);
        if (isValid)
        {
            cout << "Enter teacher password : ";
            getline(cin, teacherPassword);
            bool teacherFound = false;
            for (int i = 0; teacherNames[i][0] != "\0"; i++)
            {
                if (teacherNames[i][0] == teacherName && teacherPassword == teacherNames[i][1])
                {
                    teacherFound = true;

                    return teacherNames[i][0] + " is already exist ";
                }
            }
            int teacherIndx = 0;
            while (teacherNames[teacherIndx][0] != "\0")
            {
                teacherIndx++;
            }
            if (teacherFound == false)
            {
                teacherNames[teacherIndx][0] = teacherName;
                teacherNames[teacherIndx][1] = teacherPassword;
                cout << teacherName << " with password " << teacherPassword << " entered sucessfully " << endl;
                cout << "_____________________________________________" << endl;
                pauseScreen();
                adminMainScreen();
            }
        }
        else
        {
            return "Invalid input name : " + teacherName;
        }
    }
    string veiwSalary()
    {
        string name, password;
        cout << "Enter your name : ";

        getline(cin, name);
        cout << "Enter your password : ";
        getline(cin, password);
        for (int i = 0; teacherNames[i][0] != "\0"; i++)
        {
            if (name == teacherNames[i][0] && password == teacherNames[i][1])
            {
                cout << setw(30) << "Teacher Name " << setw(30) << " Salary " << endl;
                cout << setw(30) << name << setw(30) << teacherSalary[i][0] << endl;
                ;
            }
            else
            {
                return "Not found ";
            }
        }
        return 0;
    }

    // FOR TEACHER MAIN PURPOSE

    int teacherMainScreen()
    {
        system("cls");
        printTeacher();
        int option;
        while (true)
        {
            option = teacherMainMenu();
            if (option == 1)
            {
                system("cls");

                string delStudent;
                cout << "Enter the name of student your want to delete : ";
                cin >> delStudent;
                bool foundStudent = false;
                for (int i = 0; studentNames[i][0] != "\0"; i++)
                {
                    if (delStudent == studentNames[i][0])
                    {
                        foundStudent = true;
                        for (int x = i; studentNames[x][0] != "\0"; x++)
                        {
                            studentNames[x][0] = studentNames[x + 1][0];
                            studentNames[x][1] = studentNames[x + 1][1];
                            studentAttendence[x][0] = studentAttendence[x + 1][0];

                            studentGrade[x][0] = studentGrade[x + 1][0];

                            studentMarks[x][0] = studentMarks[x + 1][0];
                        }
                        string message = printDeleteMessage();
                        cout << message;
                        break;
                    }
                }
                if (!foundStudent)
                {
                    cout << delStudent << " does not found " << endl;
                }
                pauseScreen();
            }
            else if (option == 2)
            {
                system("cls");

                cout << setw(30) << "Student Names" << setw(30) << "Student Passwords " << endl;
                for (int i = 0; studentNames[i][0] != "\0"; i++)
                {
                    cout << setw(30) << studentNames[i][0] << setw(30) << studentNames[i][1] << endl;
                }
            }
            else if (option == 3)
            {
                system("cls");

                viewMarksStudent();
                // cout << "Enter Marks of the Students : " << endl;
                // for (int i = 0; courses[i] != "\0"; i++)
                // {
                //     cout << "Enter marks of : " << courses[i] << endl;
                //     for (int x = 0; studentNames[x] != "\0"; x++)
                //     {
                //         cout << "Enter " << studentNames[x] << " marks in " << courses[i];
                //         cin >> studentMarks[x][i];
                //     }
                //     cout << endl;
                // }
                pauseScreen();
            }
            else if (option == 4)
            {
                system("cls");
                string name, foundStudent, subject;
                cout << "Enter student Name : ";
                getline(cin, foundStudent);
                cout << "Enter your suject : ";
                getline(cin, subject);

                cout << "Enter student attendence : ";
                getline(cin, name);
                bool foundStudentInArr = false;
                int subjects = -1;
                for (int j = 0; courses[j] != "\0"; j++)
                {
                    if (courses[j] == subject)
                    {
                        subjects = j;
                        break;
                    }
                }
                if (subjects == -1)
                {
                    string sub = printSubjectNotFound();
                    cout << sub << endl;
                    pauseScreen();
                    return 0;
                }

                for (int i = 0; studentNames[i][0] != "\0"; i++)
                {
                    if (foundStudent == studentNames[i][0])
                    {
                        studentAttendence[i][subjects] = name;
                        string message = printAttendenceMessage();
                        cout << message;
                        foundStudentInArr = true;
                        break;
                    }
                }
                if (!foundStudentInArr)
                {
                    string message = printNotFound();
                    cout << message;
                }
                pauseScreen();
            }
            else if (option == 5)
            {
                system("cls");

                enterStudentMarks();
            }
            else if (option == 6)
            {
                system("cls");
                string change = updateTeacherIdendity();
                cout << change << endl;
            }
            else if (option == 7)
            {
                system("cls");
                string salary = veiwSalary();
                cout << salary << endl;
            }
            else if (option == 8)
            {
                break;
            }
            else
            {
                system("cls");

                cout << "You entered wrong option : " << option << endl;
            }
        }
    }
    int signupMenu()
    {
        int option;
        cout << "Enter one of the following option : " << endl;
        cout << "__________________________________________________________" << endl;
        cout << "1.Sign up . " << endl;
        cout << "2.Sign in .  " << endl;
        cout << "3.Exit ." << endl;
        option = getValidInput(1, 3, "Select an Option: ");
        return option;
    }
    string signupScreen()
    {
        string name, password;
        cout << "Enter your name : ";

        getline(cin, name);
        bool isvalid = nameValidation(name);
        if (isvalid)
        {
            cout << "Enter your password : ";
            getline(cin, password);
            if(password.length()<8)
            {
                return "Password must be at least 8 characters .";
            }
            bool foundStudent = false;
            int count = 0;
            for (int i = 0; studentNames[i][0] != "\0"; i++)
            {
                count++;
                if (name == studentNames[i][0] && password == studentNames[i][1])
                {
                    foundStudent = true;

                    return name + " is already exist  ";
                }
            }
            if (foundStudent == false)
            {
                studentNames[count][0] = name;
                studentNames[count][1] = password;
                return studentNames[count][0] + " is created succecfully ";
            }
        }
        else
        {
            cout << "Invalid " << name << endl;
        }
    }
    int signinScreen()
    {
        string foundName, foundPassword;
        cout << "Enter yours name : ";
        getline(cin, foundName);
        bool isvalid = nameValidation(foundName);
        if (isvalid)
        {
            cout << "Enter your password : ";
            getline(cin, foundPassword);
            bool flag = false;
            if (flag == false)
            {
                for (int i = 0; studentNames[i][0] != "\0"; i++)
                {
                    if (foundName == studentNames[i][0] && foundPassword == studentNames[i][1])
                    {
                        system("cls");

                        studentMainScreen();
                        cout << "Welcome Student : " << foundName << endl;
                        flag = true;
                        break;
                    }
                }
            }
            if (flag == false)
            {
                for (int i = 0; teacherNames[i][0] != "\0"; i++)
                {
                    if (foundName == teacherNames[i][0] && foundPassword == teacherNames[i][1])
                    {
                        system("cls");
                        cout << "Welcome teacher : " << foundName << endl;
                        teacherMainScreen();

                        flag = true;
                        break;
                    }
                }
            }
            if (flag == false)
            {

                if (foundName == adminId && foundPassword == adminPassword)
                {
                    system("cls");
                    cout << "Welcome admin : " << foundName << endl;
                    adminMainScreen();

                    flag = true;
                    return 0;
                }
            }
            if (flag == false)
            {
                cout << foundName << " with password " << foundPassword << " does not exist " << endl;
            }
        }
        else
        {
            cout << "Invalid input : " << foundName << endl;
        }
        return 0;
    }
    int signinfunction()
    {
        int option;
        while (true)
        {
            system("cls");
            option = mainMenu();
            if (option == 1)
            {
                system("cls");
                if (isAdmin())
                {
                    int option;
                    adminMainScreen();
                }
                else
                {
                    cout << option << " admin name is not found " << endl;
                }
            }
            else if (option == 2)
            {
                system("cls");
                if (isStudent())
                {
                    studentMainScreen();
                }
                else
                {
                    cout << option << " Student name is not fount " << endl;
                }
            }
            else if (option == 3)
            {
                system("cls");
                if (isTeacher())
                {
                    int option;
                    teacherMainScreen();
                }
                else
                {
                    system("cls");
                    cout << option << " teacher name is not found " << endl;
                }
            }
            else if (option == 4)
            {
                system("cls");
                return 0;
            }
            else
            {
                system("cls");
                cout << "You entered wrong option : " << option << endl;
            }
        }
    }

    // FOR SCHOLARSHIPS MENU

    int printScholarMainMenu()
    {
        int option;
        cout << "1.Merit Base ScholarShip . " << endl;
        cout << "2.Need Base ScholarShip .  " << endl;
        cout << "3.Exit . " << endl;
        cout << "_________________________________________" << endl;

        option = getValidInput(1, 3, "Select an option : ");
        return option;
    }

    // FOR SCHOLARSHIPS PURPOSE

    int printScholarMainScreen()
    {

        printScholarShip();
        while (true)
        {

            int option;
            cout << "Enter one of the above options : " << endl;

            option = printScholarMainMenu();

            if (option == 1)
            {
                system("cls");

                int option1;
                cout << "1.matric 90 percent marks " << endl;
                cout << "2.inter 90 percent marks " << endl;
                cin >> option1;
                if (option1 == 1)
                {
                    system("cls");

                    cout << "Submitted" << endl;
                }
                else if (option1 == 2)
                {
                    system("cls");

                    cout << "Submitted " << endl;
                }
                else if (option == 3)
                {
                    system("cls");

                    break;
                }
                else
                {
                    system("cls");

                    cout << "Wrong input " << endl;
                }
            }
            else if (option == 2)
            {
                int option2;
                cout << "1.Orphan " << endl;
                cout << "2.special " << endl;
                cin >> option2;
                if (option2 == 1)
                {
                    system("cls");

                    cout << "Submitted " << endl;
                }
                else if (option2 == 2)
                {
                    system("cls");

                    cout << "Submitted " << endl;
                }
            }
            else if (option == 3)
            {
                system("cls");

                break;
            }
            else
            {
                system("cls");

                cout << "Wrong option " << endl;
            }
        }
    }
    string printDeleteMessage()
    {
        return " Your attribute is deleted successfully ";
    }
    string printAttendenceMessage()
    {
        return " your attendence has been mark successfully ";
    }
    string printNotFound()
    {
        return " Your attribute do not found ";
    }
    string printSubjectNotFound()
    {
        return " Your entered subject is not found ";
    }

    void pauseScreen()
    {
        cout << "\nPress Enter to continue.... ";
        cin.get();
    }
    // PRINT MAIN INTERFERENCE

    void printhead()
    {
        cout << R"(  
                +----------------------------------+
                |                                  |
                |                                  |
                |                                  |
                |                                  |
                |                                  |
                |      _       __  __   ____       |
                |     | |     |  \/  | / ___|      |
                |     | |     | |\/| | \___ \      |
                |     | |___  | |  | |  ___) |     |
                |     |_____| |_|  |_| |____/      |
                |                                  |
                |                                  |
                |                                  |
                |                                  |
                |                                  |
                +----------------------------------+
                       
                        )"
             << endl;

        cout << "_______________________________________________________________________________________________________" << endl;
    }
    // PRINT GRADING LOGO

    void printGrade()
    {
        cout << R"(
                         -------------------------------------
                         #  Student                          # 
                         #   Grading                         #
                         #          System                   #   
                         # ----------------------------------#
    )";

        cout << endl;
        cout << "_______________________________________________________________________________________________________" << endl;
    }

    // PRINT ADMIN LOGO

    void printAdminScreen()
    {
        cout << R"(
    
    #############################################################################
    #                                      ___      _   _                       # 
    #            / \    |  _ \  |  \/  |  |_ _|    | \ | |                      #                         
    #            / _ \   | | |   | |\/|    ||      |  \| |                      #                         
    #           / ___ \  | |_|   | |  |    ||      | |\  |                      #                        
    #         /_/_ _\_\  ____/  |_|__|_|  |___|    |_| \_|                      #
    #                                                                           #
    #                                                                           #
    #                                                                           #
    #                                                                           #
    #                                                                           #
    #                                                                           #
    #                                                                           #
    #  |_ _| \ | |_   _| ____|  _ \|  ___| ____|  _ \| ____| \ | |/ ___| ____|  #
    #   | ||  \| | | | |  _| | |_) | |_  |  _| | |_) |  _| |  \| | |   |  _|    #
    #   | || |\  | | | | |___|  _ <|  _| | |___|  _ <| |___| |\  | |___| |___   #
    #  |___|_| \_| |_| |_____|_| \_\_|   |_____|_| \_\_____|_| \_|\____|_____|  #
    #                                                                           #
    #                                                                           #
    #                                                                           #
    #                                                                           #
    #############################################################################                                                                          #
                                    
    )";

        cout << endl;
        cout << "_______________________________________________________________________________________________________" << endl;
    }

    // PRINT TEACHER LOGO

    void printTeacher()
    {
        cout << R"(
    
    ############################################################################################
    #                                                                                          #
    #             |_   _| ____|  / \  / ___| | | | ____|  _ \                                  #
    #               | | |  _|   / _ \| |   | |_| |  _| | |_) |                                 #
    #               | | | |___ / ___ \ |___|  _  | |___|  _ <                                  #
    #               |_| |_____/_/   \_\____|_| |_|_____|_| \_\                                 #
    #                                                                                          #
    #                                                                                          #
    #                                                                                          #
    #                                                                                          #
    #                                                                                          #
    #                                                                                          #
    #                                                                                          #
    #                                                                                          #
    #  ___ _   _ _____ _____ ____  _____ _____ ____  ____  _____ _   _  ____ _____             #
    # |_ _| \ | |_   _| ____|  _ \|  ___| ____|  _ \|  _ \| ____| \ | |/ ___| ____|            #
    #  | ||  \| | | | |  _| | |_) | |_  |  _| | |_) | |_) |  _| |  \| | |   |  _|              #
    #  | || |\  | | | | |___|  _ <|  _| | |___|  _ <|  _ <| |___| |\  | |___| |___             #
    #  |___|_| \_| |_| |_____|_| \_\_|   |_____|_| \_\_| \_\_____|_| \_|\____|_____|           #
    #                                                                                          #      
    #                                                                                          #
    ############################################################################################
                                                           
    )";

        cout << endl;
        cout << "_______________________________________________________________________________________________________" << endl;
    }

    // PRINT STUDENT LOGO

    void printStudent()
    {
        cout << R"(
    
    ######################################
    #                                    #
    #       STUDENT                      # 
    #                                    #
    #       INTERFERRENCE                #
    #                                    #
    #                                    #
    #                                    #
    #                PAGE                #
    #                                    #
    #                                    #
    #      INTERFACE                     #
    #                                    #
    #                                    #
    #                                    #
    ######################################
                                 
    )";
        cout << endl;
        cout << "_______________________________________________________________________________________________________" << endl;
    }

    // PRINT LOGO FOR SCHOLARSHIPS

    void printScholarShip()
    {
        cout << R"(
    
    ######################################
    #                                    #
    #       STUDENT                      # 
    #                                    #
    #       SCHOLARSHIPS                 #
    #                                    #
    #                                    #
    #                                    #
    #                PAGE                #
    #                                    #
    #                                    #
    #    INTERFACE                       #
    #                                    #
    #                                    #
    #                                    #
    ######################################
      
    )";
    }

    bool nameValidation(string name)
    {
        bool isValid = true;
        for (int x = 0; name[x] != '\0'; x++)
        {
            int nameInt = name[x];
            if (!((nameInt >= 65 && nameInt <= 90) || (nameInt >= 97 && nameInt <= 122) || nameInt == 32))
            {
                isValid = false;
                break;
            }
        }
        return isValid;
    }
    int getValidInput(int min, int max, const string &prompt)
    {
        int choice;
        while (true)
        {
            cout << prompt;
            if (cin >> choice && choice >= min && choice <= max)
            {
                cin.ignore(numeric_limits<streamsize>::max(), '\n');
                return choice;
            }
            cout << "Invalid input !Please enter valid input between " << min << " and " << max << endl;
            cin.clear();
            cin.ignore(numeric_limits<streamsize>::max(), '\n');
        }
    }
    bool isValidEmail(string email)
    {
        bool state=false;
        int choice=0;
        for(int i = 0; i < email.length(); i++)
        {
            if (email[i] == '@')
            {
                state = true;
                choice++;
                break;
            }
        }
        if(email.length() < 5 || !state || choice > 1)
        {
            state= false;
        }
        else
        {
            state= true;
        }
        return state;
    }
    bool IsStrongPassword(string password)
    {
        bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;
        if (password.length() < 8)
        {
            return false; // Password must be at least 8 characters long
        }
        for (char c : password)
        {
            if (isupper(c))
                hasUpper = true;
            else if (islower(c))
                hasLower = true;
            else if (isdigit(c))
                hasDigit = true;
            else if (ispunct(c))
                hasSpecial = true;
        }
        return hasUpper && hasLower && hasDigit && hasSpecial;
    }