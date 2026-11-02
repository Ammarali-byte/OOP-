using Project.Room;
using Project.User;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Booking
{
   
    internal class BookingRepository
    {
        private readonly string Path = "D:\\work\\Project\\Project\\Booking.txt";
        public void WriteBooking(BookingModel NewBooking)
        {
            using (StreamWriter sw = new StreamWriter(Path, true))
            {
                sw.WriteLine(NewBooking.ToString());
            }
        }
        public void WriteALlBooking(List<BookingModel> Bookings)
        {
            using (StreamWriter sw = new StreamWriter(Path, false))
            {
                foreach (BookingModel b in Bookings)
                {
                    sw.WriteLine(b.ToString());
                }
            }
        }
        public List<BookingModel> GetAllBooking()
        {
            List<BookingModel> Bookings = new List<BookingModel>();
            using (StreamReader reader = new StreamReader(Path))
            {
                if(!File.Exists(Path))
                {
                    return Bookings;
                }
                string[] record = File.ReadAllLines(Path);
                foreach (String r in record)
                {
                    string[] data = r.Split(',');
                    string Date = data[0];
                    string Month = data[1];
                    string Year = data[2];
                    string Cnic = data[3];
                    UserRepository repo = new UserRepository();
                    List<UserModel> users = repo.GetUsers();
                    UserModel user = null;
                    foreach(UserModel u in users)
                    {
                        if(u.Cnic == Cnic)
                        {
                            user = u;
                        }
                    }
                    List<RoomModel> BookedRooms = new List<RoomModel>();
                    string roomDetails = "";
                    for (int i = 4; i < data.Length; i++)
                    {
                        roomDetails += data[i];

                        if (i < data.Length - 1)
                        {
                            roomDetails += ",";
                        }
                    }
                    string[] roomRecords = roomDetails.Split(';');

                    foreach (string roomRecord in roomRecords)
                    {
                        if (roomRecord.Trim() == "" || roomRecord.Trim() == ",")
                        {
                            continue;
                        }
                        string[] roomData = roomRecord.Split(',');
                        if (roomData[0] == "" || roomData.Length < 3)
                        {
                            continue;
                        }
                        int roomNo = int.Parse(roomData[0]);
                        string roomType = roomData[1];
                        int price = int.Parse(roomData[2]);
                        RoomModel room = new RoomModel(roomNo, roomType, price);
                        BookedRooms.Add(room);
                    }
                    BookingModel Booking = new BookingModel(Date, Month, Year, user, BookedRooms);
                    Bookings.Add(Booking);
                }
            }
            return Bookings;
        }
    }
}
