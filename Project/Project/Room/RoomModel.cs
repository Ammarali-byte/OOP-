using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Room
{
    internal class RoomModel
    {
        public int RoomNo;
        public string RoomType;

        public int RoomPrice;
        public RoomModel(int RoomNo, string RoomType, int price)
        {
            this.RoomNo = RoomNo;
            this.RoomType = RoomType;

            this.RoomPrice = price;
        }
        public override string ToString()
        {
            return $"{RoomNo},{RoomType},{RoomPrice}";
        }
    }
}
