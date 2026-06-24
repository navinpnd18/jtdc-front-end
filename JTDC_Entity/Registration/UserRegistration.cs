using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.Registration
{
   public class UserRegistration:country
    {
      
           public int? RegistrationId { get; set; }
           public string VisitorName { get; set; }
           public string DOB { get; set; }
           public string DOA { get; set; }
           public string Organisation { get; set; }
           public string EmailId { get; set; }
           public string HomePhone { get; set; }
          
           public string Mobile { get; set; }
        
           public string Addresss { get; set; }
           public string City { get; set; }
           public string MaxPhotoId { get; set; }
          
           public string Postalcode { get; set; }
           public string Username { get; set; }
           public string Passwordd { get; set; }
           public string NewPassword { get; set; }
           public string Imgpath { get; set; }
           public Identity ObjIdentity { get; set; }
           public string Title { get; set; }
           public string IdentityNo { get; set; }
           public int IdentityId { get; set; }
           public string IdentityName { get; set; }

           public int LevelDetailId { get;set;}
           public string LevelName { get; set; }
           
           public string IdCopyName { get; set; }

       //-----------------------------------------------Properties for M_POR_User


           public int UserId { get; set; }
          
           public string DOJ { get; set; }
          
           public string FullName { get; set; }
           public int DesigId { get; set; }
           public int RaUserId { get; set; }
           public int TempUserId { get; set; }
           public string AdminPrivlg { get; set; }
           public string Attendance { get; set; }
           public string Gender { get; set; }
           public string DomainNm { get; set; }
           public int OfficeId { get; set; }
           public string EmpCode { get; set; }
           public int GradeId { get; set; }
           public string PayRoll { get; set; }
           public string ResultVar { get; set; }
           public string Statuss { get; set; }
           public int intBlockUnblockId { get; set; }
           public string dtBlkEffective { get; set; }
           public string vchBlkRemrk { get; set; }
           public int LoginType { get; set; }
           public int intRenewedSts { get; set; }

    }

 public class country:state
   {
       public int? CountryID { get; set; }
       public string CountryNm { get; set; }
   }

 public class countryy
 {
     public int? CountryID { get; set; }
     public string CountryNm { get; set; }
 }
   public class state:CommonProp
   {
       public int? StateID { get; set; }
       public string StateNm { get; set; }
   }
   public class statee
   {
       public int? StateID { get; set; }
       public string StateNm { get; set; }
   }
   public class Identity
   {
       public int IdentityId { get; set; }
       public string IdentityName { get; set; }

   }
   public class UserType
   {
       public int LevelDetailId { get; set; }
       public string LevelName { get; set; }
   }
}
