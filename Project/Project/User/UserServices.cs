using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Project.User
{
    internal class UserServices
    {
        UserRepository repo = new UserRepository();
      
           
        public bool SaveUser(UserModel user)
        {
            if (!CheckUser(user))
            {
                repo.SaveUser(user);
                return true;
               
            }
            return false;
        }
        public UserModel Login(string Name , String Password )
        {
            List<UserModel> users = repo.GetUsers();
            foreach(UserModel u in users)
            {
                if(u.Name == Name && u.Password == Password)
                {
                    return u;
                }
            }
            return null;
        }
        private bool CheckUser(UserModel newuser)
        {
            List<UserModel> users = repo.GetUsers();
            foreach (UserModel u in users)
            {
                if (u.Name == newuser.Name && u.Password == newuser.Password)
                {
                    return true;
                }
            }
            return false;
        }
        public List<UserModel> GetAllUsers()
        {
            List<UserModel> users = repo.GetUsers();
            return users;
        }

        
    }
}