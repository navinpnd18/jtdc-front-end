using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class LeaseProperty : CommonProp
    {
        public int LicenseId { get; set; }
        public int LeasePropertyId { get; set; }
        public string LeasePropertyName { get; set; }
        public string LesseeName { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }
        public string Address { get; set; }
        public string LicenseIds { get; set; }      
        public int LicenseStatusId { get; set; }
        public int IsNewLessee { get; set; }
        public int TransferToLesseeId { get; set; }
        public List<GenerateXMLDetails> GnrtXMLDtls { get; set; }
        public DateTime TransferDate { get; set; }
    }
    public class GenerateXMLDetails
    {
        public int DetailsId { get; set; }
        public int SlNo { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentOn { get; set; }
        public decimal Amount { get; set; }
        public int TaxID { get; set; }
        public string TaxType { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal ToalAmount { get; set; }

    }
    public class LeasePaymentConfig : LeaseProperty
    {
        public int PaymentConfigId { get; set; }
        public DateTime AgreementFromDate { get; set; }
        public DateTime AgreementToDate { get; set; }
        public string AgreementFrom { get; set; }
        public string AgreementTo { get; set; }
        public string AgreementPeriod { get; set; }
        public decimal AnnualLicenseFee { get; set; }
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
        public DateTime dtmPerfSecuirtyDate { get; set; }

        public string vchPerfSecuirtyRemarks { get; set; }


    }

    public class LeasedPropertyDls
    {
        public LeasedPropertyDls()
        {

        }
        public LeasedPropertyModel LeasedPropertyModel { get; set; }
        public List<LeasedPropertyModel.Schedule> Schedule { get; set; }
    }
    public class LeasedPropertyModel
    {
        public int inScheduleId { get; set; }
        public int inProperty { get; set; }
        public string stPropertyName { get; set; }
        public string stLicenceHolder { get; set; }
        public int inAllotmentYr { get; set; }
        public DateTime dtAgreementFrom { get; set; }
        public DateTime dtAgreementTo { get; set; }
        public decimal dcAnnualLicenseFee_agreement { get; set; }
        public string stFreqPayments { get; set; }
        public string stAnnualIncrement { get; set; }
        public string stPerformanceSecurity { get; set; }
        public Boolean bitAutoAlert { get; set; }
        public int inAlertDays { get; set; }
        public int inCby { get; set; }
        public List<Schedule> foSchedule { get; set; }
        public class Schedule
        {
            public int inPaymentSchedule { get; set; }
            public decimal dcDueAmt { get; set; }
            public DateTime dtDueDate { get; set; }
        }
    }
    public class ClsLeasePropertyDtls
    {
        public List<LeasePaymentConfig> ConfigDtls { get; set; }
        public List<GenerateXMLDetails> PaymentScheduleDtls { get; set; }

    }
}
