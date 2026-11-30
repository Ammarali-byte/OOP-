using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }

        public class University
        {
            public string UniversityName;
            public string UniversityAddress;
            public void UniversityDetails()
            {
                Console.WriteLine($"University Details : Name : {UniversityName}, Address : {UniversityAddress}");
            }
        }
        public class Student:University
        {
            //public string name;
            //public int contact;
            //public string department;
            //public string displayStudentDetails()
            //{
            //    return $"Student Details : Name : {name}, Contact : {contact}, Department : {department}";
            //}
            Student Obj1 = new Student();
            

        }

    }
}
