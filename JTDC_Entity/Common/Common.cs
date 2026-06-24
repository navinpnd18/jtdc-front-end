using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace JTDC_Entity
{
    public class CommonProp 
    {
      

        public string Action { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime dtmUpdatedOn { get; set; }
        public int bitStatus { get; set; }
        public int maxId { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int RowNo { get; set; }

     

    }

    public class DocumentDetails
    {
        public string DocumentType { get; set; }
        public string DocumentFilePath { get; set; }
        public string Description { get; set; }

    }

    public class State
    {
        public int StateID { get; set; }
        public int StateNm { get; set; }


    }
    public class City
    {

        public int CityId { get; set; }
        public int CityNm { get; set; }
    }
     public class LocationDetails
     {
         public string Action { get; set; }
         public int LocationId { get; set; }
         public int DistrictId{get;set;}
         public string DistrictName { get; set; }
         public int ParentId { get; set; }
         public string LocationNameE { get; set; }
         public string LocationNameH { get; set; }
         public string SnippetE { get; set; }
         public string SnippetH { get; set; }
     }
    //This property class is used to populate list control(Add by Gayatri Prasad Das on 25-Jan-2016)
     public class FillList
     {
         public int ValueFieldId { get; set; }
         public string TextFieldName { get; set; }
         public int FrstConditionId { get; set; }
         public int ScndConditionId { get; set; }
         public string Condition { get; set; }
     }

     public class MobileAppVersion
     {
         public string AppVersion { get; set; }
         public string UpdateStatus { get; set; }
     }
     public class MobileVersion
     {
         public string Action { get; set; }
     }



}