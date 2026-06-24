using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.TaxAndRevenue
{
   public class ChildBooking:CommonProp
    {
        public int BookingCatId { get; set; }
        public string BookingCat { get; set; }
        public int ChildBookingPolId { get; set; }
        public string ChildBookingPolIds { get; set; }
        public string AgeRange { get; set; }
        public int AgeFrom { get; set; }
        public int AgeTo { get; set; }
        public decimal DiscountPercnt { get; set; }
        public string Description { get; set; }
        public List<ChildBooking> xmldata { get; set; }

    }
}
