using example1.model;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;

namespace example1.repositries
{
    internal class StudentRepositries
    {
        public readonly string Path = "D:\\work\\student.txt";
        public void save( Student student)
        {
            using (StreamWriter writer = new StreamWriter(Path, true))
            {
                writer.WriteLine(student.ToString());
            }
        } 
        public void saveAll(List<Student> students)
        {
            using (StreamWriter writer = new StreamWriter(Path, false))
            {
                foreach (Student student in students)
                {
                    writer.WriteLine(student.ToString());
                }
            }

        }
        public List<Student>  GetAll()
        {
            List<Student> students= new List<Student>();
            using (StreamReader reader = new StreamReader(Path))
            {
                string record;
                while ((record = reader.ReadLine()) != null)
                {
                    string[] lines = File.ReadAllLines(Path);
                    foreach(string line in lines)
                    {
                        string[] data = line.Split(',');
                        string name = data[0];
                        int age = int.Parse(data[1]);
                        string contact = data[2];
                        
                        Student s1 = new Student(name, age, contact);
                        students.Add(s1);
                    }
                }
            }
          return students;
        }
        public void ClearAll()
        {
            File.WriteAllText(Path,"");
        }
    }
}
