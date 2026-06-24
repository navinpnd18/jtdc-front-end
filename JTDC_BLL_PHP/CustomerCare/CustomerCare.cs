using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_DAL.CustomerCare;
using JTDC_Entity.Customercare;
using JTDC_BLL.Fault;
using System.IO;
using System.Web;
using System.Collections.Specialized;
using System.Configuration;
using System.Net;
using JTDC_PHP.CustomClass;
using MailEngine;
using esms_client;


namespace JTDC_PHP.CustomerCare
{
    [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
    public class CustomerCare : ICustomerCare
    {
        string[] MobileNo;
        string rval;
        string[] rvalarry;
        string msg;
        string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
        string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
        string WebsiteLogInUrl = ConfigurationManager.AppSettings["WebsiteLogInUrl"];
        string ComplaintTrackURL = ConfigurationManager.AppSettings["ComplaintTrackURL"];
        #region Feedback

        CustomerCareDAL objdal = new CustomerCareDAL();
        JTDC_DAL.CommonDAL objcommdal = new JTDC_DAL.CommonDAL();
        public string ManageFeedback(FeedbackE objfeedback)
        {


            string rval = objdal.PHPManageFeedback(objfeedback);
            if (rval == "1")
            {
                msg = "1" + "/Thank you for your feedback. Department will take required action regarding the feedback.";
                MobileNo = objfeedback.Phone.Split('-');
                ConfigureSMSForFeedback(MobileNo[1]);
            }
            else if (rval == "59")
            {
                msg = "2" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));

            }

            return msg;
        }

        public List<FeedbackE> GetFeedbackList(FeedbackE objfeedback)
        {
            return objdal.PHPGetFeedbackList(objfeedback);
        }

        #endregion

        #region RTI



        string rsltHandler;
        string rsltHandlerID;
        string rsltHandlerDocu;
        string rsltHandlerBPL;
       
        public string PHPManageRTI(RTIE objRTI)
        {



            rval = objdal.PHPManageRTI(objRTI);
            rvalarry = rval.Split('/');

            if (rvalarry.Length == 3)
            {
                if (rvalarry[0].ToString() == "1")
                {
                    msg = "1" + "/" + "Your application submitted successfully with Token Id is '" + rvalarry[1].ToString() + "'.Please keep this no. for future references"+"/"+rvalarry[2].ToString();
                   MobileNo = objRTI.Mobile.Split('-');
                    ConfigureSMSForRTI( MobileNo[1], rvalarry[1].ToString());
                    //SendEmailIDRTI(objRTI.EmailId, rvalarry[1].ToString());
                }

            }
            //else if (rvalarry.Length == 1)
            //{
            //    if (rvalarry[0].ToString() == "59")
            //    {
            //        msg = rvalarry[0].ToString() + "/" + "Error in transaction.";
            //    }
            //}
            else
            {


                if (rvalarry[0].ToString() == "59")
                {
                    msg = "2" + "/" + "Some error occured please contact administrator or try later ";
                }



            }



            return msg;

            //return message 

            //if (rvalarry.Length == 2)
            //{
            //    msg = rvalarry[0].ToString() + "/" + "Record saved successfully.Your application Token Id is '" + rvalarry[1].ToString() + "' keep this no. to check the status."
            //         + '/' +"iduploadReslt"+"/"+ rsltHandlerID+'/'+"DocuUploadReslt"+"/"+rsltHandlerDocu+"/"+"BPLUploadReslt"+"/"+rsltHandlerBPL;
            //}
            //else if (rvalarry.Length == 1)
            //{

            //    msg = rvalarry[0].ToString() + "/" + "Error in transaction.";
            //}
            //else
            //{
            //    msg = "error";
            //}
            //return msg;

        }




        public List<RTIE> PHPGetRTIList(RTIE objRTI)
        {
            return objdal.PHPGetRTIList(objRTI);
        }



        public List<RTIstate> PHPGetRTIStateList(RTIE objRTI)
        {
            return objdal.PHPGetRTIStateList(objRTI);
        }

        public List<RTIStatus> PHPGetRTIIStatusList(RTIE objRTI)
        {
            return objdal.PHPGetRTIIStatusList(objRTI);
        }

        public List<RTIIdentity> PHPGetRTIIdentityList(RTIE objRTI)
        {
            return objdal.PHPGetRTIIdentityList(objRTI);
        }

        #endregion

        #region Complaint

        public string PHPManageComplaint(ComplaintE objComplaint)
        {


            #region Handler file implementation

            //string handler = ConfigurationManager.AppSettings["imgHandler"].ToString();
            //string URL = handler;
            //WebClient webClient = new WebClient();
            //NameValueCollection formData = new NameValueCollection();

            // Documnt Stored
            //if (objComplaint.Docu != null && objComplaint.Docu.Length > 0)
            //{
            //    formData["image"] = Convert.ToBase64String(objComplaint.Docu); // byte array
            //    formData["filename"] = Convert.ToString(objcommdal.GetMaxUploadId("A"));// file name
            //    objComplaint.DocuFilename = Convert.ToString(objcommdal.GetMaxUploadId("A"));//file name
            //    formData["FileExtension"] = objComplaint.DocuFileExtn;// extension
            //    formData["Filepath"] = "~/File/CustomerCare/";


            //    byte[] val = webClient.UploadValues(URL, "POST", formData);  //upload DOC documnt
            //    rsltHandler = Encoding.UTF8.GetString(val); // Result value of handler
            //}
            //else
            //{
            //    rsltHandler = "No document is selected";
            //}


            #endregion



            #region insert

            rval = objdal.ManageComplaint(objComplaint);
            rvalarry = rval.Split('/');
            if (rvalarry.Length == 2)
            {


                if (rvalarry.Length == 2)
                {
                    if (rvalarry[0].ToString() == "1")
                    {
                        msg = "1" + "/" + "Complaint is raised successfully.Your Token Id is '" + rvalarry[1].ToString() + "'. Keep this no. with you to check the status.";
                        MobileNo = objComplaint.Phone.Split('-');
                        ConfigureSMSForComPlaint(MobileNo[1], rvalarry[1].ToString());
                       // SendEmailIDComplaint(objComplaint.EmailId,rvalarry[1].ToString(),ComplaintTrackURL,objComplaint.ComplaintCategoryName);
                    }

                }

            }
            else
            {


                if (rvalarry[0].ToString() == "59")
                {
                    msg = "2" + "/" + "Some error occured please contact administrator or try later ";
                }



            }

            return msg;

            //rvalarry = rval.Split('/');

            //  if (rvalarry.Length == 2)
            //  {
            //      return msg = rvalarry[0].ToString() + "/" + "Record saved successfully. Your application Token Id is '" + rvalarry[1].ToString() + "' keep this no. to check the status." + "/" + "DocuuploadReslt" + "/" + rsltHandler;
            //  }
            //  else if (rvalarry.Length == 1)
            //  {
            //      msg = rvalarry[0].ToString() + "/" + "Error in transaction.";
            //  }
            //  return msg;
            #endregion
        }



        #region SMS Configure

        protected void ConfigureSMSForRTI(string MobileNo,string ApplicationNo)
        {

            //var values = Cast(obj, new { FromSms = "", ToSms = "" });

                 SMSGetwayTour.sendSingleSMS(MobileNo, "Your RTI has been submitted successfully With token no "+ApplicationNo+" .");
          

        }

        protected void ConfigureSMSForComPlaint(string MobileNo, string ApplicationNo)
        {

            //var values = Cast(obj, new { FromSms = "", ToSms = "" });

            SMSGetwayTour.sendSingleSMS(MobileNo, "Your Complaint has been submitted successfully With token no " + ApplicationNo + " .");


        }
        protected void ConfigureSMSForFeedback(string MobileNo)
        {

            //var values = Cast(obj, new { FromSms = "", ToSms = "" });

            SMSGetwayTour.sendSingleSMS(MobileNo, "Thank you for your valuable feedback, Corporation will take the required action on your feedback .");


        }


        #endregion

        #region Mail Configure

        public int SendEmailIDRTI(string ToMailId, string TokenNo)
        {
            string From = DGMEmail;
            string To = ToMailId;
            string mailbody = PopulateBodyRTI(TokenNo);

            CommonMail mail = new CommonMail();

            return mail.SendMail("RTI Application ", From, To, mailbody);
        }

        private string PopulateBodyRTI(string ApplicationNo)
        {
            string body = string.Empty;
            body ="Your RTI has been submitted successfully with token no " + ApplicationNo + ". PIO will review your application and provide the necessary information. You can track your RTI status by quoting your token number.";
            return body;

        }



        public int SendEmailIDComplaint(string ToMailId, string ApplicationNo,string TrackUrl,string ComplaintSubject)
        {
            string From = DGMEmail;
            string To = ToMailId;
            string mailbody = PopulateBodyComplaint(ApplicationNo,TrackUrl,ComplaintSubject);

            CommonMail mail = new CommonMail();

            return 1;//mail.SendMail("Complaint Application", From, To, mailbody);
        }

        private string PopulateBodyComplaint(string ApplicationNo,string TrackUrl,string ComplaintSubject)
        {
            string body = string.Empty;
           
        
            body = "Thank you for registering your complaint. Your complaint bearing subject "+ComplaintSubject+" has been recorded and your Complaint No is "+ApplicationNo+" . You can track your complaint status using this link "+TrackUrl+" by quoting your complaint number.";
          
            return body;

        }

            #endregion

        public List<ComplaintE> PHPGetComplaintList(ComplaintE objComplaint)
        {
            return objdal.GetComplaintList(objComplaint);
        }

        #endregion


        public List<ComplainStatus> PHPGetComplaintStatusList(ComplaintE objComplaint)
        {
            return objdal.PHPGetComplStatusList(objComplaint);
        }

        public List<ComplainCategory> PHPGetComplaintCategoryList(ComplaintE objComplaint)
        {
            return objdal.PHPGetComplCategoryList(objComplaint);
        }

        public List<ComplainDistrict> PHPGetComplaintDistList(ComplaintE objComplaint)
        {
            return objdal.PHPGetComplDistList(objComplaint);
        }

    }


    [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
    public class UploadService : IUploadFile
    {
        public void UploadFiles(File f)
        {
            WebClient webClient = new WebClient();

            NameValueCollection formData = new NameValueCollection();

            string handler = ConfigurationManager.AppSettings["imgHandler"].ToString();
            string URL = handler;
            webClient = new WebClient();
            formData = new NameValueCollection();


            formData["image"] = Convert.ToBase64String(f.Content); // byte array
            formData["filename"] = Convert.ToString(f.FileName);// file name

            formData["FileExtension"] = ".JPG";// extension
            formData["Filepath"] = "~/Files/CustomerCare/";


            byte[] val = webClient.UploadValues(URL, "POST", formData);  //upload DOC documnt
            string rsltHandlerID = Encoding.UTF8.GetString(val); // Result value of handler
            webClient.Dispose();



            // return f;
        }
    }
}
