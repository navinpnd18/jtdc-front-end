using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.TaxAndRevenue
{
    public class ManageRavenueE:CommonProp
    {
        
        public int MngRevenueId { get; set; }
        public string MngRevenueText { get; set; }
        public string MngRevenueIds { get; set; }
        public string Description { get; set; }
        public int RevenueId { get; set; }
        public int RevHeadType { get; set; }
        public string EffectiveFrom { get; set; }
        public string EffectiveTo { get; set; }
        public int TaxID { get; set; }
        public string TaxIDS { get; set; }
        public string TaxType { get; set; }
        public int TaxConfigID { get; set; }

        public string TaxConfigIDS { get; set; }
        public List<ManageRavenueE> XML { get; set; }
       
          
        
    }
    public class MiscRev : ManageRavenueE
    {
        public int MiscRevId { get; set; }
        public string MiscRevIds { get; set; }
        public string Revenue { get; set; }
        public decimal RevAmount { get; set; }
        public string Date { get; set; }
        public string Remarks { get; set; }
        public List<MiscRev> MiscRev_XML { get; set; }
    }
    public class ConfigComm
    {
        public string Action { get; set; }
        public int ConfigCommId { get; set; }
        public string ConfigCommIdS { get; set; }
        public int AuthorityType { get; set; }
        public int BookingTypeId { get; set; }
        public string BookingType { get; set; }
        public decimal CommissionIn { get; set; }
        public string EffectiveFrom { get; set; }
        public string EffectiveTO { get; set; }
        public List<ConfigComm> COMMD_XML { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int Status { get; set; }
    }
    public class ConfigTaxVal
    {
        public string Action { get; set; }
        public int TaxValMastId { get; set; }
        public int TaxConfigId { get; set; }
        public string TaxValMastIds { get; set; }
        public int RevHeadId { get; set; }
        public string RevenueHead { get; set; }
        public int RevHeadItemId { get; set; }
        public string RevHeadItem { get; set; }
        public string EffectiveFrom { get; set; }
        public string EffectiveTo { get; set; }
        
        
        public int TaxValDtlsId { get; set; }
        public string TaxValDtlsIds { get; set; }
        public int TaxTypeId { get; set; }
        public string TaxType { get; set; }
        public decimal PriceFrom { get; set; }
        public decimal PriceTo { get; set; }
        public decimal TaxInPercnt { get; set; }
        public List<ConfigTaxVal> Tax_Val_XML { get; set; }

       

        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int Status { get; set; }
    }
    public class ReportRavenue : CommonProp
    {
        public int PropertyID { get; set; }
        public int PropertyTypeID { get; set; }
        public string PropertyTypeName { get; set; }
        public string UnitName { get; set; }
        public Decimal Revenue { get; set; }
        public Decimal TotalRevenue { get; set; }
        public Decimal AgentComision { get; set; }
        public Decimal JTDCCommsion { get; set; }
        public Decimal Tax { get; set; }
        public string FromDate { get; set; }
        public string FromTo { get; set; }
        public int FinYearId { get; set; }
        public string FinYear { get; set; }
        public Decimal TICCommsion { get; set; }
        public Decimal TRCommsion { get; set; }
        public string BookingRefNo { get; set; }
        public int BookingId { get; set; }
        public string TaxType { get; set; }
        public Decimal TaxAmount { get; set; }
        public int SlNo { get; set; }
    }
    
}
