using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class CancelHotelBooking
    {
        public string Action { get; set; }
        public int BookingID { get; set; }
        public int BookingType { get; set; }
        public string BookingDate { get; set; }
        public string TransactionNo { get; set; }
        public string RoomType { get; set; }
        public int PropertyID { get; set; }
        public string CustomerName { get; set; }
        public string BookingRefNo { get; set; }
        public string NoOfAdult { get; set; }
        public string NoOfChild { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }
}
