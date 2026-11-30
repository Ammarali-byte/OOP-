using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace example1.model
{
    internal class Student
    {
        public string studentName;
        public int studentAge;
        public string contact;
        public Student(string studentName, int studentAge, string contact)
        {
            this.studentName = studentName;
            this.studentAge = studentAge;
            this.contact = contact;
        }
        public override string ToString()
        {
            return $"{studentName},{studentAge},{contact},";
        }


    }
}
