using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Project.Room;
using Project.User;

namespace Project.Booking
{
    internal class BookingUI
    {
       private BookingServices bookingServices = new BookingServices();
        
        public void AddBooking(UserModel User)
        {
            Console.WriteLine("Enter the date For Your Booking ");
            string Date = Console.ReadLine();
            Console.WriteLine("Enter the Month For Your Booking ");
            string Month = Console.ReadLine();
            Console.WriteLine("Enter the Year For Your Booking ");
            string Year = Console.ReadLine();
            if(!IsValidDate(Date,Month,Year))
            {
                Console.WriteLine("Date entered wrong please try again");
                return;
            }
            List<RoomModel> AvailableRooms = bookingServices.GetAvailableRoomsOnDate(Date, Month, Year);
            Console.WriteLine("Available Rooms on date {0}-{1}-{2}: ", Date, Month, Year);
            List<RoomModel> RoomBooked = new List<RoomModel>();
            foreach (RoomModel room in AvailableRooms)
            {
                Console.WriteLine($"RoomNo : {room.RoomNo}||RoomType : {room.RoomType}||Price : {room.RoomPrice}");
            }
            Console.WriteLine("How many rooms you want to book ?");
            int numberOfRooms = int.Parse(Console.ReadLine());
            if(numberOfRooms == 0)
            {
                return;
            }
            for(int i = 0; i < numberOfRooms; i++)
            {
                RoomModel roomtobook = null;
                Console.WriteLine("Enter the Room Number you want to book : ");
                int roomNo = int.Parse(Console.ReadLine());
                foreach(RoomModel room in AvailableRooms)
                {
                    if (room.RoomNo == roomNo)
                    {
                        roomtobook = room;
                        if(AvailableRooms.Contains(roomtobook))
                        {
                            AvailableRooms.Remove(roomtobook);
                            RoomBooked.Add(roomtobook);
                            Console.WriteLine("Room No{0} Booked Successfully", roomtobook.RoomNo);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Room is Already Booked  Kindly Choose Rooms From Available Rooms.");
                        }
                        
                    }
                }
               
            }
            BookingModel booking = new BookingModel(Date,Month,Year,User,RoomBooked);
            bookingServices.AddBooking(booking);
        }
        public void CheckMyBookings(UserModel user)
        {
           List<BookingModel> mybookings = bookingServices.CheckMyBooking(user);
            DisplayBookings(mybookings);
           
        }
        public void CheckAllBookings()
        {
            List<BookingModel> allbookings = bookingServices.GetAllBooking();
            foreach(BookingModel b in allbookings)
            {
                Console.WriteLine($"UserName :{b.user.Name}|| Rooms Booked by this person on ");
                Console.WriteLine($"{b.Date}/{b.Month}/{b.Year}");
                foreach (RoomModel r in b.BookedRooms)
                {
                    Console.WriteLine($"Room No:{r.RoomNo}||RoomType:{r.RoomType} ");
                }
            }
        }
        private void DisplayBookings(List<BookingModel> bookings)
        {
            Console.WriteLine("Your Bookings are:");
            foreach (BookingModel b in bookings)
            {
                Console.WriteLine($"{b.Date}/{b.Month}/{b.Year}");
                Console.WriteLine("Rooms Booked ");
                foreach(RoomModel r in b.BookedRooms)
                {
                    Console.WriteLine($"Room No:{r.RoomNo}||RoomType:{r.RoomType} ");
                }
            }
        }
        public void CheckBookingOnDate()
        {
            Console.WriteLine("Enter the date to check for Bookings ");
            string Date = Console.ReadLine();
            Console.WriteLine("Enter the Month to check For  Bookings ");
            string Month = Console.ReadLine();
            Console.WriteLine("Enter the Year to check For  Bookings ");
            string Year = Console.ReadLine();
            if (!IsValidDate(Date, Month, Year))
            {
                Console.WriteLine("Date entered wrong please try again");
                return;
            }
            List<BookingModel> BookingsOnDate = bookingServices.GetBookingsOnDate(Date, Month, Year);
            foreach(BookingModel b in BookingsOnDate)
            {
                Console.WriteLine($"UserName:{b.user.Name}");
                Console.WriteLine("Rooms Booked ");
                foreach (RoomModel r in b.BookedRooms)
                {
                    Console.WriteLine($"Room No:{r.RoomNo}||RoomType:{r.RoomType} ");
                }
            }
        }
       
        private bool IsValidDate(string Date, string Month, string Year)
        {
            if (Date.Length == 0 || Month.Length == 0 || Year.Length == 0 ||
                Date.Length > 2 || Month.Length > 2 || Year.Length > 4)
            {
                return false;
            }

            for (int i = 0; i < Date.Length; i++)
            {
                if (Date[i] < 48 || Date[i] > 57)
                    return false;
            }
            for (int i = 0; i < Month.Length; i++)
            {
                if (Month[i] < 48 || Month[i] > 57)
                    return false;
            }

            for (int i = 0; i < Year.Length; i++)
            {
                if (Year[i] < 48 || Year[i] > 57)
                    return false;
            }

            int day = int.Parse(Date);
            int month = int.Parse(Month);
            int year = int.Parse(Year);

            if (month < 1 || month > 12 || year < 1)
            {
                return false;
            }

            int maxDays = 31;

            if (month == 4 || month == 6 || month == 9 || month == 11)
            {
                maxDays = 30;
            }
            else if (month == 2)
            {
                if (year % 400 == 0 ||
                    (year % 4 == 0 && year % 100 != 0))
                {
                    maxDays = 29;
                }
                else
                {
                    maxDays = 28;
                }
            }

            if (day < 1 || day > maxDays)
            {
                return false;
            }


            return true;
        }

    }
}
