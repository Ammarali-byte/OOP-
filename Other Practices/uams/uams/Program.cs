using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace uams
{
    class Subject
    {
        public string subjectName;
        public string subjecttype;
        public int subjectCode;
        public int creditHours;
        public double subjectfee;
        public Subject(string subjectName, int sujectCode, string subjecttype, int creditHours, double subjectfee)
        {
            this.subjectName = subjectName;
            this.subjecttype = subjecttype;
            this.subjectCode = sujectCode;
            this.subjectfee = subjectfee;
            this.creditHours = creditHours;
        }


    }
    class Student
    {
        public string name;
        public int age;
        public double matricMarks;
        public double fscMarks;
        public float ecatMarks;
        public double aggri;
        public List<Degree> preferences = new List<Degree>();
        public List<Subject> regsubject = new List<Subject>();
        public Degree regdegree;



        public Student(string name, int age, double matricMarks, double fscMarks, float ecatMarks, List<Degree> preferences)
        {
            this.name = name;
            this.age = age;
            this.matricMarks = matricMarks;
            this.fscMarks = fscMarks;
            this.ecatMarks = ecatMarks;
            this.preferences = preferences;
            regsubject = new List<Subject>();
            this.regdegree = null;
            aggri = 0 ;
        }
        public double calculateMerit()
        {
            aggri = ((fscMarks / 1200) * 40)
                + ((matricMarks / 1100) * 10)
                + ((ecatMarks / 400) * 50);
            return aggri;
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
        public void regsubjects(Subject s)
        {
            if (!regdegree.issubjectexists(s))
            {
                Console.WriteLine("Subject does not belong to your degree.");
                return;
            }
            int credithours = getcredithours();
           foreach (Subject subject in regdegree.subjects)
            {
                if (subject.subjectCode == s.subjectCode)
                {
                    Console.WriteLine("Subject already registered.");
                    return;
                }
            }
            if (credithours + s.creditHours <= 20 && regdegree != null)
            {
                regsubject.Add(s);

            }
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
  
    }
    class Degree
    {
        public string degreeName;
        public int degreeDuration;
        public int seats;
        public List<Subject> subjects = new List<Subject>();
        public Degree(string degreeName, int degreeDuration, int seats)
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
                {
                    return true;
                }

            }
            return false;
        }
        public bool addsubjects(Subject S)
        {
            foreach (Subject subject in subjects)
            {
                if (subject.subjectCode == S.subjectCode)
                {
                    return false;

                }
            }
            subjects.Add(S);
            return true;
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
        static List<Student> students = new List<Student>();
        static List<Degree> programs = new List<Degree>();
        static List<Student> sortedStudentList = new List<Student>();


        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                int option = menu();
                if (option == 1)
                {
                    Console.Clear();
                    applyforadmission();
                    Console.WriteLine("Enter Any key to continue");
                    Console.ReadKey();
                }
                else if (option == 2)
                {
                    Console.Clear();
                    adddegreeprogram();
                    Console.WriteLine("Enter Any key to continue");
                    Console.ReadKey();
                }
                else if (option == 3)
                {
                    Console.Clear();
                    generateMeritList();
                    giveAdmission();
                    printstudents();
                    Console.WriteLine("Enter Any key to continue");
                    Console.ReadKey();
                }
                else if (option == 4)
                {
                    Console.Clear();
                    registeredstudents();
                    Console.WriteLine("Enter Any key to continue");
                    Console.ReadKey();
                }
                else if (option == 5)
                {
                    Console.Clear();
                    registeredstudentsinspecificprogram();
                    Console.WriteLine("Enter Any key to continue");
                    Console.ReadKey();
                }
                else if (option == 6)
                {
                    Console.Clear();
                    Console.WriteLine("Enter Any key to continue");
                    Console.ReadKey();
                }
                else if (option == 7)
                {
                    Console.Clear();
                    Console.WriteLine("Enter Any key to continue");
                    Console.ReadKey();
                }
                else if (option == 8)
                {
                    Console.Clear();
                    Console.WriteLine("Enter Any key to continue");
                    Console.ReadKey();
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Invalid option ");
                    Console.WriteLine("Enter Any key to continue");
                    Console.ReadKey();
                    return;
                }
            }
        }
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
            Console.WriteLine("Enter your option");
            int option = int.Parse(Console.ReadLine());
            return option;
        }
        static void applyforadmission()
        {
            Console.WriteLine("Enter Student Name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Student Age: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Student Matric Marks: ");
            double matricMarks = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Student Fsc Marks: ");
            double fscMarks = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Student Ecat Marks: ");
            float ecatMarks = float.Parse(Console.ReadLine());
            Console.WriteLine("ENter no of preferences: ");
            int noofpreferences = int.Parse(Console.ReadLine());
            List<Degree> preferences = new List<Degree>();
            for (int i = 0; i < noofpreferences; i++)
            {
                viewdegreeprograms();
                Console.WriteLine("Enter preference " + (i + 1) + " : ");
                string preference = Console.ReadLine();
                bool found = false;
                foreach (Degree degree in programs)
                {
                    if (degree.degreeName == preference)
                    {
                        preferences.Add(degree);
                        found = true;
                    }
                   
                }
                if(!found)
                {
                    Console.WriteLine("No such degree found.");
                }

            }
            Student s1 = new Student(name, age, matricMarks, fscMarks, ecatMarks, preferences);
            students.Add(s1);
        }

        static void adddegreeprogram()
        {
            Console.WriteLine("Enter Degree Name: ");
            string degreeName = Console.ReadLine();
            Console.WriteLine("Enter Degree Duration: ");
            int degreeDuration = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Degree Seats: ");
            int seats = int.Parse(Console.ReadLine());
            Degree d1 = new Degree(degreeName, degreeDuration, seats);
            programs.Add(d1);
        }
        static List<Student> generateMeritList()
        {
            foreach (Student student in students)
            {
                student.aggri = student.calculateMerit();
            }
            sortedStudentList = students.OrderByDescending(s => s.aggri).ToList();
            return sortedStudentList;
        }
        static void giveAdmission()
        {
            foreach (Student student in sortedStudentList)
            {
                foreach (Degree preference in student.preferences)
                {
                    if (preference.seats > 0 && student.regdegree == null)
                    {
                       
                        student.regdegree = preference;
                        preference.seats--;
                        break;
                    }
                }
            }
        }
        static void printstudents()
        {
            foreach(Student student in sortedStudentList)
            {
                if (student.regdegree != null)
                {
                    Console.WriteLine(student.name +" Got admission in "+ student.regdegree.degreeName);
                }
                else
                {
                    Console.WriteLine("Bad luck couldn't get admission");
                }
            }
        }
        static void registeredstudents()
        {
            Console.WriteLine("Name\tAge\tMatric Marks\tFsc Marks\tEcat Marks\tAggrigate\tDegree Program ");
            foreach(Student s in  sortedStudentList)
            {
                if(s.regdegree != null)
                {
                    Console.WriteLine(s.name + "\t" + s.age + "\t" + s.matricMarks + "\t" + s.fscMarks + "\t" + s.ecatMarks + "\t" + s.aggri );
                }
            }
        }

        static void registeredstudentsinspecificprogram()
        {
            Console.WriteLine("Enter program name: ");
            string programName = Console.ReadLine();
            Degree p = programs.FirstOrDefault(d => d.degreeName == programName);
            if (p == null)
            {
                Console.WriteLine("No such degree found.");
                return;
            }

            Console.WriteLine("Name\tAge\tMatric Marks\tFsc Marks\tEcat Marks\tAggrigate  ");
            foreach (Student s in sortedStudentList)   
            {
                if (s.regdegree != null && s.regdegree == p)
                {
                    Console.WriteLine(s.name + "\t" + s.age + "\t" + s.matricMarks + "\t" + s.fscMarks + "\t" + s.ecatMarks + "\t" + s.aggri );
                }
            }
        }
        static void viewdegreeprograms()
        {
            Console.WriteLine("DegreeName\tDegreeDuration\t");
            foreach(Degree d in programs)
            {
                Console.WriteLine(d.degreeName + "\t" + d.degreeDuration+"\t");
            }
        }
        

    }
}