using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class ShoppingComplex : CommonProp
    {
        public int ShopId { get; set; }
        public int ShoppingComplexId { get; set; }
        public string ShopNo { get; set; }
        public string ShoppingComplexName { get; set; }
        public decimal ShopArea { get; set; }
        public string FloorNo { get; set; }
        public string ShopIds { get; set; }
        public List<GenerateShopXMLDetails> GnrtShopXMLDtls { get; set; }
        public int ShopOwnerShipId { get; set; }
        public string ShopOwnerName { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }
        public string Address { get; set; }
        public DateTime AgreementFrom { get; set; }
        public DateTime AgreementTo { get; set; }
        public int OwnerShipStatus { get; set; }
        public int ShopLesseeGroupId { get; set; }
        public DateTime TransferDate { get; set; }
        public int IsNewOwner { get; set; }
        public int TransferToOwnerId { get; set; }
    }
    public class GenerateShopXMLDetails
    {
        public int DetailsId { get; set; }
        public int SlNo { get; set; }
        public string Shop { get; set; }
        public decimal Area { get; set; }
        public string Floor { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentOn { get; set; }
        public decimal Amount { get; set; }
        public int TaxID { get; set; }
        public string TaxType { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal MaintainanceAmount { get; set; }
        public int MaintainanceTaxID { get; set; }
        public string MaintainanceTaxType { get; set; }
        public decimal MaintainanceTaxPercentage { get; set; }
        public decimal MaintainanceTaxAmount { get; set; }
        public decimal CorporationTaxAmount { get; set; }
        public decimal ToalAmount { get; set; }
    }
    public class ShopPaymentConfig : ShoppingComplex
    {
        public int PaymentConfigId { get; set; }
        public string AgreementFromDate { get; set; }
        public string AgreementToDate { get; set; }
        public string AgreementPeriod { get; set; }
        public decimal RentPerSqrFeet { get; set; }
        public decimal ShopRent { get; set; }
        public int AllotmentForYear { get; set; }
        public int AllotmentForMonth { get; set; }
        public int FrequencyOfPayment { get; set; }
        public int LatePaymentInterestType { get; set; }
        public decimal LatePaymentInterestPrcnt { get; set; }
        public decimal ServiceTax { get; set; }
        public decimal AnnualIncrement { get; set; }
        public int AutoAlertType { get; set; }
        public int AlertBeforeDays { get; set; }
        public int DraftStatus { get; set; }
        public decimal TotalScheduleAmount { get; set; }
        public string PaymentFrequency { get; set; }
        public string ChqueDDNo { get; set; }
        public string DueDate { get; set; }
        public decimal DueAmount { get; set; }
        public int DueMonthDiff { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal AmountWithInterest { get; set; }
        public decimal ServiceTaxAmount { get; set; }
        public decimal TotalAmountWithTax { get; set; }
        public int IsLastPayment { get; set; }
        public decimal MaintainanceCharges { get; set; }
        public decimal CorporationTaxCharges { get; set; }

    }
    public class ClsShopPropertyDtls
    {
        public List<ShopPaymentConfig> ConfigDtls { get; set; }
        public List<GenerateShopXMLDetails> PaymentScheduleDtls { get; set; }

    }
}
