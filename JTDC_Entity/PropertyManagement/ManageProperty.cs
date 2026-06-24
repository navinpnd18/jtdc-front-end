using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class ManageProperty
    {
        public string Action { get; set; }
        public int PropertyID { get; set; }
        public int DefaultID { get; set; }
        public string PropertyIDs { get; set; }
        public int PropertyDetailID { get; set; }
        public string UnitName { get; set; }
        public int PropertyTypeID { get; set; }
        public string PropertyTypeName { get; set; }
        public string ContactPerson { get; set; }
        public string MobileNo { get; set; }
        public string LandlineSTDCode { get; set; }
        public string LandLineNo { get; set; }
        public string FAXSTDCode { get; set; }
        public string FAXNo { get; set; }
        public string EmailID { get; set; }
        public string Address { get; set; }
        public int StateID { get; set; }
        public string State { get; set; }
        public int CityID { get; set; }
        public string City { get; set; }
        public int DistrictID { get; set; }
        public string District { get; set; }
        public int LocationID { get; set; }
        public string LocationName { get; set; }
        public string PIN { get; set; }
        public string Snippet { get; set; }
        public string RegistrationNo { get; set; }
        public string PANNo { get; set; }
        public string ServiceTAXNo { get; set; }
        public string LabourLicenseNo { get; set; }
        public string RegistrationNoFile { get; set; }
        public string PANNoFile { get; set; }
        public string ServiceTAXNoFile { get; set; }
        public string LabourLicenseNoFile { get; set; }
        public string Photo { get; set; }
        public string Description { get; set; }
        public string PropertyDetails { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public int CheckInType { get; set; }
        public string CheckInTypeName { get; set; }
        public int CheckInTime { get; set; }
        public string XML { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string PriceRange { get; set; }
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public string RoomConfig { get; set; }
        public int RoomConfigID { get; set; }
        public decimal PricePerDay { get; set; }
        public decimal ExtraPersonRate { get; set; }
        public decimal DiscountPercentage { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int StatusID { get; set; }
        public int Rating { get; set; }
        public int UpdateProfileID { get; set; }
        public string UpdateProfileIDs { get; set; }
        public string CheckedInTime { get; set; }
        public string CheckedOutTime { get; set; }
        //Added by SUBHASHREE CHINARAY for rope way service
        public List<Photo> Photos { get; set; }
        public List<FairDetail> FairDetail { get; set; }
        public List<ManageProperty> ListMP { get; set; }
        //Added By Gayatri Prasad Das for DashBoard Report
        public string MonthName { get; set; }

        public int intBookingId { get; set; }
        public string vchBookingRefNo { get; set; }
        public int ShowinWeb { get; set; }
        public string ShowinWebsite { get; set; }
        public int BookingAvailable { get; set; }
        public string BookingAvail { get; set; }
        public int BookingURL { get; set; }
        public string URL { get; set; }
        public string Abbreviation { get; set; }
    }
    public class FairDetail
    {
        public int intPropertyId { get; set; }
        public string vchCategory { get; set; }
        public string vchDescription { get; set; }
        public decimal numPrice { get; set; }

    }
    public class Photo
    {
        public string vchPhoto { get; set; }
    }
    public class UploadDocument
    {
        public string Action { get; set; }
        public int HotelDocumentID { get; set; }
        public string HotelDocumentIDs { get; set; }
        public int PropertyID { get; set; }
        public int RoomTypeID { get; set; }
        public int DefaultID { get; set; }
        public int UnitTypeID { get; set; }
        public int TypeID { get; set; }
        public int DocumentTypeID { get; set; }
        public string DocumentType { get; set; }
        public string DocumentName { get; set; }
        public string Description { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int PropertyTypeID { get; set; }
        public Boolean IsSelf { get; set; }
        public string URL { get; set; }
    }

    public class HotelRoomConfig
    {
        public string Action { get; set; }
        public int PropertyID { get; set; }
        public int HotelRoomConfigID { get; set; }
        public string HotelRoomConfigIDs { get; set; }
        public int HotelRoomConfigDetailID { get; set; }
        public string RoomType { get; set; }
        public string NoOfPersonAllowed { get; set; }
        public int NoOfExtraPerson { get; set; }
        public int FacilityID { get; set; }
        public string FacilityName { get; set; }
        public string Facilities { get; set; }
        public string Description { get; set; }
        public int ExtraBedAvailable { get; set; }
        public int ExtraPeson { get; set; }
        public string XML { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int Status { get; set; }
    }

    public class HotelTariffConfig
    {
        public string Action { get; set; }
        public int PropertyID { get; set; }
        public int HotelRoomConfigID { get; set; }
        public string HotelRoomConfigType { get; set; }
        public int HotelTariffConfigID { get; set; }
        public string HotelTariffConfigIDs { get; set; }
        public string HotelIDs { get; set; }
        public string RoomTypeIDs { get; set; }
        public string NoOfRoomsAvailable { get; set; }
        public decimal PricePerDay { get; set; }
        public decimal ExtraPersonRate { get; set; }       
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int Status { get; set; }
        public int RoomID { get; set; }
        public string RoomNo { get; set; }
        public string RoomDetails { get; set; }
        public string EffectiveDate { get; set; }
        public string EffectiveTill { get; set; }
    }

    public class CancellationPolicy
    {
        public string Action { get; set; }
        public int CancellID { get; set; }
        public int BookingCategoryID { get; set; }
        public string BookingCategory { get; set; }
        public int BeforeDays { get; set; }
        public decimal Deduction { get; set; }
        public string Description { get; set; }
        public string XML { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int Status { get; set; }
    }
}
