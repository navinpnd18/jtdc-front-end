using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.Customercare
{
   public class ComplaintE:CommonProp
    {
       public int    ComplaintId { get; set; }
       public string TokenId { get; set; }
       public int    ComplaintCategoryId { get; set; }
       public string ComplaintCategoryName  { get; set; }
       public string ComplaintName { get; set; }
       public string Gender { get; set; }
       public string Addess { get; set; }
       public string Phone { get; set; }
       public string EmailId { get; set; }
       public int CountryId { get; set; }
       public string CountryName { get; set; }
       public int StateId { get; set; }
       public string StateName { get; set; }
       public int DistId{get;set;}
       public string DistName { get; set; }
       public string ComplaintDt { get; set; }
       public string ComplaintDetail { get; set; }
       //public byte[] Docu { get; set; }
       public string Docu { get; set; }
       public string DocuFilename { get; set; }
       public string DocuFileExtn { get; set; }
       public int StatusId { get; set; }
       public string StatusName { get; set; }
       public string Remark { get; set; }
       public int ActionToBeTakenBy { get; set; }
       public string ActionToBeTaknNm { get; set; }
       public string ActionTakenBy { get; set; }
       public string ActionTakendt { get; set; }
       
   }
   public class ComplainCategory
   {
       public int ComplaintCategoryId { get; set; }
       public string ComplaintCategoryName { get; set; }
   }
   public class ComplainStatus
   {
       public int StatusId { get; set; }
       public string StatusName { get; set; }
       public int ActionToBeTakenBy { get; set; }//-------------------------------UserId
       public string ActionToBeTakenByNm { get; set; }
       public string ActionTakenBy { get; set; }
   }
   public class ComplainDistrict
   {
       public int DistId { get; set; }
       public string DistName { get; set; }

   }
   
}
