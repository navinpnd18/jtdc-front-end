using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;
using System.Web.Script.Serialization;
using System.ServiceModel.Web;

namespace JTDC_BLL_MOBILE
{
    public class PropertyManagementBLLMOB :IPropertyManagementBLLMOB
    {
       PropertyManageDAL obj = new PropertyManageDAL();


       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "view_hotels")]
       public MOBPropertyJson view_hotels(ManageProperty objProperty)
       {
           PropertyManageDAL obj = new PropertyManageDAL();
           MOBPropertyJson objJsonData = new MOBPropertyJson();
           
           IEnumerable<MOBPropertyManagement> retval = from s in obj.ViewPropertyManage(objProperty)
                                                       select new MOBPropertyManagement
                                                       {
                                                           PropertyID = s.PropertyID,
                                                           UnitName = s.UnitName,
                                                           Address = s.Address,
                                                           LocationID = s.LocationID,
                                                           LocationName = s.LocationName,
                                                           Snippet = s.Snippet,
                                                           Photo = s.Photo,
                                                           MobileNo = s.MobileNo,
                                                           TotalRooms = s.TotalRooms,
                                                           PriceRange = s.PriceRange,
                                                           BookingAvailable = s.BookingAvailable,
                                                           Rating=s.Rating,
                                                           ShowInWeb=s.ShowinWeb,
                                                           Latitude=s.Latitude,
                                                           Longitude=s.Longitude,
                                                           BookingURL=s.BookingURL,
                                                           URL=s.URL                                                          
                                                       };
           objJsonData.view_hotelsResult = retval.ToList();

           //objProperty.Action = "PH";
           //IEnumerable<Photos> retPhoto = from s in obj.ViewPropertyManage(objProperty)
           //                                              select new Photos
           //                                            {
           //                                               PhotoName=s.Photo
           //                                            };

          
           return objJsonData;
       }

       // // Hotel Inner Detail
       //[WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, UriTemplate = "view_hotel_detail_status")]
       //public MOBPropertyJson view_hotel_detail_status(ManageProperty objProperty)
       //{
       //    PropertyManageDAL obj = new PropertyManageDAL();
       //    MOBPropertyJson objJsonData = new MOBPropertyJson();
       //    ManageProperty objPro = new ManageProperty();
       //    objPro.Action = "PH";
       //    objPro.PropertyID = objProperty.PropertyID;
       //    IEnumerable<MOBPropertyManagement> retval = from s in obj.ViewPropertyManage(objProperty)
       //                                                select new MOBPropertyManagement
       //                                                {
       //                                                    PropertyID = s.PropertyID,
       //                                                    UnitName = s.UnitName,
       //                                                    Address = s.Address,
       //                                                    MobileNo = s.MobileNo,
       //                                                    Rating = s.Rating,
       //                                                    desciption = s.PropertyDetails,
       //                                                    Email = s.EmailID,
       //                                                    Phone = s.LandLineNo,
       //                                                    Fax = s.FAXNo,
       //                                                    PhotoUrl = (from p in obj.ViewPropertyManage(objPro)
       //                                                                  select new Photos
       //                                                                {
       //                                                                    PhotoName = p.Photo
       //                                                                }
       //                                                    ).ToList()
       //                                                };
       //    objJsonData.view_hotelsResult = retval.ToList();



       //    return objJsonData;
       //}


       // Hotel Detail
       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, UriTemplate = "view_hotel_detail_status")]
       public HotelDetail view_hotel_detail_status(ManageProperty objProperty)
       {
           PropertyManageDAL obj = new PropertyManageDAL();
           HotelDetail objJsonData = new HotelDetail();

           //Object for facilities
           FacilityMaster objFaci = new FacilityMaster();
           objFaci.Action = "VD";
           objFaci.HotelID = objProperty.PropertyID;


           // Object for Images
           UploadDocument objDocum = new UploadDocument();
           objDocum.Action = "IM";
           objDocum.TypeID = 1;
           objDocum.PropertyID = objProperty.PropertyID;

           // Object for Videos
           UploadDocument objDocum1 = new UploadDocument();
           objDocum1.Action = "IM";
           objDocum1.TypeID = 4;
           objDocum1.PropertyID = objProperty.PropertyID;

           // List of Key Names
           List<KeyNames> LstKeyName = new List<KeyNames>();
           LstKeyName.Add(new KeyNames{ keyName="Description"  });
           LstKeyName.Add(new KeyNames { keyName = "Facilities" });
           LstKeyName.Add(new KeyNames { keyName = "Address" });
           LstKeyName.Add(new KeyNames { keyName = "Related Images" });
           LstKeyName.Add(new KeyNames { keyName = "Related Videos" });

           IEnumerable<HotelDetail> retval = from s in obj.ViewPropertyManage(objProperty)
                                             select new HotelDetail
                                                       {
                                                          
                                                           KeyNames=LstKeyName.ToList(),
                                                           
                                                           Description = s.PropertyDetails,
                                                           AddressObj= new Address{address_str=s.Address,email=s.EmailID,mob=s.MobileNo,phone=s.LandLineNo,fax=s.FAXNo},
                                                           Photo=s.Photo,
                                                          
                                                           
                                                           Facilities = (from f in obj.ViewFacilityMaster(objFaci)
                                                                         select new Facilities
                                                                         {
                                                                              facility= f.FacilityTitle
                                                                         }
                                                           ).ToList(),
                                                           Images = (from p in obj.ViewPropertyDocument(objDocum)
                                                                       select new Photos
                                                                     {
                                                                         PhotoName = p.DocumentName
                                                                     }
                                                           ).ToList(),
                                                           Videos = (from q in obj.ViewPropertyDocument(objDocum1)
                                                                     select new Videos
                                                                     {
                                                                         VideoName = q.DocumentName,
                                                                         DocumentType=q.DocumentType
                                                                     }
                                                           ).ToList()
                                                       };
           objJsonData = retval.FirstOrDefault();



           return objJsonData;
       }



       //// Hotel Images and Videos
       //[WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, UriTemplate = "view_hotel_detail_inner_status")]
       //public MOBPhotos view_hotel_detail_inner_status(UploadDocument objDocu)
       //{
           
       //    PropertyManageDAL obj = new PropertyManageDAL();
       //    MOBPhotos objJsonData = new MOBPhotos();


       //    IEnumerable<Photos> retval = from s in obj.ViewPropertyDocument(objDocu)
       //                                 select new Photos
       //                                                {
       //                                                    PhotoName = s.DocumentName
       //                                                };
       //    objJsonData.fullimageUrl = retval.ToList();



       //    return objJsonData;
       //}




       // Location Wise Hotel Detail
       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, UriTemplate = "view_Location_hotel_detail")]
       public MOBPropertyJson view_Location_hotel_detail(ManageProperty objProperty)
       {
           PropertyManageDAL obj = new PropertyManageDAL();
           MOBPropertyJson objJsonData = new MOBPropertyJson();
         
           IEnumerable<MOBPropertyManagement> retval = from s in obj.ViewPropertyManage(objProperty)
                                                       select new MOBPropertyManagement
                                                       {
                                                           PropertyID = s.PropertyID,
                                                           UnitName = s.UnitName,
                                                           Snippet=s.Snippet,
                                                           Photo = s.Photo
                                                           
                                                       };
           objJsonData.view_hotelsResult = retval.ToList();



           return objJsonData;
       }



       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "view_hotel_tariff")]
       public MOBRoomConfigJson view_hotel_tariff(HotelTariffConfig objHotelTariffConfig)
       {
           PropertyManageDAL obj = new PropertyManageDAL();
           MOBRoomConfigJson objJsonData = new MOBRoomConfigJson();
           IEnumerable<MOBRoomConfigDetails> retval = from s in obj.ViewHotelTariffConfig(objHotelTariffConfig)
                                                      select new MOBRoomConfigDetails
                                                       {
                                                           HotelRoomConfigType = s.HotelRoomConfigType,
                                                           NoOfRoomsAvailable = s.NoOfRoomsAvailable,
                                                           PricePerDay = s.PricePerDay,
                                                           ExtraPersonRate = s.ExtraPersonRate
                                                        
                                                       };
           objJsonData.view_hotel_tariffResult = retval.ToList();
           return objJsonData;
       }

       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "view_hotel_avail_status")]
       public MOBHotelAvailJson view_hotel_avail_status(ManageProperty objProperty)
       {
           PropertyManageDAL obj = new PropertyManageDAL();
           MOBHotelAvailJson objJsonData = new MOBHotelAvailJson();
           IEnumerable<MOBHotelAvailDetails> retval = from s in obj.ViewPropertyManage(objProperty)
                                                      select new MOBHotelAvailDetails
                                                      {
                                                          PropertyID = s.PropertyID,
                                                          RoomConfigID = s.RoomConfigID,
                                                          RoomConfig=s.RoomConfig,
                                                          TotalRooms=s.TotalRooms,
                                                          AvailableRooms=s.AvailableRooms,
                                                          PricePerDay = s.PricePerDay,
                                                          ExtraPersonRate = s.ExtraPersonRate

                                                      };
           objJsonData.view_hotel_avail_statusResult = retval.ToList();
           return objJsonData;
       }


       [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json, UriTemplate = "view_hotel_Print")]
       public HotelInformation view_hotel_Receipt(OfflineHotelBooking objHotel)
       {
           OfflineHotelBookingDAL obj = new OfflineHotelBookingDAL();
           HotelInformation objJsonData = new HotelInformation();
           List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
           List<OfflineHotelBooking> lstBooking= new List<OfflineHotelBooking>();
           decimal TotalRoomPrice=0;

           //Object for Hotel and User Detail
           OfflineHotelBooking objHotelDetail = new OfflineHotelBooking();
           objHotelDetail.Action = "HPD";
           objHotelDetail.BookingID = objHotel.BookingID;


           //Object for Room Booking Detail
           OfflineHotelBooking objRoomDetail = new OfflineHotelBooking();
           objRoomDetail.Action = "MHD";
           objRoomDetail.BookingID = objHotel.BookingID;


           //Room Tax Detail Calculation
           List<RoomTax> lstRoomtax = new List<RoomTax>(); 
           OfflineHotelBooking objRoomTaxDetail = new OfflineHotelBooking();
           objRoomTaxDetail.Action = "THD";
           objRoomTaxDetail.BookingID = objHotel.BookingID;


           lstBooking = obj.GetOfflineHotelBooking(objRoomTaxDetail);
           if (lstBooking.Count > 0) 
           {
               List<OfflineHotelBooking> lstRoomNos = lstBooking.GroupBy(l => l.RoomID).Select(cl => new OfflineHotelBooking
               {
                   //NoofBooking = cl.First().NoofBooking,
                   //TotalNoOfRoom = cl.First().TotalNoOfRoom,
                   RoomID = cl.First().RoomID
               }).ToList();

               foreach (var item in lstRoomNos)
               {
                   RoomTax objrmtx = new RoomTax();
                   objrmtx.RoomIdd = item.RoomID;
                   objrmtx.lstTax = lstBooking.Where(i => i.RoomID == item.RoomID).Select(j => new TxDetail { Taxtype = j.TaxType, TaxAmount = j.TotalAmount }).ToList();
                   lstRoomtax.Add(objrmtx);
               }

           }


           //Object for Extra Person Detail
           OfflineHotelBooking objExtraPersonDetail = new OfflineHotelBooking();
           objExtraPersonDetail.Action = "EP";
           objExtraPersonDetail.BookingID = objHotel.BookingID;


           //Object for Price Detail
           OfflineHotelBooking objPriceDetail = new OfflineHotelBooking();
           objPriceDetail.Action = "OBH";
           objPriceDetail.BookingID = objHotel.BookingID;

           lstHotelBooking = obj.GetOfflineHotelBooking(objRoomDetail);
           if (lstHotelBooking.Count > 0)
           {
               List<OfflineHotelBooking> lstresult = lstHotelBooking.GroupBy(l => l.RoomID).Select(cl => new OfflineHotelBooking
               {
                   //NoofBooking = cl.First().NoofBooking,
                   //TotalNoOfRoom = cl.First().TotalNoOfRoom,
                   TotalAmount = cl.First().Amount
               }).ToList();

               objPriceDetail.Amount= lstresult.AsEnumerable().Sum(row => row.TotalAmount);
               TotalRoomPrice = objPriceDetail.Amount;
           }


           IEnumerable<HotelInformation> retval = from s in obj.GetOfflineHotelBooking(objHotelDetail)
                                                  select new HotelInformation
                                                  {

                                                      UnitName = s.PropertyName,
                                                      MRNo = s.vchMRNumber,
                                                      MRDate = s.ChildAge2,
                                                      State = s.IssueDate,
                                                      StateCode = s.ChequeDDNo,
                                                      HSNCode = "",
                                                      GSTIN_F = s.IdentityFile,

                                                      objBookingInfo = new BookingInfo
                                                      {
                                                          BookingRef = s.BookingRefNo,
                                                          BookingDateTime = s.BillDate,
                                                          CustomerName = s.CustomerName,
                                                          CustAddress = s.Address,
                                                          MobileNo = s.MobileNo,
                                                          Email = s.EmailID,
                                                          CheckInDateandTime = s.CheckinDate + " " + s.CheckinTime,
                                                          CheckOutDateandTime = s.CheckOutDate + " " + s.CheckOutTime,
                                                          NoOfday = s.NoOfDay,
                                                          BookingType = s.ChildAge1,
                                                          ModeOfPayment = s.Age,
                                                          CardNumber = s.PaymentMode
                                                      },

                                                      objReceiverDetail = new ReceiverDetail { ReceiverName = s.vchReceiverName, ReceiverAddress = s.vchRecevierAddress, ReceiverState = s.vchState, ReceiverStateCode = s.vchStateCode, GSTIN = s.vchGSTIN },


                                                      objExtraPersonDetail = (from e in obj.GetOfflineHotelBooking(objExtraPersonDetail)
                                                                              select new ExtraPersonDetail
                                                                              {
                                                                                  Name = e.ExtraPersonName,
                                                                                  Age = Convert.ToInt32(e.Age),
                                                                                  Relation = e.Relation
                                                                              }
                                                      ).ToList(),

                                                      objRoomBooking = (from r in obj.GetOfflineHotelBooking(objRoomDetail)
                                                                        select new RoomBookingDetail
                                                                        {
                                                                            SlNo = r.SlNo,
                                                                            Status = r.Remarks,
                                                                            RoomId = r.RoomID,
                                                                            RoomType = r.RoomTypeName,
                                                                            Adult = r.NoOfPerson,
                                                                            Child = r.NoOfChild,
                                                                            RR = r.PricePerDay,
                                                                            ExtPax = r.ExtraPerson,
                                                                            ExtPaxRt = r.ExtraPersonRate,
                                                                            TotalPrice = r.Amount,
                                                                            TaxType = r.TaxType,
                                                                            TaxAmount = r.TotalAmount,
                                                                            TotalAmt = r.TaxPercentage,
                                                                            TotalOfTotalPrice = TotalRoomPrice
                                                                        }
                                                      ).ToList(),

                                                      objPriceDetail = (from p in obj.GetOfflineHotelBooking(objPriceDetail)
                                                                        select new PriceDetail
                                                                        {
                                                                            Name = p.TaxType,
                                                                            Amount = p.TaxAmount
                                                                        }
                                                      ).ToList(),
                                                      lstRoomtax = (from t in lstRoomtax
                                                                    select new RoomTax
                                                                    {
                                                                        RoomIdd = t.RoomIdd,
                                                                        lstTax = (from a in t.lstTax
                                                                                  select new TxDetail
                                                                                  {
                                                                                      Taxtype=a.Taxtype,
                                                                                      TaxAmount=a.TaxAmount
                                                                                  }
                                                                                 ).ToList()
                                                                    }
                                                      ).ToList()
                                                  };
           objJsonData = retval.FirstOrDefault();



           return objJsonData;
       }



    }
}
