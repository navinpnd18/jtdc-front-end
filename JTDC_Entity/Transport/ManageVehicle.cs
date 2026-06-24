using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class ManageVehicle : CommonProp
    {
        //Vehicle Category
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryDesc{ get; set; }
        //Vehicle SubCategory

        public string SubCategoryDesc { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }

        public int VehicleDtlId { get; set; }
        public int TransporterId { get; set; }
        public string TransporterName { get; set; }
        public string ModelNo { get; set; }
        public int VehicleType { get; set; }
        public string VehicleTypeNm { get; set; }
        public string VehicleNo { get; set; }
        public string NoOfSeats { get; set; }
        public int FuleType { get; set; }
        public string Photo { get; set; }
        public string DESC { get; set; }

        //Vehicle Tariff
        public int LocalTarifId { get; set; }
        public int TLocalTarifId { get; set; }
        public string ExtraKMAmt { get; set; }
        public string ExtraHRAmt { get; set; }
        public List<ManageVehicle> XMLTariff { get; set; }
        public int UptoHR { get; set; }
        public int UptoKM { get; set; }
        public string UptoHRS { get; set; }
        public string UptoKMS { get; set; }
        public string Amount { get; set; }
        public string AddValue { get; set; }

        public string RateAmt { get; set; }
        public string NeightHalt { get; set; }
        public string RulesRegulation { get; set; }
        public string BookingStatus { get; set; }
        public int City { get; set; }
        public string CityNm { get; set; }
        public int BookingId { get; set; }
        public string PickUpDate { get; set; }

        public int VehicleTariffType { get; set; }
        public int NoOfPerson { get; set; }
        public string LocationFrom { get; set; }
        public string LocationTo { get; set; }
        public string EstimatedTime { get; set; }
        public string Distance { get; set; }
        public string Cost { get; set; }
        public string PickUpTime { get; set; }
        public string VisitorName { get; set; }
        public string VisitorEmail { get; set; }
        public string VisitorMobile { get; set; }
        public string VisitorAddress { get; set; }
        public string BookingRemarks { get; set; }
        public string MobileNo { get; set; }
        public string TicketNo { get; set; }
        public Decimal TotAmount { get; set; }
        public string BillDate { get; set; }
        public string PayAmt { get; set; }
        public string PayRemarks { get; set; }
        public int TBookingId { get; set; }
        public string ContactPerson { get; set; }
        public string Address { get; set; }
        public string ReceiptNo { get; set; }
        public string ActualPickUpTime { get; set; }
        public string ActualPickUpFrom { get; set; }
        public string ActualPickUpTo { get; set; }
        public Decimal ActualKM { get; set; }
        public Decimal ActualDuration { get; set; }
        public Decimal Discounts { get; set; }
        public Decimal BalanceDue { get; set; }
        public Decimal AfterDiscountAmt { get; set; }
        public Decimal AfterServiceTaxAmt { get; set; }
        public Decimal ServiceTax { get; set; }

        public Decimal InitialMeter { get; set; }
        public Decimal FinalMeter { get; set; }
        public Decimal DiscountAmt { get; set; }
        public Decimal TotPaidAmt  { get; set; }

        public Decimal ExtraHR { get; set; }
        public Decimal ExtraKM { get; set; }
        public Decimal ActualPrice { get; set; }
        public Decimal KMPrice { get; set; }
        public Decimal HRPrice { get; set; }

        public string VisitorBankNm { get; set; }
        public int BankId { get; set; }
        public string BranchName { get; set; }
        public string IFSCCode { get; set; }
        public string AccountNo { get; set; }
        public string BankRemarks { get; set; }
        public string BookingTypeId { get; set; }
        public int UserTypeId { get; set; }

        public string ActionChar { get; set; }
        public string BooknigDate { get; set; }
        public string TransactionNo { get; set; }

        public string IssueDate { get; set; }
        public string CheckDDNo { get; set; }
        public int ModeOfPayment { get; set; }
        public int DiscountIn { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TaxPer { get; set; }
        public int CheckNeightHalt { get; set; }
        public decimal NeightOther { get; set; }
        //Added by Subhashree Chinaray
        public List<LocalTariff> listLTariff { get; set; }
        public List<OutStationTariff> listOTariff { get; set; }
        public int intTrDurationType { get; set; }
        public int intBookingMode { get; set; }
        public int intUserId { get; set; }
        public string vchDriverName { get; set; }
        public string vchVehicleNo { get; set; }
        public string vchMob { get; set; }
        public int intDriverId { get; set; }
        public int AllotStatus { get; set; }
        public List<LocalTariff> ListLocalT { get; set; }
        public int Slno { get; set; }
    }

    //Used for website service
    //Added by Subhashree Chinaray

    public class LocalTariff  :CommonProp
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int VehicleType { get; set; }
        public string VehicleTypeNm { get; set; }
        public int LocalTarifId { get; set; }
        public int TLocalTarifId { get; set; }
        public string ExtraKMAmt { get; set; }
        public string ExtraHRAmt { get; set; }
      
        public int UptoHR { get; set; }
        public int UptoKM { get; set; }
        public string UptoHRS { get; set; }
        public string UptoKMS { get; set; }
        public string Amount { get; set; }
        public string DESC { get; set; }
        public int Slno { get; set; }
    }
    public class OutStationTariff
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int VehicleType { get; set; }
        public string VehicleTypeNm { get; set; }
        public int LocalTarifId { get; set; }
        public string RateAmt { get; set; }
        public string NeightHalt { get; set; }
    }
    
}
