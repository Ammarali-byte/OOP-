using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Room
{
    internal class RoomServices
    {
        public readonly RoomRepository repo = new RoomRepository();

        public void AddRoom(RoomModel room)
        {
           repo.write(room);
        }
        public List<RoomModel> GetRooms()
        {
            List<RoomModel> rooms = repo.GetAll();
            return rooms;
        }
        public bool RoomFound(int RoomNo)
        {
            List<RoomModel> rooms = repo.GetAll();
            foreach (var room in rooms)
            {
                if (room.RoomNo == RoomNo)
                {
                    return true;
                }
            }
            return false;
        }
        public bool UpdateRoom(RoomModel newRoom)
        {
            List<RoomModel> rooms = repo.GetAll();
            bool found = false;

            foreach (var room in rooms)
            {
               
                if (room.RoomNo == newRoom.RoomNo)
                {
                    room.RoomType = newRoom.RoomType;
                    room.RoomPrice = newRoom.RoomPrice;
                    found = true;
                    break;
                }
            }

            if (found)
            {
                repo.SaveAll(rooms);
                return true;
            }

            return false;
        }
    }
}
