using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem2
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }
    public class course
    {
        private string CourseName;
        public void setCourseName(string CourseName)
        {
            this.CourseName = CourseName;
        }
        public string getCourseName()
        {
            return this.CourseName;
        }
        public course(string courseName)
        {
            CourseName = courseName;
        }
        public  virtual  bool Passed()
        {
            return false;
        }
    }
    public class AbsoluteGradedCourse : course
    {
        private int Marks;
        private int Grade;
        public AbsoluteGradedCourse(string Name , int Marks, int Grade) : base(Name)
        {
            this . Marks = Marks;
            this .Grade = Grade;
        }
        public void SetMarks(int Marks)
        {
            this.Marks = Marks;
        }
        public void setGrade(int Grade)
        {
            this.Grade = Grade;
        }
        public override bool Passed()
        {
            return Grade >= 2;
        }
    }
    public class GradedCourse : course
    {
        private  int Grade ;
        public void setGrade( int Grade )
        {
            this.Grade = Grade;
        }
        public int GetGrade()
        {
            return this.Grade;
        }
        public GradedCourse(string Name , int Grade):
            base(Name)
        {
            this.Grade = Grade;
        }
        public override bool Passed()
        {
            return (this.Grade >= 2);
        }

    }
    class Project
    {
        private List<course> courses;

        public Project()
        {
            courses = new List<course>();
        }

        public void AddCourse(course course)
        {
            courses.Add(course);
        }

        public bool Passed()
        {
            int count = 0;

            foreach (course course in courses)
            {
                if (course.Passed())
                {
                    count++;
                }
            }

            return count >= 3;
        }
    }
}
