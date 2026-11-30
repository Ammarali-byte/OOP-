using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Person> p = new List<Person>();
            Student s1 = new Student("Ammar", "leepa", "BSCS", 2026, 105000);
            p.Add(s1);
            Student s2 = new Student("Ali", "lahore", "BSCS", 2026, 105000);
            p.Add(s2);
            Staff s3 = new Staff("Saiqa Iftikhar", "lahore", "Uet Lahore", 400000);
            p.Add(s3);
            Staff s4 = new Staff("Laeeq khan Niazi", "lahore", "Uet Lahore", 400000);
            p.Add(s4);
            foreach(Person pe in p)
            {
                string s = pe.toString();
                Console.WriteLine(s);
            }
        }
    }
    public class Person
    {
        private string Name;
        private string Address;
        public void SetName(string name)
        {
            this.Name = name;
        }
        public void setAddress(string Address)
        {
            this . Address = Address;
        }
        public Person(string Name, String Address)
        {
            this.Name = Name;
            this .Address = Address;
        }
        public string getName(string Name)
        {
            return this.Name;
        }
        public string getAddress()
        {
            return this.Address;
        }
        public  virtual string toString()
        {
            return $"Person[Name = {Name} Address = {Address}]";
        }
    }
    public class Student:Person
    {
        private string Program;
        private int year;
        private double fee;
        public Student(string Name , string Address ,string Program, int year, double fee)
            :base(Name,Address)
        {
            this.Program = Program;
            this .year = year;
            this .fee = fee;
        }
        public void setProgram(string Program)
        {
            this.Program= Program;
        }
        public void setYear(int year)
        {
            this.year = year;
        }
        public void setFee(double fee)
        {
            this.fee = fee;
        }
        public string getProgram()
        {
            return this .Program;
        }
        public int getYear()
        {
            return this.year;
        }
        public double getFee()
        {
            return this.fee;
        }
        public override string  toString()
        {
            return $"[Student[{base.toString()},Program = {Program},Year = {year},fee ={fee} ]";
        }
    }
    public class Staff : Person
    {
        private string School;
        private double Pay; 
        public Staff(string Name, string Address,string School,double Pay) : base(Name, Address)
        {
            this.Pay = Pay;
            this .School = School;
        }
        public void setSchool(string School)
        {
            this.School = School;
        }
        public void setPay(double Pay)
        {
            this.Pay = Pay;
        }
        public string getSchool()
        {
            return this.School;
        }
        public double getPay()
        {
            return this.Pay;
        }
        public override string toString()
        {
            return $"[Staff[{base.toString()},School = {School},Pay = {Pay}]";
        }
    }
}
