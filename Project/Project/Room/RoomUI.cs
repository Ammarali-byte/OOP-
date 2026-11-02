using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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
            if (price == 0)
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
        public void NumericRanges()
        {
            Console.WriteLine("Enter the maximum Price of your range ");
            int MaxPrice = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the minimum Price of your range ");
            int MinPrice = Convert.ToInt32(Console.ReadLine());
            List<RoomModel> WithinRangeRooms = roomServices.NumericRange(MaxPrice, MinPrice);
            if (WithinRangeRooms == null)
            {
                Console.WriteLine("No Rooms of this category found ");
            }
            foreach (RoomModel r in WithinRangeRooms)
            {

                Console.WriteLine($"Room Number: {r.RoomNo}, Room Type: {r.RoomType}, Price: {r.RoomPrice}");
            }
        }
        public void Category()
        {
            Console.WriteLine("enter the category you want search");
            string category = Console.ReadLine();
            List<RoomModel> rooms = roomServices.Category(category);
            foreach (RoomModel room in rooms)
            {
                Console.WriteLine($"Room Number: {room.RoomNo}, Room Type: {room.RoomType}, Price: {room.RoomPrice}");
            }
            Console.WriteLine("NO more Rooms of this category found ");
        }
        public void partialSearch()
        {
            Console.WriteLine("enter the characters you want search");
            string category = Console.ReadLine();
            List<RoomModel> rooms = roomServices.partialSearch(category);
            foreach (RoomModel room in rooms)
            {
                Console.WriteLine($"Room Number: {room.RoomNo}, Room Type: {room.RoomType}, Price: {room.RoomPrice}");
            }
            Console.WriteLine("NO more Rooms of this category found ");
        }
        public void ImplementAllinone()
        {
            Console.WriteLine("enter the category you want search");
            string category = Console.ReadLine();
            List<RoomModel> rooms = roomServices.Category(category);
            Console.WriteLine("Enter the maximum Price of your range ");
            int MaxPrice = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the minimum Price of your range ");
            int MinPrice = Convert.ToInt32(Console.ReadLine());
            List<RoomModel> WithinRangeRooms = roomServices.NumericRange(MaxPrice, MinPrice);
            Console.WriteLine("enter the characters you want search");
            string categoryai = Console.ReadLine();
            List<RoomModel> roomsa = roomServices.partialSearch(categoryai);
            List<RoomModel> roomsafterefveryfilter = new List<RoomModel>();
            foreach (RoomModel ro in rooms)
            {
                foreach (RoomModel ri in WithinRangeRooms)
                {
                    foreach (RoomModel ru in roomsa)
                    {
                        if (ro.RoomNo == ri.RoomNo && ro.RoomNo == ru.RoomNo)
                        {
                            roomsafterefveryfilter.Add(ro);
                        }
                    }
                }
            }
            foreach(RoomModel ros in roomsafterefveryfilter)
            {
                Console.WriteLine($"Room Number: {ros.RoomNo}, Room Type: {ros.RoomType}, Price: {ros.RoomPrice}");
            }
        }
    }
}
            
  

