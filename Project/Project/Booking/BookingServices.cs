using Project.Room;
using Project.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Booking
{
    internal class BookingServices
    {
        private readonly BookingRepository repo = new BookingRepository();
        private readonly RoomServices roomServices = new RoomServices();

        public void AddBooking(BookingModel b)
        {
            repo.WriteBooking(b);

        }
        public List<BookingModel> GetAllBooking()
        {
            return repo.GetAllBooking();
        }
        public List<BookingModel> CheckMyBooking(UserModel user)
        {
            List<BookingModel> UserBookings = new List<BookingModel>();
            List<BookingModel> totalbookings =repo.GetAllBooking();
            foreach(BookingModel b in totalbookings)
            {
                if(b.user != null && b.user.Cnic ==user.Cnic )
                {
                    UserBookings.Add(b);
                }
            }
            return UserBookings;
        }
        
        public List<RoomModel> GetBookedRoomsOnDate(String Date, string Month, string Year)
        {
            List<BookingModel> Bookings = repo.GetAllBooking();
            List<RoomModel> BookedRoomsOnDate = new List<RoomModel>();
            foreach (BookingModel b in Bookings)
            {
                if (b.Date == Date && b.Month == Month && b.Year == Year)
                {
                    foreach (RoomModel room in b.BookedRooms)
                    {
                        BookedRoomsOnDate.Add(room);
                    }
                }
            }
            return BookedRoomsOnDate;
        }
        
        public List<RoomModel> GetAvailableRoomsOnDate(String Date, string Month, string Year)
        {
            List<RoomModel> AllRooms = roomServices.GetRooms();
            List<RoomModel> AvailableRooms = new List<RoomModel>();
            List<RoomModel> BookedRoomsOnDate = GetBookedRoomsOnDate(Date,Month,Year);
            foreach (RoomModel b in AllRooms)
            {
                bool isbooked = false;
                foreach (RoomModel room in BookedRoomsOnDate)
                {
                    
                    if (b.RoomNo == room.RoomNo)
                    {
                        isbooked = true;
                        break;
                    }
                   
                }
                if (isbooked == false)
                {
                    AvailableRooms.Add(b);
                }
            }
            return AvailableRooms;
        }
        public List<BookingModel> GetBookingsOnDate(string Date,string Month,string Year)
        {
            List<BookingModel> Bookings = repo.GetAllBooking();
            List<BookingModel> BookingsOnDate = new List<BookingModel>();
            foreach(BookingModel b in Bookings)
            {
                if(b.Date == Date && b.Month == Month && b.Year == Year)
                {
                    BookingsOnDate.Add(b);
                }
            }
            return BookingsOnDate;
        }
    }
}
