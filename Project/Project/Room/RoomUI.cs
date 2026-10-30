using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Room
{
    internal class RoomUI
    {
       public readonly RoomServices roomServices = new RoomServices();
        public void AddRoom()
        {
            Console.WriteLine("Enter Room Number:");
            int RoomNo = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Enter Room Type:");
            string RoomType = Console.ReadLine();
            Console.WriteLine("Enter Room Price:");
            int price = int.Parse(Console.ReadLine());
            if (price == 0)
            {
                Console.WriteLine("Room Price should not be zero");
                return;
            }
            RoomModel room = new RoomModel(RoomNo, RoomType, price);
            roomServices.AddRoom(room);
        }
        public void DisplayRooms()
        {
            List<RoomModel> rooms = roomServices.GetRooms();
            foreach (var room in rooms)
            {
                Console.WriteLine($"Room Number: {room.RoomNo}, Room Type: {room.RoomType}, Price: {room.RoomPrice}");
            }
        }
        public void UpdateRoom()
        {
            Console.WriteLine("Enter Room Number to update:");
            int RoomNo = int.Parse(Console.ReadLine());
            if (!roomServices.RoomFound(RoomNo))
            {
                Console.WriteLine("Room not found.");
                return;
            }
            Console.WriteLine("Enter new Room Type:");
            string RoomType = Console.ReadLine();
            Console.WriteLine("Enter new Room Price:");
            int price = int.Parse(Console.ReadLine());
            if(price == 0)
            {
                Console.WriteLine("Room Price should not be zero");
                return;
            }
            RoomModel newRoom = new RoomModel(RoomNo, RoomType, price);
            bool updated = roomServices.UpdateRoom(newRoom);
            if (updated)
            {
                Console.WriteLine("Room updated successfully.");
            }
        }

    }
}
