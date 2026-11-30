
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Problem1
{
    class Program
    {
        static void Main(string[] args)
        {
            AbsoluteGradedClass p1c1 = new AbsoluteGradedClass("Software Engineering", 85, 'A');

            AbsoluteGradedClass p1c2 = new AbsoluteGradedClass("Database Management", 75, 'B');
            GradedCourse p1c3 = new GradedCourse( "Programming Fundamentals", 10);

            GradedCourse p1c4 = new GradedCourse("Algorithms and Data Structures", 7);

            Project project1 = new Project(p1c1, p1c2, p1c3, p1c4);


            AbsoluteGradedClass p2c1 =new AbsoluteGradedClass( "Research Methods", 70, 'B');

            AbsoluteGradedClass p2c2 =new AbsoluteGradedClass("Literature Review", 80, 'A');

            GradedCourse p2c3 =new GradedCourse("Statistical Analysis", 12);

            GradedCourse p2c4 =new GradedCourse("Research Findings Presentation", 10);

            Project project2 = new Project(p2c1, p2c2, p2c3, p2c4);



            Console.WriteLine("Project 1: Software Development Project");
            if (project2.Passed())
            {
                Console.WriteLine("Project Passed");

            }
            else
            {
                Console.WriteLine("Project Failed");

            }

            Console.WriteLine("\nProject 2: Research Project");

            if (project2.Passed())
            {
                Console.WriteLine("Project Passed");

            }
            else
            {
                Console.WriteLine("Project Failed");

            }
        }
    }

    internal class AbsoluteGradedCourse
    {
    }

    public class AbsoluteGradedClass
    {
        private string CourseName;
        private double Marks;
        private char Grade;
        public AbsoluteGradedClass(string courseName, double marks, char grade)
        {
            CourseName = courseName;
            Marks = marks;
            Grade = grade;
        }

        public void setCourseName(string courseName)
        {
            this.CourseName = courseName;
        }
        public void setMarks(double Marks)
        {
            this.Marks = Marks;
        }
        public void setGrade(char Grade)
        {
            this.Grade= Grade;
        }
        public string getCourseName()
        {
            return this.CourseName;
        }
        public double getMarks()
        {
            return this.Marks;
        }
        public char getGrade()
        {
            return this.Grade;
        }
        public bool Passed()
        {
            return Grade == 'A' || Grade == 'B';
        }


    }
   public  class GradedCourse
    {
        public string CourseName;
        public int Grade;
        public GradedCourse(string CourseName , int Grade)
        {
            this .CourseName = CourseName;
            this .Grade = Grade;
        }
        public void setGrade(char Grade)
        {
            this.Grade = Grade;
        }
        public int getGrade()
        {
            return this.Grade;
        }
        public void setCourseName(string courseName)
        {
            this.CourseName = courseName;
        }
        public string getCourseName()
        {
            return this.CourseName;
        }
        public bool Passed()
        {
            return Grade >= 2;
        }
    }
    public class Project
    {
        private AbsoluteGradedClass course1;
        private AbsoluteGradedClass course2;
        private GradedCourse course3;
        private GradedCourse course4;
        public Project( AbsoluteGradedClass c1, AbsoluteGradedClass c2, GradedCourse c3, GradedCourse c4)
        {
            course1 = c1;
            course2 = c2;
            course3 = c3;
            course4 = c4;
        }

        public bool Passed()
        {
            int count = 0;

            if (course1.Passed())
                count++;

            if (course2.Passed())
                count++;

            if (course3.Passed())
                count++;

            if (course4.Passed())
                count++;

            return count >= 3;
        }
    }


}
