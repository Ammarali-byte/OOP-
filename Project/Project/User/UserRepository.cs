using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Project.User
{
    internal class UserRepository
    {
        public readonly string Path = "D:\\work\\Project\\Project\\User.txt";
        public void SaveUser(UserModel u)
        {
            
            using (StreamWriter sw = new StreamWriter(Path, true))
            {
                sw.WriteLine(u.ToString());
            }
        }
        public void SaveAll(List<UserModel> users)
        {
            using (StreamWriter sw = new StreamWriter(Path, false))
            {
                foreach (UserModel u in users)
                {
                    sw.WriteLine(u.ToString());
                }
            }
        }
        public List<UserModel>  GetUsers()
        {
           List<UserModel> users = new List<UserModel>();
          using(StreamReader reader = new StreamReader(Path))
            {
                if (!File.Exists(Path))
                {
                    return users;   // empty list, for project to handle for not to crash
                }
                string[] record = File.ReadAllLines(Path);
                foreach(String r in record)
                {
                    string[] data = r.Split(',');
                    string name = data[0];
                    string password = data[1];
                    string cnic = data[2];
                    string email = data[3];
                    string phone = data[4];
                    string address = data[5];
                    UserModel user = new UserModel(name, password, cnic, email, phone, address);
                    users.Add(user);
                }
            }
           return users;
        }
            

    }
}
