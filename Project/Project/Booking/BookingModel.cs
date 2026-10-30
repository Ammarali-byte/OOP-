using Project.Room;
using Project.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Booking
{
    internal class BookingModel
    {
       
        public String Date;
        public String Month;
        public String Year;
        public List<RoomModel> BookedRooms;
        public UserModel user;
        // parameterized constructur making booking object 
        public BookingModel(string Date, String Month,String Year  , UserModel user, List<RoomModel> BookedRooms)
        {
            this.Date = Date;
            this.Month = Month;
            this.Year = Year;
            this.BookedRooms = BookedRooms;
            this.user = user;
        }
        public override string ToString()
        {
            // converting to string by semicolon separated for each room detail so that can be accessed easily from booking file
            string roomStr = "";
            for (int i = 0; i < BookedRooms.Count; i++)
            {
                roomStr += $"{BookedRooms[i].RoomNo},{BookedRooms[i].RoomType},{BookedRooms[i].RoomPrice}";
                if (i < BookedRooms.Count - 1)
                {
                    roomStr += ";";
                }
            }
            return $"{Date},{Month},{Year},{user.Cnic},{roomStr}";
        }

    }
}
