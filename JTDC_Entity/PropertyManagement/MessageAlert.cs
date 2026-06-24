using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class MessageAlert : CommonProp
    {
        public int LeasePropertyId { get; set; }
        public string LeasePropertyName { get; set; }
        public int LeaseShopId { get; set; }
        public string LeaseShopName { get; set; }
        public string LesseeName { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string Address { get; set; }
        public int DefaulterStatus { get; set; }
        public string PaymentdDueDate { get; set; }
        public string PaymentDueMonth { get; set; }

    }
}
