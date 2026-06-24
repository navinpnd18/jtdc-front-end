using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.TourManagement;
using JTDC.DAL.Data;
using System.Data.SqlClient;
using JTDC_Entity;



namespace JTDC_DAL.TourManagement
{
  public class TourManagementDAL:ITourManagementDAL
  {

      #region TourPlace Management
      string RetValue;
        object param = new object();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

      
      public string ManageTour(TourManagementE Tourobj)
      {
          try
          {
              object[] objArray = new object[] { 
                    "P_CHRACTION", Tourobj.Action,
                    "P_intTouristPlaceId",Tourobj.TourPlaceID,
                    "P_intTouristCategoryId",Tourobj.CategoryId,
                    "P_vchTourPlace",Tourobj.TourPlace,
                    "P_vchTitle", Tourobj.Title,
                    "P_vchLocation",Tourobj.Location,
                    "p_vchSeasonVisit",Tourobj.season,
                    "P_vchLatitude",Tourobj.Latitude,
                    "P_vchLongitude", Tourobj.Longitude,
                    "P_vchDescription",Tourobj.Description,
                    "P_intCreatedBy",Tourobj.CreatedBy,
                    "P_MSGOUT",string.Empty
                  
                 };

              RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_Tour_Place", out param, objArray).ToString();

          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          return param.ToString();
      }


      public List<TourCategory> GetTourCategory()
      {
          SqlDataReader reader;
          List<TourCategory> list = new List<TourCategory>();
          try
          {

              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_GetTourCategory");

              list = reader.DataReaderMapToList<TourCategory>(MappingDirection.Auto);


          }
          catch (Exception ex)
          {
              throw new Exception(ex.Message);
          }

          finally
          {
              reader = null;
          }

          return list;

      }


      public string UpdateTourPlace(TourManagementE Tourobj)
      {



          try
          {
              object[] objArray = new object[] { 
                    "P_CHRACTION", Tourobj.Action,
                    "P_intTouristPlaceId",Tourobj.TourPlaceID,
                    "P_intTouristCategoryId ",Tourobj.CategoryId,
                    "P_vchTourPlace ",Tourobj.TourPlace,
                    "P_vchTitle", Tourobj.Title,
                    "P_vchLocation",Tourobj.Location,
                    "p_vchSeasonVisit ",Tourobj.season,
                    "P_vchLatitude",Tourobj.Latitude,
                    "P_vchLongitude", Tourobj.Longitude,
                    "P_vchDescription",Tourobj.Description,
                    "P_intCreatedBy",Tourobj.CreatedBy,
                    "P_intUpdatedBy",Tourobj.UpdatedBy,
                    "P_dtmUpdatedOn", Tourobj.dtmUpdatedOn
                 };

              RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_Tour_Management", out param, objArray).ToString();

          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          return param.ToString();




      }

      public List<TourManagementE> GetTourPlace(TourManagementE objTourPlace)
      {
          SqlDataReader reader;
          List<TourManagementE> list = new List<TourManagementE>();

          object[] arr = new object[] { "P_CHRACTION", objTourPlace.Action, "P_intTouristPlaceId", objTourPlace.TourPlaceID };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_Tour_Place", arr);
              list = reader.DataReaderMapToList<TourManagementE>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }


      public List<TourManagementE> GetTourPlaceList(TourManagementE objTourPlace)
      {
          SqlDataReader reader;
          List<TourManagementE> list = new List<TourManagementE>();

          object[] arr = new object[] { "P_CHRACTION", objTourPlace.Action, "P_intTouristCategoryId", objTourPlace.CategoryId };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_Tour_Place", arr);
              list = reader.DataReaderMapToList<TourManagementE>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }

     





      #endregion



        #region Tour Package


      public string AddTourCategory(TourPackage objTourPkg)
      {
          try
          {
              object[] objArray = new object[] {
 
                    "P_CHRACTION", objTourPkg.Action,                    
                    "P_vchTouristCategoryNameE",objTourPkg.vchTouristCategoryNameE,
                    "P_nvchTouristCategoryNameH",objTourPkg.nvchTouristCategoryNameH,
                    "P_vchSnipetE",objTourPkg.vchSnipetE,
                    "P_nvchSnipetH",objTourPkg.nvchSnipetH,
                    "p_intSquence",objTourPkg.intSqNo,
                    "P_intTourCategoryId",objTourPkg.intTourCategoryId,
                    "P_INTCREATEDBY",objTourPkg.CreatedBy
                   
                              
                 };

              RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TOUR_CATEGORY", out param, objArray).ToString();

          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }

          return param.ToString();
      }
      public List<TourPackage> DisplayTourCatrgory(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<TourPackage> list = new List<TourPackage>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_PAGENO", objTourPackage.PageNo, "P_PAGESIZE", objTourPackage.PageSize, 
             
              "P_vchTouristCategoryNameE",objTourPackage.vchTouristCategoryNameE,"P_intTourCategoryId",objTourPackage.intTourCategoryId};
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_CATEGORY", arr);
              list = reader.DataReaderMapToList<TourPackage>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }

      public string AddTourPackage(TourPackage objTourPkg)
      {
          try
          {
              object[] objArray = new object[] {
 
                    "P_CHRACTION", objTourPkg.Action,
                    "p_intBookingId",objTourPkg.intBookingId,
                    "P_intTourPackageId",objTourPkg.TourPackageId,
                    "P_intAccomodationId",objTourPkg.AccomodationId,
                    "P_intFileId",objTourPkg.FileId,
                    "P_intItineraryId",objTourPkg.ItineraryId,
                    "P_intPriceId",objTourPkg.PriceId,
                    "P_intSiteId",objTourPkg.SiteId,
                    "P_vchPackageName",objTourPkg.PackageName,
                    "P_vchValidFrom",objTourPkg.ValidFrom,
                    "P_vchValidTo",objTourPkg.ValidTo,
                    "P_vchContactDetails",objTourPkg.ContactDetails,
                    "P_intCouplePackage",objTourPkg.CouplePackage,
                    "P_vchInclusions",objTourPkg.Inclusions,
                    "P_vchExclusions",objTourPkg.Exclusions,
                    "P_vchDescp",objTourPkg.Descp,
                    "P_INTCREATEDBY",objTourPkg.CreatedBy,
                    //"P_PackageAccomodation", objTourPkg.PackageAccomodation == null? "" : objTourPkg.PackageAccomodation.SerializeToXMLString(),
                     "P_PackageAccomodation", objTourPkg.Accomodation== null? "" : objTourPkg.Accomodation.SerializeToXMLString(),
                    //"P_PackageAccomodation", objTourPkg.PackageAccomodationStr,
                    //"P_PackageFile", objTourPkg.PackageFile == null? "" : objTourPkg.PackageFile.SerializeToXMLString(),
                    "P_PackageItinerary", objTourPkg.Itinerary == null? "" : objTourPkg.Itinerary.SerializeToXMLString(),
                    //"P_PackageBookingPrice", objTourPkg.PackagePrice == null? "" : objTourPkg.PackagePrice.SerializeToXMLString(),
                    "P_PackagePrice", objTourPkg.Vehicle == null? "" : objTourPkg.Vehicle.SerializeToXMLString(),
                    //"P_PackageSiteSeen", objTourPkg.PackageSiteSeen == null? "" : objTourPkg.PackageSiteSeen.SerializeToXMLString(),
                    "P_PackageSiteSeen", objTourPkg.SiteSeeing == null? "" : objTourPkg.SiteSeeing.SerializeToXMLString(),
                    "P_intTDiscountId",objTourPkg.TDiscountId,
                    "P_intDiscountId",objTourPkg.DiscountId,
                    "P_PkgDiscount1", objTourPkg.PkgDiscount1 == null? "" : objTourPkg.PkgDiscount1.SerializeToXMLString(),
                    "P_PkgDiscount2", objTourPkg.PackageDetail == null? "" : objTourPkg.PackageDetail.SerializeToXMLString(),
                    "P_Accomodation", objTourPkg.Accomodation == null? "" : objTourPkg.Accomodation.SerializeToXMLString(),
                    "p_vchType",objTourPkg.TypeS,
                    "p_intType",objTourPkg.TypeI,
                    "p_vchFilename",objTourPkg.FFileName,
                    "p_vchTitle",objTourPkg.vchTitle,
                    "P_vchTypeId",objTourPkg.vchTypeId,
                    "P_intUserType",objTourPkg.intUserType,
                    "P_intUserId",objTourPkg.intUserId,
                    "P_numbaseAmt",objTourPkg.numbaseAmt,
                    "P_numDiscountedAmt",objTourPkg.numDiscountedAmt,
                    "P_numLuxuryTax",objTourPkg.numLuxuryTax,
                    "P_numServixTaxAmt",objTourPkg.numServixTaxAmt,
                    "P_numTotalAmt",objTourPkg.numTotalAmt,
                    "P_dtBookingDt",objTourPkg.bookingDt,
                    "P_dtPayment",objTourPkg.dtPayment,
                    "P_dtIssudate",objTourPkg.dtIssudate,
                    "P_vchChqueDDNo",objTourPkg.vchChqueDDNo,
                    "P_intPaymentmode",objTourPkg.intPaymentmode,
                    "P_vchVisitorName",objTourPkg.vchVisitorName,
                    "P_vchMobile",objTourPkg.vchMobile,
                    "P_vchEmailId",objTourPkg.vchEmailId,
                    "P_vchAddress",objTourPkg.vchAddress,
                    "P_intBookingType",objTourPkg.intBookingType,
                    "P_vchPaymentStatus",objTourPkg.vchPaymentStatus,
                    "P_vchFailedStatus",objTourPkg.vchFailedStatus,
                    "P_vchFailureCause",objTourPkg.vchFailureCause,
                    "P_intDefault",objTourPkg.intDefault,
                    "P_intNoofPpl",objTourPkg.intNoofPpl,
                    "P_intNoofChild",objTourPkg.intNoofChild,
                    "P_intTourLocalType",objTourPkg.intTourLocalType,
                    "P_intPickUpId",objTourPkg.intPickUpId,
                    "P_intShowInWeb",objTourPkg.ShowinWeb,
                    "P_intBookingAvailable",objTourPkg.BookingAvailable,
                    "P_decbaseAmt",objTourPkg.decbaseAmt,
                    "P_numFoodCharge",objTourPkg.numFoodCharge,
                    "P_numRecreation",objTourPkg.numRecreation,
                    "P_varFoodDesc",objTourPkg.varFoodDesc,
                    "P_varRecreation",objTourPkg.varRecreation,
                    "P_vchReceiverName",objTourPkg.vchReceiverName,
                    "P_vchRecevierAddress",objTourPkg.vchRecevierAddress,
                    "P_vchGSTIN",objTourPkg.vchGSTIN,
                    "P_vchStateCode",objTourPkg.vchStateCode,
                    "P_intStateId",objTourPkg.intState,
                    "P_vchLocation",objTourPkg.Location

                              
                 };

              RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_Tour_TourPackage", out param, objArray).ToString();

          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }

          return param.ToString();
      }


      public string AddPickUpPoint(PickUp objPick)
      {
          try
          {
              object[] objArray = new object[] {
 
                    "P_CHRACTION", objPick.Action,
                    "P_intTourPackageId",objPick.intTourPackageId,
                    "P_intPickUpId",objPick.intPickUpId,
                    "P_INTCREATEDBY",objPick.CreatedBy,
                    "P_vchPickUpPtNm",objPick.vchPickUpPtNm,
                    "P_vchPickUpTime",objPick.vchPickUpTime,
                    "P_intPickUpIds",objPick.intPickUpIds,
                    "P_XML",objPick.XML
                   
                              
                 };

              RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TOUR_PICKUPPOINT", out param, objArray).ToString();

          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }

          return param.ToString();
      }
      /// <summary>
      /// AddPickUpPoint added by Subhashree Chinaray
      /// </summary>
      /// <param name="objPick"></param>
      /// <returns></returns>
      public string AddLSSPickUpPoint(PickUp objPick)
      {
          try
          {
              object[] objArray = new object[] {
 
                    "P_CHRACTION", objPick.Action,
                    "P_intLocalSitePackageId",objPick.intTourPackageId,
                    "P_intPickUpId",objPick.intPickUpId,
                    "P_INTCREATEDBY",objPick.CreatedBy,
                    "P_vchPickUpPtNm",objPick.vchPickUpPtNm,
                    "P_vchPickUpTime",objPick.vchPickUpTime,
                    "P_intPickUpIds",objPick.intPickUpIds,
                    "P_XML",objPick.XML
                   
                              
                 };

              RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_TOUR_LSS_PICKUPPOINT", out param, objArray).ToString();

          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }

          return param.ToString();
      }


      public List<PickUp> GetPickUpPoint(PickUp objPick)
      {
          SqlDataReader reader;
          List<PickUp> list = new List<PickUp>();

          object[] arr = new object[] { "P_CHRACTION", objPick.Action, 
              "P_intTourPackageId", objPick.intTourPackageId, "p_pageNo", objPick.PageNo, "p_pageSize", objPick.PageSize, 
              "P_intPickUpId", objPick.intPickUpId,
              };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PICKUPPOINT", arr);
              list = reader.DataReaderMapToList<PickUp>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }

      /// <summary>
      /// Get Pick UP Point for Locakl Site Seeing By Subhashree Chinaray
      /// </summary>
      /// <param name="objTourPackage"></param>
      /// <returns></returns>
      public List<PickUp> GetLSSPickUpPoint(PickUp objPick)
      {
          SqlDataReader reader;
          List<PickUp> list = new List<PickUp>();

          object[] arr = new object[] { "P_CHRACTION", objPick.Action, 
              "P_intLocalSitePackageId", objPick.intTourPackageId, "p_pageNo", objPick.PageNo, "p_pageSize", objPick.PageSize, 
              "P_intPickUpId", objPick.intPickUpId,
              };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_LSS_PICKUPPOINT", arr);
              list = reader.DataReaderMapToList<PickUp>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }


      public List<TourPackage> GetTourPackage(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<TourPackage> list = new List<TourPackage>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "p_intBookingId", objTourPackage.intBookingId, "P_intFileId", objTourPackage.intFileId, 
              "P_intTourPackageId", objTourPackage.TourPackageId, "p_pageNo", objTourPackage.PageNo, "p_pageSize", objTourPackage.PageSize, 
              "P_vchValidFrom", objTourPackage.ValidFrom, "P_vchValidTo", objTourPackage.ValidTo, "P_intPropertyId",objTourPackage.HotelId,
              "P_intTourLocalType",objTourPackage.intTourLocalType,"P_dtBookingDt",objTourPackage.bookingDt};
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_TourPackage", arr);
              list = reader.DataReaderMapToList<TourPackage>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }
      public List<Accomodation> GetAccomodation(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<Accomodation> listAcc = new List<Accomodation>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "p_intBookingId", objTourPackage.intBookingId, "P_intFileId", objTourPackage.intFileId, 
              "P_intTourPackageId", objTourPackage.TourPackageId, "p_pageNo", objTourPackage.PageNo, "p_pageSize", objTourPackage.PageSize, 
              "P_vchValidFrom", objTourPackage.ValidFrom, "P_vchValidTo", objTourPackage.ValidTo, "P_intPropertyId",objTourPackage.HotelId,
              "P_intTourLocalType",objTourPackage.intTourLocalType};
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_TourPackage", arr);
              listAcc = reader.DataReaderMapToList<Accomodation>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return listAcc;
      }

      public List<PackageDetail> GetPackageDetail(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<PackageDetail> listPkd = new List<PackageDetail>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "p_intBookingId", objTourPackage.intBookingId, "P_intFileId", objTourPackage.intFileId, 
              "P_intTourPackageId", objTourPackage.TourPackageId, "p_pageNo", objTourPackage.PageNo, "p_pageSize", objTourPackage.PageSize, 
              "P_vchValidFrom", objTourPackage.ValidFrom, "P_vchValidTo", objTourPackage.ValidTo, "P_intPropertyId",objTourPackage.HotelId,
              "P_intTourLocalType",objTourPackage.intTourLocalType};
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_TourPackage", arr);
              listPkd = reader.DataReaderMapToList<PackageDetail>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return listPkd;
      }

      public List<Itinerary> GetItinerary(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<Itinerary> listiti = new List<Itinerary>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "p_intBookingId", objTourPackage.intBookingId, "P_intFileId", objTourPackage.intFileId, 
              "P_intTourPackageId", objTourPackage.TourPackageId, "p_pageNo", objTourPackage.PageNo, "p_pageSize", objTourPackage.PageSize, 
              "P_vchValidFrom", objTourPackage.ValidFrom, "P_vchValidTo", objTourPackage.ValidTo, "P_intPropertyId",objTourPackage.HotelId,
              "P_intTourLocalType",objTourPackage.intTourLocalType};
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_TourPackage", arr);
              listiti = reader.DataReaderMapToList<Itinerary>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return listiti;
      }
      public List<Vehicle> GetVehicle(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<Vehicle> listVeh = new List<Vehicle>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "p_intBookingId", objTourPackage.intBookingId, "P_intFileId", objTourPackage.intFileId, 
              "P_intTourPackageId", objTourPackage.TourPackageId, "p_pageNo", objTourPackage.PageNo, "p_pageSize", objTourPackage.PageSize, 
              "P_vchValidFrom", objTourPackage.ValidFrom, "P_vchValidTo", objTourPackage.ValidTo, "P_intPropertyId",objTourPackage.HotelId,
              "P_intTourLocalType",objTourPackage.intTourLocalType};
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_TourPackage", arr);
              listVeh = reader.DataReaderMapToList<Vehicle>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return listVeh;
      }
      public List<SiteSeeing> GetSiteSeeing(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<SiteSeeing> listSite = new List<SiteSeeing>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "p_intBookingId", objTourPackage.intBookingId, "P_intFileId", objTourPackage.intFileId, 
              "P_intTourPackageId", objTourPackage.TourPackageId, "p_pageNo", objTourPackage.PageNo, "p_pageSize", objTourPackage.PageSize, 
              "P_vchValidFrom", objTourPackage.ValidFrom, "P_vchValidTo", objTourPackage.ValidTo, "P_intPropertyId",objTourPackage.HotelId,
              "P_intTourLocalType",objTourPackage.intTourLocalType};
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_TourPackage", arr);
              listSite = reader.DataReaderMapToList<SiteSeeing>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return listSite;
      }
      public List<TourPackage> GetTourPackageForCancel(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<TourPackage> list = new List<TourPackage>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, "P_intBookingId",objTourPackage.intBookingId,
          "P_vchCustomerId",objTourPackage.intUserId,"P_vchBookingRefNo",objTourPackage.vchbookingRef,"P_PAGENO",objTourPackage.PageNo,"P_PAGESIZE",objTourPackage.PageSize
          ,"P_vchFromdt",objTourPackage.FromDate,"P_vchTodt",objTourPackage.ToDate};
          
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arr);
              list = reader.DataReaderMapToList<TourPackage>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }

      public List<TourPackage> GetTourPackageCancelApprovePaid(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<TourPackage> list = new List<TourPackage>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId,"P_vchFromdt",objTourPackage.ValidFrom,"P_vchTodt",objTourPackage.ValidTo,"p_pageNo", objTourPackage.PageNo, "p_pageSize", objTourPackage.PageSize,
         "P_vchBookingRefNo", objTourPackage.vchbookingRef, };

          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_VIEWCANCELBOOKING", arr);
              list = reader.DataReaderMapToList<TourPackage>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }


      public List<TourPackage> PHPGetTourPackage(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<TourPackage> list = new List<TourPackage>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, "P_intBookingId",objTourPackage.intBookingId,
          "P_vchCustomerId",objTourPackage.intUserId,"P_vchBookingRefNo",objTourPackage.vchbookingRef,"P_vchTransactionNo",objTourPackage.vchTransactinNo,
          "P_vchFromdt",objTourPackage.ValidFrom,"P_vchTodt",objTourPackage.ValidTo,"P_LevelDetailId",objTourPackage.LevelDetailId};
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arr);
              list = reader.DataReaderMapToList<TourPackage>(MappingDirection.Auto);
          }

          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }


      public TourPackage PHPGetTourPackageBookingDetail(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          TourPackage objtour = new TourPackage();
          List<TourPackage> list = new List<TourPackage>();
          List<TaxDetail> taxdetail = new List<TaxDetail>();
          List<TourPackage> list1 = new List<TourPackage>();
          List<Vehicle> listVeh = new List<Vehicle>();
          try
          {
              //Booking history
              objTourPackage.Action = "BH";
              object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, "P_intBookingId",objTourPackage.intBookingId,
                                      };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arr);
              list1 = reader.DataReaderMapToList<TourPackage>(MappingDirection.Auto);

              //Payment detail
              objTourPackage.Action = "PD";
              object[] arrr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, "P_intBookingId",objTourPackage.intBookingId,
                                      };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arrr);
              taxdetail = reader.DataReaderMapToList<TaxDetail>(MappingDirection.Auto);

              // Accomodation
              objTourPackage.Action = "BH";
              object[] arrrr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, "P_intBookingId",objTourPackage.intBookingId,
                                      };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_TourPackage", arrrr);
              list = reader.DataReaderMapToList<TourPackage>(MappingDirection.Auto);




          }

          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          objtour.PackageSiteSeen = list1;
          objtour.PackageAccomodation = list;
          objtour.taxdetail = taxdetail;
         
          return objtour;
      }
      
      public List<TaxDetail> GetTourPackageAmountDetail(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<TaxDetail> list = new List<TaxDetail>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, "P_intBookingId", objTourPackage.intBookingId, };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arr);
              list = reader.DataReaderMapToList<TaxDetail>(MappingDirection.Auto);
          }

          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }

      public List<TaxDetail> GetLocalSightSeenAmountDetail(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<TaxDetail> list = new List<TaxDetail>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intBookingId", objTourPackage.intBookingId, };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_Tour_LocalSitePackage]", arr);
              list = reader.DataReaderMapToList<TaxDetail>(MappingDirection.Auto);
          }

          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }

      public LocalSite PHPGetLocalSightSeeingBookingDetail(LocalSite objLocalSite)
      {
          SqlDataReader reader;
          LocalSite objtour = new LocalSite();
          List<LocalSite> list = new List<LocalSite>();
          List<TaxDetail> taxdetail = new List<TaxDetail>();
          List<LocalSite> list1 = new List<LocalSite>();
        
          try
          {
              //Visitor Detail and Booking Detail
              objLocalSite.Action = "INV";
              object[] arr = new object[] { "P_CHRACTION", objLocalSite.Action, "p_intBookingId",objLocalSite.intBookingId
                                      };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_LocalSitePackage", arr);
              list1 = reader.DataReaderMapToList<LocalSite>(MappingDirection.Auto);

              //Payment detail
              objLocalSite.Action = "PD";
              object[] arrr = new object[] { "P_CHRACTION", objLocalSite.Action, "p_intBookingId",objLocalSite.intBookingId
                                      };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_LocalSitePackage", arrr);
              taxdetail = reader.DataReaderMapToList<TaxDetail>(MappingDirection.Auto);

              // passanger Detail
              objLocalSite.Action = "PSG";
              object[] arrrr = new object[] { "P_CHRACTION", objLocalSite.Action, "p_intBookingId",objLocalSite.intBookingId
                                      };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_LocalSitePackage", arrrr);
              list = reader.DataReaderMapToList<LocalSite>(MappingDirection.Auto);




          }

          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }

          objLocalSite.PackageDetail = list1;
          objLocalSite.LocalSightPayment = taxdetail;
          objLocalSite.PassengerDetails = list;
          return objLocalSite;
      }

      
      public TourPackage PHPGetTourPackageDetail(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          TourPackage objtour = new TourPackage();
          List<TourPackage> list = new List<TourPackage>();
          List<Accomodation> listA = new List<Accomodation>();
          List<Itinerary> listI = new List<Itinerary>();
          List<Vehicle> listV = new List<Vehicle>();
          List<PhotoVideoVirtualTour> listP = new List<PhotoVideoVirtualTour>();
          List<PackageDetail> listPD = new List<PackageDetail>();
          List<PhotoVideoVirtualTour> listVV = new List<PhotoVideoVirtualTour>();
          List<PickUp> listPick = new List<PickUp>();
          List<SiteSeeing> listD = new List<SiteSeeing>();
          List<TaxDetail> listtax = new List<TaxDetail>();


          try
          {
              objTourPackage.Action = "FTD";
              object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arr);
              list = reader.DataReaderMapToList<TourPackage>(MappingDirection.Auto);

              //Accomodation
              objTourPackage.Action = "FA";
              object[] arrA = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arrA);
              listA = reader.DataReaderMapToList<Accomodation>(MappingDirection.Auto);

              //Itinerary
              objTourPackage.Action = "FI";
              object[] arrI = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arrI);
              listI = reader.DataReaderMapToList<Itinerary>(MappingDirection.Auto);

              //Vehicle
              objTourPackage.Action = "FV";
              object[] arrV = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arrV);
              listV = reader.DataReaderMapToList<Vehicle>(MappingDirection.Auto);

              //Photo
              objTourPackage.Action = "FP";
              object[] arrP = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arrP);
              listP = reader.DataReaderMapToList<PhotoVideoVirtualTour>(MappingDirection.Auto);

              //Tour
              objTourPackage.Action = "FVV";
              object[] arrVV = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arrVV);
              listVV = reader.DataReaderMapToList<PhotoVideoVirtualTour>(MappingDirection.Auto);

              //SiteSeen
              objTourPackage.Action = "FD";
              object[] arrD = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arrD);
              listD = reader.DataReaderMapToList<SiteSeeing>(MappingDirection.Auto);

              //Cancellation Policy
              objTourPackage.Action = "CNCL";
              objTourPackage.intBookingId = 4;
              object[] arrcn = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId,"P_intBookingId",objTourPackage.intBookingId };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arrcn);
              listtax = reader.DataReaderMapToList<TaxDetail>(MappingDirection.Auto);


              objTourPackage.Action = "FPD";
              object[] arrPD = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PACKAGEDETAILS", arrPD);
              listPD = reader.DataReaderMapToList<PackageDetail>(MappingDirection.Auto);

              //PickUp 
              objTourPackage.Action = "VP";
              object[] arrPICK = new object[] { "P_CHRACTION", objTourPackage.Action, "P_intTourPackageId", objTourPackage.TourPackageId, };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_PICKUPPOINT", arrPICK);
              listPick = reader.DataReaderMapToList<PickUp>(MappingDirection.Auto);

          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }


          objtour.PackageAccomodation = list;
          objtour.Accomodation = listA;
          objtour.Itinerary = listI;
          objtour.Vehicle = listV;
          objtour.Photo = listP;
          objtour.VideoVirtualTour = listVV;
          objtour.PackageDetail = listPD;
          objtour.ListPickUp = listPick;
          objtour.SiteSeeing = listD;
          objtour.taxdetail = listtax;

          return objtour;
      }
    

        #endregion

      public List<TaxDetail> GetTax(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<TaxDetail> list = new List<TaxDetail>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_EntityType", objTourPackage.EntityType, "p_Price", objTourPackage.Price, "P_BookDate", objTourPackage.FromDate };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_Tour_TourPackage]", arr);
              list = reader.DataReaderMapToList<TaxDetail>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }
      public List<DiscountDetail> GetDiscount(TourPackage objTourPackage)
      {
          SqlDataReader reader;
          List<DiscountDetail> list = new List<DiscountDetail>();

          object[] arr = new object[] { "P_CHRACTION", objTourPackage.Action, "P_EntityType", objTourPackage.EntityType, "p_Price", objTourPackage.Price, "P_BookDate", objTourPackage.FromDate, "p_EntityId", objTourPackage.intBookingType };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_Tour_TourPackage]", arr);
              list = reader.DataReaderMapToList<DiscountDetail>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }
      // used in list of payment in online and offline booking 
      public List<TourPackage> GetPaymentDynamic(TourPackage objTourPackage)
      {

          SqlDataReader reader;
          List<TourPackage> list = new List<TourPackage>();

          object[] arr = new object[] { "P_charaction", objTourPackage.Action, "P_numBaseamt", objTourPackage.numbaseAmt, "P_Subid", objTourPackage.TourPackageId,"P_dtBooking",objTourPackage.bookingDt };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_Tour_DynamicPayment]", arr);
              list = reader.DataReaderMapToList<TourPackage>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }


      public List<Vehicle> GetPaymentDynamicVehicle(TourPackage objTourPackage)
      {

          SqlDataReader reader;
          List<Vehicle> list = new List<Vehicle>();

          object[] arr = new object[] { "P_charaction", objTourPackage.Action, "P_numBaseamt", objTourPackage.numbaseAmt, "P_Subid", objTourPackage.TourPackageId, "P_dtBooking", objTourPackage.bookingDt,
          
                                        "P_intTourPackageId",objTourPackage.intTourPackageId,"vchTaxXML",objTourPackage.PackageDetail== null? "" : objTourPackage.PackageDetail.SerializeToXMLString()};

         
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_Tour_DynamicPayment]", arr);
              list = reader.DataReaderMapToList<Vehicle>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }
      /// <summary>
      ///It is method for showing Local sightseeing in website
      /// </summary>
      /// <param name="objlocal"></param>
      /// <returns></returns>
      public List<LocalSightSeeing> GetLocalSightSeeing(LocalSightSeeing objlocal)
      {
          SqlDataReader reader;
          List<LocalSightSeeing> list = new List<LocalSightSeeing>();

          object[] arr = new object[] { "P_CHRACTION", objlocal.Action, };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_LocalSightSeeing", arr);
              list = reader.DataReaderMapToList<LocalSightSeeing>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }
      public List<LocalSite> GetCancelLocalSite(LocalSite objlocal)
      {
          SqlDataReader reader;
          List<LocalSite> list = new List<LocalSite>();

          object[] arr = new object[] { "P_CHRACTION", objlocal.Action, "P_intLocalSitePackageId", objlocal.LocalSitePackageId, "P_vchFromdt", objlocal.ValidFrom, "P_vchTodt", objlocal.ValidTo, "p_pageNo", objlocal.PageNo, "p_pageSize", objlocal.PageSize, };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_LocalSightSeeing", arr);
              list = reader.DataReaderMapToList<LocalSite>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }

      public LocalSightSeeing GetLocalSightSeeingDetail(LocalSightSeeing objlocal)
      {
          SqlDataReader reader;
          LocalSightSeeing objl = new LocalSightSeeing();
          List<LocalSightSeeing> list = new List<LocalSightSeeing>();
          List<JTDC_Entity.TourManagement.Photo> listp = new List<JTDC_Entity.TourManagement.Photo>();
          List<JTDC_Entity.TourManagement.Photo> listv = new List<JTDC_Entity.TourManagement.Photo>();
          List<Destination> listdesti = new List<Destination>();
          List<TaxDetail> listTaxdtl = new List<TaxDetail>();
                             
          try
          {
              //Local SIte Seeing list
              objlocal.Action = "LSD";

              object[] arr = new object[] { "P_CHRACTION", objlocal.Action, "P_intLocalSitePackageId", objlocal.intLocalSitePackageId };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_LocalSightSeeing", arr);
              list = reader.DataReaderMapToList<LocalSightSeeing>(MappingDirection.Auto);

              //Photo
              objlocal.Action = "LF";

              object[] arrF = new object[] { "P_CHRACTION", objlocal.Action, "P_intLocalSitePackageId", objlocal.intLocalSitePackageId };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_LocalSightSeeing", arrF);
              listp = reader.DataReaderMapToList<JTDC_Entity.TourManagement.Photo>(MappingDirection.Auto);


              //Video
              objlocal.Action = "LV";

              object[] arrV = new object[] { "P_CHRACTION", objlocal.Action, "P_intLocalSitePackageId", objlocal.intLocalSitePackageId };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_LocalSightSeeing", arrV);
              listv = reader.DataReaderMapToList<JTDC_Entity.TourManagement.Photo>(MappingDirection.Auto);


              //Destination
              objlocal.Action = "LD";

              object[] arrD = new object[] { "P_CHRACTION", objlocal.Action, "P_intLocalSitePackageId", objlocal.intLocalSitePackageId };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_LocalSightSeeing", arrD);
              listdesti = reader.DataReaderMapToList<Destination>(MappingDirection.Auto);

              //Cancellation Policy
              objlocal.Action = "CNCL";
              objlocal.PackageIteration = 5;
              object[] arrcn = new object[] { "P_CHRACTION", objlocal.Action, "P_intLocalSitePackageId", objlocal.intLocalSitePackageId, "P_intBookingId", objlocal.PackageIteration };
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_LocalSightSeeing", arrcn);
              listTaxdtl = reader.DataReaderMapToList<TaxDetail>(MappingDirection.Auto);


              //objlocal.Action = "RP";

              //object[] arrP = new object[] { "P_CHRACTION", objlocal.Action, "P_intLocalSitePackageId", objlocal.intLocalSitePackageId };
              //reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_LocalSightSeeing", arrF);
              //listVP = reader.DataReaderMapToList<LocalSiteVehiclePrice>(MappingDirection.Auto);

          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          objl = new LocalSightSeeing();
          objl.list = list;
          objl.listp = listp;
          objl.listv = listv;
          objl.lstDesti = listdesti;
          objl.lsttaxDtl = listTaxdtl;
          return objl;
      }

      /// <summary>
      /// Manage Local Site
      /// </summary>
      /// <param name="objLocalSite"></param>
      ///Subhashree Chinaray
      ///Added Food price ,Description,Recreation Price ,Description on 30-11-2017
      /// <returns></returns>
      public string AddLocalSite(LocalSite objLocalSite)
      {
          try
          {
              object[] objArray = new object[] { 
                    "P_CHRACTION", objLocalSite.Action,
                    "P_intLocalSitePackageId",objLocalSite.LocalSitePackageId,
                    "P_vchPackageName",objLocalSite.PackageName,
                    "P_PackageList",objLocalSite.PackageList,
                    "P_dcmPrice",objLocalSite.Price,
                    "P_intMon", objLocalSite.Monday,
                    "P_intTues", objLocalSite.Tuesday,
                    "P_intWed", objLocalSite.Wednesday,
                    "P_intThurs", objLocalSite.Thursday,
                    "P_intFri", objLocalSite.Friday,
                    "P_intSat", objLocalSite.Saturday,
                    "P_intSun", objLocalSite.Sunday,
                    //"P_dtDepart",objLocalSite.Depart,
                    "P_vchDepart",objLocalSite.Dptime,
                    //"P_dtArrival",objLocalSite.Arrival,
                    "P_vchArrival",objLocalSite.Artime,
                    "P_dtValidfrom",objLocalSite.ValidFrom,
                    "P_dtValidto", objLocalSite.ValidTo,
                    "P_vchDescp", objLocalSite.Description,
                    "P_INTCREATEDBY", objLocalSite.CreatedBy,
                    "P_vchSnippet",objLocalSite.vchSnippet,
                    //"P_PaymentDetail",objLocalSite.PaymentDetails== null ? "" :objLocalSite.PaymentDetails.SerializeToXMLString(),
                    "P_PaymentDetail",objLocalSite.PackageVehiclePrice== null ? "" :objLocalSite.PackageVehiclePrice.SerializeToXMLString(),
                    "P_PassengerDetail",objLocalSite.PassengerDetails== null ? "" :objLocalSite.PassengerDetails.SerializeToXMLString(),
                    "P_PackagePrice",objLocalSite.PackagePrice== null ? "" :objLocalSite.PackagePrice.SerializeToXMLString(),
                    "P_vchTypeId",objLocalSite.vchTypeId,
                    "P_intBookingType",objLocalSite.intBookingType,
                    "P_intUserType",objLocalSite.intUserType,
                    "P_intUserId",objLocalSite.intUserId,
                    "P_dtBookingDt",objLocalSite.dtBookingDt,
                    "P_dtPayment",objLocalSite.dtPayment,
                    "P_dtIssudate",objLocalSite.dtIssudate,
                    "P_vchChqueDDNo",objLocalSite.vchChqueDDNo,
                    "P_intPaymentmode",objLocalSite.intPaymentmode,
                    "P_vchVisitorName",objLocalSite.vchVisitorName,
                    "P_vchMobile",objLocalSite.vchMobile,
                    "P_vchEmailId",objLocalSite.vchEmailId,
                    "P_vchAddress",objLocalSite.vchAddress,
                    "P_intNoofAdlt",objLocalSite.intNoofAdlt,
                    "P_intNoofChlid",objLocalSite.intNoofChlid,
                    "P_intNoofPackgSelect",objLocalSite.intNoofPackgSelect,
                    "P_vchPaymentStatus",objLocalSite.vchPaymentStatus,
                    "P_vchFailedStatus",objLocalSite.vchFailedStatus,
                    "P_vchFailureCause",objLocalSite.vchFailureCause,
                    "p_intBookingId",objLocalSite.intBookingId,
                    "P_numCancellationChagres",objLocalSite.dcmCancellationCharges,
                    "P_numRefundAmt",objLocalSite.numRefundAmt,
                    "P_intVehicleId",objLocalSite.intVehicleId,
                    "P_intShowInWeb",objLocalSite.ShowinWeb,
                    "P_intBookingAvailable",objLocalSite.BookingAvailable,
                    "P_vchInclusion",objLocalSite.vchInclusion,
                    "P_vchExclusion",objLocalSite.vchExclusion,
                    "P_vchItinerary",objLocalSite.vchItinerary,
                    "P_PackageDestination",objLocalSite.lstDesti== null ? "" :objLocalSite.lstDesti.SerializeToXMLString(),
                    "P_numFoodPrice",objLocalSite.numFoodPrice,
					"P_numRecreationPrice",objLocalSite.numRecreationPrice,
					"P_vchFoodDesc",objLocalSite.vchFoodDesc,
					"P_vchRecreationDesc",objLocalSite.vchRecreationDesc,
                    "vchTaxXML",objLocalSite.lstPackDtl==null?"":objLocalSite.lstPackDtl.SerializeToXMLString(),
                    "P_vchReceiverName",objLocalSite.vchReceiverName,
                    "P_vchRecevierAddress",objLocalSite.vchRecevierAddress,
                    "P_intStateId",objLocalSite.intStateId,
                    "P_vchstatecode",objLocalSite.vchstatecode,
                    "P_vchGSTIN",objLocalSite.vchGSTIN,
                    "P_intIdentityId",objLocalSite.intIdentityId,
                    "P_vchIdentityNo",objLocalSite.vchIdentityNo,
                    "P_vchIdentity",objLocalSite.vchIdentity,
                    "P_intPickUpId",objLocalSite.intPickUpId



                 };

              RetValue = SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_Tour_LocalSitePackage", out param, objArray).ToString();

          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          return param.ToString();
      }

      /// <summary>
      /// Get 
      /// </summary>
      /// <param name="objTransporterRegd"></param>
      /// <returns></returns>
      public List<LocalSite> GetPackage(LocalSite objLocalSite)
      {
          SqlDataReader reader;
          List<LocalSite> list = new List<LocalSite>();

          object[] arr = new object[] { "P_CHRACTION", objLocalSite.Action, "P_intLocalSitePackageId", objLocalSite.LocalSitePackageId,
              "P_intBookingId",objLocalSite.intBookingId ,
                "P_PAGENO", objLocalSite.PageNo, "P_PAGESIZE", objLocalSite.PageSize,"P_intCategory",objLocalSite.intNoofAdlt,"P_dtBookingDt",objLocalSite.dtBookingDt };
                //, "p_vchvalidfrom", objLocalSite.ValidFrom, "p_vchvalidto", objLocalSite.ValidTo,
            
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_LocalSitePackage", arr);
              list = reader.DataReaderMapToList<LocalSite>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }




      public List<LocalSite> GetLocalPaymentDynamic(LocalSite objLocalSite)
      {

          SqlDataReader reader;
          List<LocalSite> list = new List<LocalSite>();

          object[] arr = new object[] { "P_charaction", objLocalSite.Action, "P_numBaseamt", objLocalSite.numbaseAmt, "P_Subid", objLocalSite.LocalSitePackageId, "P_dtBooking", objLocalSite.dtBookingDt };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_Tour_DynamicPayment]", arr);
              list = reader.DataReaderMapToList<LocalSite>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }

      public List<LocalSite> GetLocalSiteCancel(LocalSite objLocalSite)
      {

          SqlDataReader reader;
          List<LocalSite> list = new List<LocalSite>();

          object[] arr = new object[] { "P_CHRACTION", objLocalSite.Action, "P_intBookingId", objLocalSite.intBookingId, "P_PAGENO", objLocalSite.PageNo, "P_PAGESIZE", objLocalSite.PageSize,
          "P_vchBookingRefNo",objLocalSite.vchbookingRef,"P_intUserId",objLocalSite.intUserId,"P_LevelDetailId",objLocalSite.LevelDetailId,"P_vchFromdt",objLocalSite.FromDate,"P_vchTodt",objLocalSite.ToDate,
          "P_intTourPackageId",objLocalSite.LocalSitePackageId
          };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_TOUR_CANCEL_LOCAL_SITE_SEEING]", arr);
              list = reader.DataReaderMapToList<LocalSite>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }

      /// <summary>
      /// Method for get destination in local site seeing
      /// </summary>
      /// <param name="objLocalSite"></param>
      /// <returns></returns>
      public List<Destination> GetDestination(LocalSite objLocalSite)
      {
          SqlDataReader reader;
          List<Destination> list = new List<Destination>();

          object[] arr = new object[] { "P_CHRACTION", objLocalSite.Action, "P_intLocalSitePackageId", objLocalSite.LocalSitePackageId,
              "P_intBookingId",objLocalSite.intBookingId ,
                "P_PAGENO", objLocalSite.PageNo, "P_PAGESIZE", objLocalSite.PageSize };
          //, "p_vchvalidfrom", objLocalSite.ValidFrom, "p_vchvalidto", objLocalSite.ValidTo,

          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_Tour_LocalSitePackage", arr);
              list = reader.DataReaderMapToList<Destination>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }


      //-----------------------------------------Local Site Seeing Dynamic Payment--------------------------------------------------------------------

      public List<Vehicle> GetPaymentDynamicVehicle_LSS(LocalSite objLocalSite)
      {

          SqlDataReader reader;
          List<Vehicle> list = new List<Vehicle>();

          object[] arr = new object[] { "P_charaction", objLocalSite.Action, "P_numBaseamt", objLocalSite.numbaseAmt, "P_Subid", objLocalSite.LocalSitePackageId, "P_dtBooking", objLocalSite.dtBookingDt,
          
                                        "P_intLocalSitePackageId",objLocalSite.LocalSitePackageId,"vchTaxXML",objLocalSite.lstPackDtl== null? "" : objLocalSite.lstPackDtl.SerializeToXMLString()};


          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_Tour_LSS_DynamicPayment]", arr);
              list = reader.DataReaderMapToList<Vehicle>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }
         
      //-------------------------------------------------------------------------------------------------------------

      public List<PackageDetail> GetLSSVehiclePrice(LocalSite objlocal)
      {
          SqlDataReader reader;
          List<PackageDetail> list = new List<PackageDetail>();

          object[] arr = new object[] { "P_CHRACTION", objlocal.Action, 
              "P_intLocalSitePackageId", objlocal.LocalSitePackageId, "P_PAGENO", objlocal.PageNo, "P_PAGESIZE", objlocal.PageSize, 
              "P_intbookingid", objlocal.intBookingId,
              };
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_TOUR_LSS_PICKUPPOINT", arr);
              list = reader.DataReaderMapToList<PackageDetail>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }

      public List<TaxDetail> GetLSSPrice(LocalSite objlocal)
      {
          SqlDataReader reader;
          List<TaxDetail> list = new List<TaxDetail>();

          object[] arr = new object[] { "P_CHRACTION", objlocal.Action, "P_intBookingId", objlocal.intBookingId,};
          try
          {
              reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "[USP_JTDC_TOUR_LSS_PICKUPPOINT]", arr);
              list = reader.DataReaderMapToList<TaxDetail>(MappingDirection.Auto);
          }
          catch (SqlException ex)
          {
              throw new Exception(ex.Message.ToString());
          }
          finally
          {
              reader = null;
          }
          return list;
      }
  }

 
}
