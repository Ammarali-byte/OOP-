using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.User
{
    internal class UserUI
    {
        UserServices  services = new UserServices();
        public void AddUser()
        {
            Console.WriteLine("Enter your Name ");
            String Name = Console.ReadLine();
            Console.WriteLine("Enter your Cnic ");
            string Cnic = Console.ReadLine();
            while (!IsCnicValid(Cnic))
            {
                Console.WriteLine("Enter your Valid Cnic ");
                Cnic = Console.ReadLine();
            }
            Console.WriteLine("Enter your email ");
            string email = Console.ReadLine();
            Console.WriteLine("Enter your phone NO ");
            string phone = Console.ReadLine();
            while (!IsPhoneValid(phone))
            {
                Console.WriteLine("Enter your phone No in valid format ");
                phone = Console.ReadLine();
            }
            Console.WriteLine("Enter your address ");
            string address = Console.ReadLine();
            Console.WriteLine("Create Your Passward ");
            string password1 = Console.ReadLine();
            Console.WriteLine("Re-enter Your Passward ");
            string password2 = Console.ReadLine();
            while (password1 != password2)
            {
                Console.WriteLine("Your passwords doesnot match with each other ");
                Console.WriteLine("Re-enter Your Passward ");
                password2 = Console.ReadLine();
            }
            if (Name == null || Name.Trim() == "" || Cnic == null || Cnic.Trim() == "" ||
                email == null || email.Trim() == "" || password1 == null || password1.Trim() == "" ||
                Name.IndexOf(',') >= 0 || Cnic.IndexOf(',') >= 0 || email.IndexOf(',') >= 0 ||
                phone == null || phone.IndexOf(',') >= 0 || address == null || address.IndexOf(',') >= 0)
            {
                Console.WriteLine("User fields cannot be empty or contain commas.");
                return;
            }
            string password = password1;
            UserModel newUser = new UserModel(Name, password, Cnic, email, phone, address);
            if (services.SaveUser(newUser))
            {
                Console.WriteLine("User Added Successfully");

            }
            else
            {
                Console.WriteLine("User Not Added Check you crediantials and try again ");
            }
        }
        public void GetAllUsers()
        {
            List<UserModel> users = services.GetAllUsers();
            foreach(UserModel u in users)
            {
                DisplayUser(u);
            }
        }
        public UserModel Login()
        {    UserModel user = null;
            Console.WriteLine("Enter your Name ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter your Password");
            string password = Console.ReadLine();
            user = services.Login(name, password);
            if (user != null)
            {
                Console.WriteLine("Login Successful");
                Console.WriteLine("Welcome back to our system, {0}", user.Name);

                return user;
            }
            else
            {
                Console.WriteLine("Invalid credentials");
                return null;
            }
        }
        public void DisplayUser(UserModel u)
        {
            Console.WriteLine($"Name:{u.Name}||Cnic:{u.Cnic}||Email:{u.email}||ContactNo:{u.phone}||Address:{u.address}");

        }
        private bool IsCnicValid(string cnic)
        {
            for(int i = 0; i < cnic.Length; i++)
            {
                if(cnic.Length> 13 || cnic.Length < 13)
                {
                    return false;
                }
                if (cnic[i]< 48 || cnic[i] > 57)
                {
                    return false;
                }
                   
            }
            return true;
        }
        private bool IsPhoneValid(string phone)
        {
            for (int i = 0; i < phone.Length; i++)
            {
                if (phone.Length > 11 || phone.Length < 11)
                {
                    return false;
                }
                if (phone[i] < 48 || phone[i] > 57)
                {
                    return false;
                }

            }
            return true;
        }

    }
}
