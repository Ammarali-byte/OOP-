using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.User
{
    internal class UserModel
    {
        public string Name;
        public string Password;
        public string Cnic;
        public string email;
        public string phone;
        public string address;
        public UserModel(string Name ,String Password, String Cnic,string email , string phone , string address)
        {
            this.Name = Name;
            this.Password = Password;
            this.Cnic = Cnic;
            this.email = email;
            this.phone = phone;
            this.address = address;

        }
        
        public override string ToString()
        {
            return $"{Name},{Password},{Cnic},{email},{phone},{address}";
        }
    }
}
