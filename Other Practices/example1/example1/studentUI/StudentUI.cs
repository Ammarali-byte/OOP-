using example1.model;
using example1.services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace example1.studentUI
{
    internal class StudentUI
    {
        public readonly StudentServices service = new StudentServices();
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View All Students");
                Console.WriteLine("3. Search Student by Name");
                Console.WriteLine("4. Delete Student by Name");
                Console.WriteLine("5. Clear All Students");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Clear();
                    AddStudent();
                    Console.WriteLine("Press any key to exit.");
                    Console.ReadKey();
                }
                else if (choice == 2)
                {
                    Console.Clear();
                    ViewAllStudents();
                    Console.WriteLine("Press any key to exit.");
                    Console.ReadKey();
                }
                else if (choice == 3)
                {
                    Console.Clear();
                    SearchStudentByName();
                    Console.WriteLine("Press any key to exit.");
                    Console.ReadKey();
                }
                else if (choice == 4)
                {
                    Console.Clear();
                    DeleteStudentByName();
                    Console.WriteLine("Press any key to exit.");
                    Console.ReadKey();
                }
                else if (choice == 5)
                {
                    Console.Clear();
                    ClearAllStudents();
                    Console.WriteLine("Press any key to exit.");
                    Console.ReadKey();
                }
                else if (choice == 6)
                {
                    Console.Clear();
                    Console.WriteLine("Exiting the program...");
                    Console.WriteLine("Press any key to exit.");
                    Console.ReadKey();
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Invalid choice. Please try again.");
                    return;
                }

            }
        }
        
        private void AddStudent()
        {
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();
            Console.Write("Enter student age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter student contact: ");
            string contact = Console.ReadLine();
            Student student = new Student(name, age, contact);
            service.AddStudent(student);
            Console.WriteLine("Student added successfully.");
        }
        private void ViewAllStudents()
        {
            List<Student> students = service.GetAllStudents();
            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
            }
            else
            {
                Console.WriteLine("List of Students:");
                foreach (Student student in students)
                {
                    Console.WriteLine($"Name: {student.studentName}, Age: {student.studentAge}, Contact: {student.contact}");
                }
            }

        }
        private void SearchStudentByName()
        {
            Console.Write("Enter student name to search: ");
            string name = Console.ReadLine();
            Student student = service.Searchstudentbyname(name);
            if (student != null)
            {
                Console.WriteLine($"Student found: Name: {student.studentName}, Age: {student.studentAge}, Contact: {student.contact}");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }
        private void DeleteStudentByName()
        {
            Console.Write("Enter student name to delete: ");
            string name = Console.ReadLine();
            bool isDeleted = service.Studenttodelete(name);
            if (isDeleted)
            {
                Console.WriteLine("Student deleted successfully.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }
        private void ClearAllStudents()
        {
            service.ClearAllStudents();
            Console.WriteLine("All students cleared successfully.");
        }
    }
}
