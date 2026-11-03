
using System;
using System.Collections.Generic;
using System.Linq;

namespace uams
{
    class Subject
    {
        public string subjectName;
        public string subjecttype;
        public int subjectCode;
        public int creditHours;
        public double subjectfee;

        public Subject(string subjectName, int subjectCode,
                       string subjecttype, int creditHours,
                       double subjectfee)
        {
            this.subjectName = subjectName;
            this.subjectCode = subjectCode;
            this.subjecttype = subjecttype;
            this.creditHours = creditHours;
            this.subjectfee = subjectfee;
        }
        public Subject()
        {

        }
    }

    class Student
    {
        public string name;
        public int age;
        public double matricMarks;
        public double fscMarks;
        public float ecatMarks;
        public double merit;

        public List<Degree> preferences = new List<Degree>();
        public List<Subject> regsubject = new List<Subject>();
        public Degree regdegree;

        public Student(string name, int age, double matricMarks,
                       double fscMarks, float ecatMarks,
                       List<Degree> preferences)
        {
            this.name = name;
            this.age = age;
            this.matricMarks = matricMarks;
            this.fscMarks = fscMarks;
            this.ecatMarks = ecatMarks;
            this.preferences = preferences;

            regsubject = new List<Subject>();
            regdegree = null;
        }

        public double calculateMerit()
        {
            merit = ((fscMarks / 1200) * 40)
                  + ((matricMarks / 1100) * 10)
                  + ((ecatMarks / 400) * 50);

            return merit;
        }

        public int getcredithours()
        {
            int ch = 0;

            foreach (Subject subject in regsubject)
            {
                ch += subject.creditHours;
            }

            return ch;
        }

        public bool regsubjects(Subject s)
        {
            if (s == null || regdegree == null)
                return false;

            if (!regdegree.issubjectexists(s))
                return false;

            foreach (Subject subject in regsubject)
            {
                if (subject.subjectCode == s.subjectCode)
                    return false;
            }

            int credithours = getcredithours();

            if (credithours + s.creditHours <= 9)
            {
                regsubject.Add(s);
                return true;
            }

            return false;
        }

        public double getfee()
        {
            double total = 0;

            foreach (Subject subject in regsubject)
            {
                total += subject.subjectfee;
            }

            return total;
        }

        public bool regstudegree(Degree D)
        {
            if (regdegree == null && D != null)
            {
                regdegree = D;
                return true;
            }

            return false;
        }
    }

    class Degree
    {
        public string degreeName;
        public int degreeDuration;
        public int seats;

        public List<Subject> subjects = new List<Subject>();

        public Degree(string degreeName, int degreeDuration,
                      int seats)
        {
            this.degreeName = degreeName;
            this.degreeDuration = degreeDuration;
            this.seats = seats;

            subjects = new List<Subject>();
        }

        public bool issubjectexists(Subject s)
        {
            foreach (Subject subject in subjects)
            {
                if (subject.subjectCode == s.subjectCode)
                    return true;
            }

            return false;
        }

        public bool addsubjects(Subject S)
        {
            if (S == null || S.creditHours <= 0 ||
                S.subjectfee < 0 || issubjectexists(S))
            {
                return false;
            }

            if (totalch() + S.creditHours <= 20)
            {
                subjects.Add(S);
                return true;
            }

            return false;
        }

        public int totalch()
        {
            int totalch = 0;

            foreach (Subject subject in subjects)
            {
                totalch += subject.creditHours;
            }

            return totalch;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            List<Student> sortedStudentList = new List<Student>();
            List<Degree> programs = new List<Degree>();

            while (true)
            {
                Console.Clear();

                int option = menu();

                if (option == 1)
                {
                    Console.Clear();

                    if (programs.Count == 0)
                    {
                        Console.WriteLine(
                            "Add a degree program first.");
                    }
                    else
                    {
                        Student s = takeInputForStudent(programs);
                        students.Add(s);

                        Console.WriteLine(
                            "\nStudent application added successfully.");
                    }

                    pause();
                }
                else if (option == 2)
                {
                    Console.Clear();

                    Degree d = takeInputForDegree();
                    programs.Add(d);

                    Console.WriteLine(
                        "\nDegree program added successfully.");

                    pause();
                }
                else if (option == 3)
                {
                    Console.Clear();

                    sortedStudentList = sortStudentsByMerit(students);

                    giveAdmission(sortedStudentList, programs);

                    printStudents(sortedStudentList);

                    pause();
                }
                else if (option == 4)
                {
                    Console.Clear();

                    viewRegisteredStudents(students);

                    pause();
                }
                else if (option == 5)
                {
                    Console.Clear();

                    viewStudentInDegree(students);

                    pause();
                }
                else if (option == 6)
                {
                    Console.Clear();

                    registerSubjects(students);

                    pause();
                }
                else if (option == 7)
                {
                    Console.Clear();

                    calculateFee(students);

                    pause();
                }
                else if (option == 8)
                {
                    Console.WriteLine("Program closed.");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option.");
                    pause();
                }
            }
        }

        // Menu

        static int menu()
        {
            Console.WriteLine("\n===== UNIVERSITY ADMISSION SYSTEM =====");
            Console.WriteLine("1. Apply for Admission");
            Console.WriteLine("2. Add Degree Program");
            Console.WriteLine("3. Generate Merit List and Give Admission");
            Console.WriteLine("4. View Registered Students");
            Console.WriteLine("5. View Students in a Specific Degree");
            Console.WriteLine("6. Register Subjects");
            Console.WriteLine("7. Generate Fee");
            Console.WriteLine("8. Exit");

            return ReadInt("Enter your option: ");
        }

        static void pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Input helper methods

        static string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);
                string value = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();

                Console.WriteLine("Input cannot be empty.");
            }
        }

        static int ReadInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Enter a valid integer.");
            }
        }

        static double ReadDouble(string message)
        {
            double value;

            while (true)
            {
                Console.Write(message);

                if (double.TryParse(Console.ReadLine(), out value)
                    && !double.IsNaN(value)
                    && !double.IsInfinity(value))
                {
                    return value;
                }

                Console.WriteLine("Enter a valid number.");
            }
        }

        // Option 1: Apply for admission

        static Student takeInputForStudent(List<Degree> programs)
        {
            string name = ReadText("Enter student name: ");

            int age;

            do
            {
                age = ReadInt("Enter age: ");

                if (age <= 0)
                    Console.WriteLine("Age must be positive.");

            } while (age <= 0);

            double matricMarks;

            do
            {
                matricMarks = ReadDouble(
                    "Enter matric marks out of 1100: ");

                if (matricMarks < 0 || matricMarks > 1100)
                    Console.WriteLine("Marks must be between 0 and 1100.");

            } while (matricMarks < 0 || matricMarks > 1100);

            double fscMarks;

            do
            {
                fscMarks = ReadDouble(
                    "Enter FSC marks out of 1200: ");

                if (fscMarks < 0 || fscMarks > 1200)
                    Console.WriteLine("Marks must be between 0 and 1200.");

            } while (fscMarks < 0 || fscMarks > 1200);

            float ecatMarks;

            do
            {
                double marks = ReadDouble(
                    "Enter ECAT marks out of 400: ");

                if (marks >= 0 && marks <= 400)
                {
                    ecatMarks = (float)marks;
                    break;
                }

                Console.WriteLine("Marks must be between 0 and 400.");

            } while (true);

            Console.WriteLine("\nAvailable Degree Programs:");

            for (int i = 0; i < programs.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {programs[i].degreeName}");
            }

            int count;

            do
            {
                count = ReadInt(
                    "Enter number of preferences (1 to "
                    + programs.Count + "): ");

            } while (count < 1 || count > programs.Count);

            List<Degree> preferences = new List<Degree>();

            while (preferences.Count < count)
            {
                int choice = ReadInt(
                    "Enter preference "
                    + (preferences.Count + 1) + ": ");

                if (choice < 1 || choice > programs.Count)
                {
                    Console.WriteLine("Invalid program number.");
                    continue;
                }

                Degree selected = programs[choice - 1];

                if (preferences.Contains(selected))
                {
                    Console.WriteLine(
                        "You already selected this program.");
                    continue;
                }

                preferences.Add(selected);
            }

            return new Student(name, age, matricMarks,
                               fscMarks, ecatMarks, preferences);
        }

        // Option 2: Add degree and subjects

        static Degree takeInputForDegree()
        {
            string name = ReadText("Enter degree name: ");

            int duration;

            do
            {
                duration = ReadInt(
                    "Enter degree duration in years: ");

            } while (duration <= 0);

            int seats;

            do
            {
                seats = ReadInt("Enter available seats: ");

            } while (seats <= 0);

            Degree d = new Degree(name, duration, seats);

            int numberOfSubjects;

            do
            {
                numberOfSubjects = ReadInt(
                    "Enter number of subjects to add: ");

            } while (numberOfSubjects < 0);

            for (int i = 0; i < numberOfSubjects; i++)
            {
                Console.WriteLine("\nSubject " + (i + 1));

                string subjectName =
                    ReadText("Enter subject name: ");

                int code = ReadInt("Enter subject code: ");

                string type =
                    ReadText("Enter subject type: ");

                int creditHours;

                do
                {
                    creditHours = ReadInt("Enter credit hours: ");

                } while (creditHours <= 0);

                double fee;

                do
                {
                    fee = ReadDouble("Enter subject fee: ");

                } while (fee < 0);

                Subject s = new Subject(
                    subjectName, code, type, creditHours, fee);

                if (d.addsubjects(s))
                {
                    Console.WriteLine("Subject added successfully.");
                }
                else
                {
                    Console.WriteLine(
                        "Subject rejected: duplicate code or " +
                        "20-credit-hour limit exceeded.");

                    i--;
                }
            }

            return d;
        }

        // Option 3: Sort by merit

        static List<Student> sortStudentsByMerit(
            List<Student> students)
        {
            foreach (Student s in students)
            {
                s.calculateMerit();
            }

            return students
                .OrderByDescending(s => s.merit)
                .ToList();
        }

        // Option 3: Allocate seats by merit and preferences

        static void giveAdmission(List<Student> sortedStudents,
                                  List<Degree> programs)
        {
            Dictionary<Degree, int> admittedCount =
                new Dictionary<Degree, int>();

            foreach (Degree d in programs)
            {
                admittedCount[d] = 0;
            }

            // Count already admitted students so seats
            // are not allocated more than once.
            foreach (Student s in sortedStudents)
            {
                if (s.regdegree != null)
                {
                    admittedCount[s.regdegree]++;
                }
            }

            foreach (Student s in sortedStudents)
            {
                if (s.regdegree != null)
                    continue;

                foreach (Degree d in s.preferences)
                {
                    if (admittedCount[d] < d.seats)
                    {
                        if (s.regstudegree(d))
                        {
                            admittedCount[d]++;
                            break;
                        }
                    }
                }
            }

            Console.WriteLine(
                "\nMerit list generated and admissions processed.");
        }

        static void printStudents(List<Student> students)
        {
            Console.WriteLine("\n===== MERIT LIST =====");

            int rank = 1;

            foreach (Student s in students)
            {
                string degree = s.regdegree == null
                    ? "Not Admitted"
                    : s.regdegree.degreeName;

                Console.WriteLine(
                    $"{rank}. {s.name} | Merit: {s.merit:F2} | "
                    + $"Degree: {degree}");

                rank++;
            }
        }

        // Option 4: View admitted students

        static void viewRegisteredStudents(List<Student> students)
        {
            Console.WriteLine("\n===== ADMITTED STUDENTS =====");

            bool found = false;

            foreach (Student s in students)
            {
                if (s.regdegree != null)
                {
                    Console.WriteLine(
                        $"{s.name} | {s.regdegree.degreeName}");

                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("No students admitted yet.");
        }

        // Option 5: View students in a particular degree

        static void viewStudentInDegree(List<Student> students)
        {
            string degreeName = ReadText("Enter degree name: ");

            bool found = false;

            foreach (Student s in students)
            {
                if (s.regdegree != null &&
                    string.Equals(
                        s.regdegree.degreeName,
                        degreeName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(
                        $"{s.name} | Merit: {s.merit:F2}");

                    found = true;
                }
            }

            if (!found)
                Console.WriteLine(
                    "No admitted students found in this degree.");
        }

        // Option 6: Register subjects

        static void registerSubjects(List<Student> students)
        {
            string name = ReadText("Enter student name: ");

            Student s = students.FirstOrDefault(
                x => string.Equals(
                    x.name, name,
                    StringComparison.OrdinalIgnoreCase));

            if (s == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            if (s.regdegree == null)
            {
                Console.WriteLine(
                    "Student has not been admitted yet.");
                return;
            }

            Console.WriteLine(
                "\nEnrolled Degree: " + s.regdegree.degreeName);

            Console.WriteLine("\nAvailable Subjects:");

            foreach (Subject sub in s.regdegree.subjects)
            {
                Console.WriteLine(
                    $"Name: {sub.subjectName} | "
                    + $"Code: {sub.subjectCode} | "
                    + $"Credit Hours: {sub.creditHours} | "
                    + $"Fee: {sub.subjectfee}");
            }

            int code = ReadInt(
                "\nEnter subject code to register: ");

            Subject selected = s.regdegree.subjects.FirstOrDefault(
                x => x.subjectCode == code);

            if (selected == null)
            {
                Console.WriteLine(
                    "This subject does not belong to the enrolled degree.");
                return;
            }

            if (s.regsubjects(selected))
            {
                Console.WriteLine(
                    "Subject registered successfully.");

                Console.WriteLine(
                    "Total credit hours: " + s.getcredithours());
            }
            else
            {
                Console.WriteLine(
                    "Registration failed. The subject may already " +
                    "be registered or the 9-credit-hour limit " +
                    "may be exceeded.");
            }
        }

        // Option 7: Generate fees

        static void calculateFee(List<Student> students)
        {
            Console.WriteLine("\n===== STUDENT FEES =====");

            foreach (Student s in students)
            {
                if (s.regdegree == null)
                    continue;

                Console.WriteLine("\nStudent: " + s.name);

                Console.WriteLine(
                    "Degree: " + s.regdegree.degreeName);

                if (s.regsubject.Count == 0)
                {
                    Console.WriteLine(
                        "No subjects registered. Fee: 0");
                    continue;
                }

                foreach (Subject sub in s.regsubject)
                {
                    Console.WriteLine(
                        $"{sub.subjectName} | "
                        + $"Credit Hours: {sub.creditHours} | "
                        + $"Fee: {sub.subjectfee}");
                }

                Console.WriteLine(
                    "Total Credit Hours: " + s.getcredithours());

                Console.WriteLine(
                    "Total Fee: " + s.getfee());
            }
        }
    }
}
