using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
   public class CustomerReviewE:CommonProp
    {
      // public string Action { get; set; }
       public int ReviewId { get; set; }
       public int HotelId { get; set; }
       public int CustomerId { get;set;}
       public string CustomerNm { get; set; }
       public string TitleReview { get; set; }
       public string Review { get; set; }
       public string HotelNm { get; set; }
       public string ImgNm { get; set; }
       public string ReviewImgPath { get; set; }
       public string PflImgPath { get; set; }
       public Boolean DeleteFlag { get; set; }
       public int Rating { get; set; }
       public int Status { get; set; }
       public int ApproveSts { get; set; }
       public int RejectSts { get; set; }
       public string TakeActionDate { get; set; }
       public string Remark { get; set; }
       public int intEntityType { get; set; }
       public List<CustomerReviewEImg> Listimg { get; set; }
       public int intUserType { get; set; }
       public string MobileNo { get; set; }
     //  public int CreatedBy { get;set;}

      
    }
   public class CustomerReviewEImg
   {
       public int ReviewId { get; set; }
       public string ImgNm { get; set; }
   }
}
