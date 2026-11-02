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
        public List<RoomModel> NumericRange(int maximum , int minimum)
        {
            List<RoomModel> rooms = repo.GetAll();
            List<RoomModel> withinRange = new List<RoomModel>();
            foreach(RoomModel ro in rooms)
            {
                if(ro.RoomPrice >= minimum && ro.RoomPrice <= maximum)
                {
                    withinRange.Add(ro);
                }
            }
            return withinRange;
        }
        public List<RoomModel> Category(string cate)
        {
            List<RoomModel> rooms = repo.GetAll();
            List<RoomModel> matchedRooms = new List<RoomModel>();
            foreach(RoomModel r in rooms )
            {
                bool same = false;
                if (r.RoomType.Length == cate.Length)
                {
                    for (int i = 0; i < r.RoomType.Length; i++)
                    {
                        if (r.RoomType[i] == cate[i]||(r.RoomType[i]+ 32) == cate[i] || (r.RoomType[i] - 32) == cate[i])
                        {
                            same = true;
                        }
                    }
                }
                if(same == true )
                {
                    matchedRooms.Add(r);
                }
                
            }
            return matchedRooms;
        }
        public List<RoomModel> partialSearch(string ch)
        {
            List<RoomModel> rooms = repo.GetAll();
            List<RoomModel> matchedRooms = new List<RoomModel>();
            foreach(RoomModel ro in rooms )
            {
                for(int i = 0; i < ro.RoomType.Length; i++)
                {
                    bool matched = false;

                    for (int j = i+1; j < ch.Length ; j++)
                    {
                       
                        if (ro.RoomType[i] == ch[i] || (ro.RoomType[i] -32) == ch[i])
                        {
                            matched = true;
                        }
                        else
                        {
                            matched = false;
                        }

                    }
                    if(matched)
                    {
                        matchedRooms.Add(ro);
                    }
                }
                
            }
            return matchedRooms;
        }
    }
}
