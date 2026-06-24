using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;
using JTDC_PHP.CustomClass;
using MailEngine;
using System.Configuration;
using System.Web;
using System.IO;
using esms_client;

namespace JTDC_PHP.PropertyManagement
{
    public class PropertyManagement : IPropertyManagement
    {
        string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
        string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];

        public List<ManageProperty> ViewPropertyManage(ManageProperty objProperty)
        {
            PropertyManageDAL obj = new PropertyManageDAL();

            return obj.ViewPropertyManage(objProperty);
        }

        public List<FacilityMaster> ViewFacilityMaster(FacilityMaster objFacility)
        {
            PropertyManageDAL obj = new PropertyManageDAL();

            return obj.ViewFacilityMaster(objFacility);
        }


        public List<HotelTariffConfig> ViewHotelTariffConfig(HotelTariffConfig objHotelTariffConfig)
        {
            PropertyManageDAL obj = new PropertyManageDAL();

            return obj.ViewHotelTariffConfig(objHotelTariffConfig);
        }

        public List<UploadDocument> ViewPropertyDocument(UploadDocument objProperty)
        {
            PropertyManageDAL obj = new PropertyManageDAL();

            return obj.ViewPropertyDocument(objProperty);
        }


        /// <summary>
        /// /Created By-Subhashree Chinaray
        /// Bus Booking History Details
        /// Add Customer Review 
        /// </summary>
        /// <param name="objBook"></param>
        /// <returns></returns>
        public List<BookingHistoryE> GetBookingHistory(BookingHistoryE objBook)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetBookingHistory(objBook);
        }


        public string AddCustomerReview(CustomerReviewE objCustR)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            try
            {
                string rval = obj.AddCustomerReview(objCustR);
                string rval1 = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));

                ConfigureSMSForVisitorReview(objCustR.MobileNo);

                return rval + '/' + rval1;

            }

            catch (Exception ex)
            {
                throw ex;
            }

        }

        public List<CustomerReviewE> GetCustomerReview(CustomerReviewE objCust)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetCustomerReview(objCust);
        }


        public BookingHistoryE GetBookingHistoryDetail(BookingHistoryE objBook)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetBookingHistoryDetail(objBook);
        }

       

        public List<FoodItemE> FoodChart(FoodItemE objFoodItemE)
        {
            CancelHotelBookingDAL obj = new CancelHotelBookingDAL();

            return obj.ViewFoodItemRate(objFoodItemE);
        }
        public List<DhabaFoodItemTag> ViewDhabaFoodItem(DhabaFoodItemTag objFacility)
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.ViewDhabaFoodItem(objFacility);
        }
        public List<FoodItemE> FoodChart1(FoodItemE objFoodItemE)
        {
            CancelHotelBookingDAL obj = new CancelHotelBookingDAL();

            List<FoodItemE> lstFood = obj.ViewFoodItemRate(objFoodItemE);
            List<FoodItemE> DistinctItems = lstFood.GroupBy(x => x.FoodItemCategoryId).Select(y => y.FirstOrDefault()).ToList();
            FoodItemE objResult=null;
            List<FoodItemE> resultdata = new List<FoodItemE>();
            foreach (var item in DistinctItems)
            {
                objResult = new FoodItemE();
                objResult.FoodItemCategoryId = item.FoodItemCategoryId;
                objResult.FoodItemCategory = item.FoodItemCategory;
                objResult.xmldata = lstFood.Where(s => s.FoodItemCategoryId == item.FoodItemCategoryId).ToList();
                resultdata.Add(objResult);
            }
            return resultdata;
        }
        public ManageProperty GetRopewayDetail()
        {
            PropertyManageDAL obj = new PropertyManageDAL();
            return obj.GetRopewayDetail();
        }

        protected void ConfigureSMSForVisitorReview(string MobileNo)
        {

            //var values = Cast(obj, new { FromSms = "", ToSms = "" });

            SMSGetwayTour.sendSingleSMS(MobileNo, "Your review is important for us. It will really help other travelers. Thank you! ");


        }


        public int SendEmailIDCustomerReview(string ToMailId)
        {
            string From = DGMEmail;
            string To = ToMailId;
            string mailbody = PopulateBodyCustomerReview();

            CommonMail mail = new CommonMail();

            return mail.SendMail("Customer Review", From, To, mailbody);
        }

        private string PopulateBodyCustomerReview()
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/MessageAlert/Template/CustomerReviewMail.htm")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{Header}", "Customer Review !");
            body = body.Replace("{Message1}", "Your review is important for us. It will really help other travelers. Thank you!");
            body = body.Replace("{Message2}", "");
            body = body.Replace("{Grid}", null);
            body = body.Replace("{Url}", LogInUrl);
            return body;

        }
    }
}
