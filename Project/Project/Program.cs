using Project.Room;
using Project.User;
using Project.Booking;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class Program
    {
        static BookingUI bookingui = new BookingUI();
        static UserUI userui = new UserUI();
        static RoomUI roomui = new RoomUI();
        
        static void Main(string[] args)
        {
            while (true)
            {
                Clear();
                string input = MainMenu();
                if (input == "1")
                {
                    Clear();
                    while(true)
                    {
                        Clear();
                        Console.WriteLine("1-Login as Admin");
                        Console.WriteLine("2-Login as User");
                        Console.WriteLine("3-Exit");
                        Console.WriteLine("Enter your Option ");
                        string option = Console.ReadLine();
                        if (option == "1")
                        {
                            Clear();
                            if (AdminLogin())
                            {
                                Clear();
                                Console.WriteLine("Logged in Successfully ");
                                AdminMenu();
                            }
                            else
                            {
                                Console.WriteLine("Invalid Credientials ");
                                Read();
                                continue;
                            }
                            
                        }
                        else if (option == "2")
                        {
                            Clear();
                            UserModel user = userui.Login();
                            if (user != null)
                            {
                                UserMenu(user);
                            }
                            
                        }
                        else if (option == "3")
                        {
                            Clear();
                            Console.WriteLine("Returning back to main menu");
                            Read();
                            break;
                        }
                        else
                        {
                            Clear();
                            Console.WriteLine("Invalid option choosed ");
                            Read();
                            continue;
                        }
                    }
                    
                  
                }
                else if (input == "2")
                {
                    Clear();
                    userui.AddUser();
                    
                }
                else if (input == "3")
                {
                    Clear();
                    Console.WriteLine("Exiting the system ");
                    Read();
                    break;
                }
                else
                {
                    Clear();
                    Console.WriteLine("Invalid option choosed ");
                    continue;
                }

            }


        }
        public static string MainMenu()
        {
            Console.WriteLine("==========RESORT MANAGEMENT SYSTEM==========");
            Console.WriteLine("1-LOG-IN");
            Console.WriteLine("2-Don't have an account Register here ");
            Console.WriteLine("3- Exit the system");
            Console.WriteLine("Enter your Choice ");
            string input = Console.ReadLine();
            return input;
        }
        public static void Clear()
        {
            Console.Clear();
        }
        public  static void Read()
        {
            Console.WriteLine("Enter any key to continue ");
            Console.ReadKey();
        }
       
        public static void UserMenu(UserModel user)
        {
            while (true)
            {
                Clear();
                Console.WriteLine("1-Add My Booking ");
                Console.WriteLine("2-Check My Bookings");
                Console.WriteLine("3-Exit");
                Console.WriteLine("Enter your Option ");
                string option = Console.ReadLine();
                if (option == "1")
                {
                    Clear();
                    bookingui.AddBooking(user);
                    Read();
                }
                else if (option == "2")
                {
                    Clear();
                    bookingui.CheckMyBookings(user);
                    Read();
                }
                else if (option == "3")
                {
                    Clear();
                    Console.WriteLine("Returning  back");
                    Read();
                    break;
                }
                else
                {
                    Clear();
                    Console.WriteLine("Invalid Option choosed");
                    Read();
                    continue;
                }
            }
        }
        public static void AdminMenu()
        {
            while (true)
            {
                Clear();
                Console.WriteLine("1-Add Room ");
                Console.WriteLine("2-Check All Bookings");
                Console.WriteLine("3-Check All Rooms");
                Console.WriteLine("4-Edit Room");
                Console.WriteLine("5-Check ALl Users");
                Console.WriteLine("6-Check All Bookings on Date");
                Console.WriteLine("0-Exit");
                Console.WriteLine("Enter your Option ");
                string option = Console.ReadLine();
                if (option == "1")
                {
                    Clear();
                    roomui.AddRoom();
                    Read();
                }
                else if (option == "2")
                {
                    Clear();
                    bookingui.CheckAllBookings();
                    Read();
                }
                else if(option == "3")
                {
                    Clear();
                    roomui.DisplayRooms();
                    Read();
                }
                else if (option == "4")
                {
                    Clear();
                    roomui.UpdateRoom();
                    Read();
                }
                else if (option == "5")
                {
                    Clear();
                    userui.GetAllUsers();
                    Read();
                }
                else if (option == "6")
                {
                    Clear();
                    bookingui.CheckBookingOnDate();
                    Read();
                }
              
                else if (option == "0")
                {
                    Clear();
                    Console.WriteLine("Returning  back");
                    Read();
                    break;
                }
                else
                {
                    Clear();
                    Console.WriteLine("Invalid Option choosed");
                    Read();
                    continue;
                }
            }
        }
        public static bool AdminLogin()
        {
            Console.WriteLine("Enter username for admin ");
            string username = Console.ReadLine();
            Console.WriteLine("Enter the password for admin ");
            string password = Console.ReadLine();
            if (username == "admin" && password == "1234")
            {
                return true;

            }
                return false;
            
        }

    }
    
}
