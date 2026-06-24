using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.Customercare
{
   public class FeedbackE :CommonProp
    {
       public int FeedbackId { get; set; }
       public string TokenId { get; set; }
       public string Name { get; set; }
       public string EmailId { get; set; }
       public string Phone { get; set; }
       public string Subjectt { get; set; }
       public string Feedback { get; set; }
     
    }
}
