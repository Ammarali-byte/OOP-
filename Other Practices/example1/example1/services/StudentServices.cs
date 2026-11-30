using example1.model;
using example1.repositries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace example1.services
{
    internal class StudentServices
    {
        public readonly StudentRepositries repositry = new StudentRepositries();
        public void AddStudent(Student stu)
        {
            repositry.GetAll();
            repositry.save(stu);
        }
        public List<Student> GetAllStudents()
        {
            return repositry.GetAll();
        }
        public Student Searchstudentbyname(String name )
        {
           List<Student> student =  repositry.GetAll();
            foreach(Student stu in student)
            {
                if(stu.studentName == name)
                {
                    return stu;
                   
                }
            }
            return null;
        }
        public bool Studenttodelete(String name)
        {
            List<Student> student = repositry.GetAll();
            Student todelete = null;
            foreach (Student stu in student)
            {
                if (stu.studentName == name)
                {
                    todelete = stu;
                    break;
                }
            }
            if(todelete != null)
            {
                student.Remove(todelete);
                repositry.saveAll(student);
                return true;
            }
            else
            {
                return false;
            }

        }
        public void ClearAllStudents()
        {
            repositry.ClearAll();
        }

    }
}
