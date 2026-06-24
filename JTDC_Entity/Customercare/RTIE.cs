using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;



namespace JTDC_Entity.Customercare
{
  public  class RTIE:RTIstate
    {
      public int RTIId { get; set; }
      public string TokenId { get; set; }
      public string ApplicantName { get; set; }
      public string Gender { get; set; }
      public string Addresss { get; set; }
      public string Pincode { get; set; }
      public int    Country { get; set; }
      public string CountryName { get; set; }
   
      public string Phone { get; set; }
      public string Mobile { get; set; }
      public string EmailId { get; set; }
      public int IdentityId { get; set; }
      public int IdentityName { get; set; }
      //public byte[] IdentityFile { get; set; }
      public string IdentityFile { get; set; }
      public string IdentityFileName { get; set; }
      public string IdentityFileExt { get; set; }
      public int    Citizen { get; set; }
      public int    BPL { get; set; }
      public string BPLCardNo { get; set; }
      public string IssueYr { get; set; }
      public string IssueAuth { get; set; }
      //public byte[] BPLFile { get; set; }
      public string BPLFile { get; set; }
      public string BPLFileName { get; set; }
      public string BPLFileExt { get; set; }
      public string Subjectt { get; set; }
      public string Information { get; set; }
      //public byte[] DOCU { get; set; }
      public string DOCU { get; set; }
      public string DOCUFileName { get; set; }
      public string DOCUFileExt { get; set; }
      public int ActionToBeTakenBy { get; set; }
      public string ActionToBeTaknNm { get; set; }
      public string ActiontakenBy { get; set; }
      public int   StatusId { get; set; }
      public string StatusName { get; set; }
      public string ActionTakendt { get; set; }
      public string ActionTakenInfo { get; set; }
       /////Upload Guide Line

      public string Fromdt { get; set; }
      public string Todt { get; set; }
      public string UploadedGuideLine { get; set; }

      public string GLinkName { get; set; }
      public string PLinkName { get; set; }
      public int GLinkId { get; set; }
      public int PLinkId { get; set; }
      public string Component { get; set; }
      public int ComponentId { get; set; }
      public int NoOfApproval { get; set; }
      public string result { get; set; }//--------------------------XML result

      public DataTable TagDesignationDT { get; set; }

      public int LevelId { get; set; }
      public string LevelName { get; set; }
      public int DesigId { get; set; }
      public int ApprovalSts { get; set; }
      public int TagId { get; set; }
      public string DesigNm { get; set; }
      public int ApprovalId { get; set; }
      public int intPIOType { get; set; }
      public int intRTIRemarkId { get; set; }
      public string TRefNo { get; set; }
      public string BankRefNo { get; set; }


    }

  public class RTIstate:CommonProp
  {
        public int RTIstateid { get; set; }
        public string RTIstatename { get; set; }
  }
  public class RTIStatus
  {
      public int StatusId { get; set; }
      public string StatusName { get;set;}
      public int ActionToBeTakenBy { get; set; }//-------------------------------UserId
      public string ActionToBeTakenByNm { get; set; }
      public string ActionTakenBy { get; set; }

  }
  public class RTIIdentity
  {
      public int IdentityId { get; set; }
      public string IdentityName { get; set; }

  }

  public class ForwaredUser
  {
      public int DesigId { get; set; }
      public string DesigNm { get; set; }
  }


  public class GlobalLink
  {
      public int GLinkId { get; set; }
      public string GLinkName { get; set; }
  }
  public class PrimaryLink
  {
      public int PLinkId { get; set; }
      public string PLinkName { get; set; }
  }

  public class Designation
  {
      public int DesigId { get; set; }
      public string DesigName { get; set; }
  }

  public class ComponentCls
  {
      public int ComponentId { get; set; }
      public string Component { get; set; }
  }
}
