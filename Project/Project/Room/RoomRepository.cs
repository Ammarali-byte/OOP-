using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Room
{
    internal class RoomRepository
    {
        private readonly string Path = "D:\\work\\Project\\Project\\Room.txt";
        public void write(RoomModel room)
        {

            using (StreamWriter writer = new StreamWriter(Path, true))
            {
                writer.WriteLine(room.ToString());
            }
        }
        public void SaveAll(List<RoomModel> rooms)
        {
            using (StreamWriter writer = new StreamWriter(Path, false))
            {
                foreach (RoomModel room in rooms)
                {
                    writer.WriteLine(room.ToString());
                }
            }
        }
        public List<RoomModel> GetAll()
        {
            List<RoomModel> rooms = new List<RoomModel>();
            using (StreamReader reader = new StreamReader(Path))
            {
                string[] record = File.ReadAllLines(Path);
                foreach (string r in record)
                {
                    string[] data = r.Split(',');
                    if (data.Length < 3) continue;
                    int RoomNo = int.Parse(data[0]);
                    string RoomType = data[1];
                    int price = int.Parse(data[2]);
                    RoomModel room = new RoomModel(RoomNo, RoomType, price);
                    rooms.Add(room);
                }
            }
            return rooms;
        }
    }
}
