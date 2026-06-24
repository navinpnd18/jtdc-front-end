using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class BlockHotelRoom
    {
        public string Action { get; set; }
        public int PropertyID { get; set; }
        public string PropertyName { get; set; }
        public int RoomType { get; set; }
        public string RoomTypeName { get; set; }
        public int NoOfRooms { get; set; }
        public int BlockRooms { get; set; }
        public int ReleaseID { get; set; }
        public string ReleaseIDs { get; set; }
        public string ReleaseDate { get; set; }
        public int ReleaseRooms { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public string BlockFromDate { get; set; }
        public string BlockToDate { get; set; }
        public string Remarks { get; set; }
        public int BlockRoomID { get; set; }
        public int SlNo { get; set; }
    }
}
