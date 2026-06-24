using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.SchemeMonitor
{
    public class SchemeE:CommonProp
    {
        public int SchmMastId { get; set; }
        public string SchmMastIds { get; set; }
        public string SchmNo { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string Location { get; set; }
        public int StateID { get; set; }
        public int DistrictID { get; set; }
        public int LocationID { get; set; }
        public string Address { get; set; }
        public string SchmName { get; set; }
        public string SanctionDate { get; set; }
        public decimal SanctionAmount { get; set; }
        public decimal ConsArea { get; set; }
        public int ConsPeriod { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string ExtendDate { get; set; }
        public string Description { get; set; }
        public string ContractorName { get; set; }
        public string MobileNo { get; set; }
        public string PhoneNo { get; set; }
        public string ConstructorAddress { get; set; }
        public string LicenseNo { get; set; }
        public string WorkOrderNo { get; set; }
        public string PanNo { get; set; }
        public string ServiceTaxNo { get; set; }
        public string TinNo { get; set; }
        public string AgencyName { get; set; }
        public string SanctionOrderNo { get; set; }
        public string AccountNo { get; set; }
        public int BankId { get; set; }
        public string BankName { get; set; }
        public string Branch { get; set; }
        public string IFSCCode { get; set; }
        
    }
    public class SchemeAllotment : SchemeE
    {
        public int AllotmentId { get; set; }
        public string AllotmentIds { get; set; }
        public string AllotmentOrderNo { get; set; }
        public string AllotmentDate { get; set; }
        public decimal AllotmentAmount { get; set; }
        public string AllotmentOfficer { get; set; }
        public string Remarks { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal RestAmount { get; set; }
        public decimal CentralGov { get; set; }
        public decimal StateGov { get; set; }
        public List<SchemeAllotment> XML { get; set; }
    }
    public class Status : SchemeAllotment
    {
        public int StatusId { get; set; }
        public string StatusIds { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal FinancialProgress { get; set; }
        public int PhysicalProgress { get; set; }
        public string PhyProg { get; set; }
        public string Image { get; set; }
        public string DRPDetail { get; set; }
        public string MBDetail { get; set; }
        public string BillDetail { get; set; }
        public string UCDetail { get; set; }
        public string BlackList { get; set; }
        
       
    }
    public class Report : Status
    {
        public int NoOfReported { get; set; }
        public int NoOfNotReported { get; set; }
        public int NoOfScheme { get; set; }
      
    }
}
