using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity.Customercare;
using System.Runtime.Serialization;

namespace JTDC_PHP.CustomerCare
{
    [ServiceContract]
    interface ICustomerCare
    {
        [OperationContract]
        string ManageFeedback(FeedbackE objfeedback);
        [OperationContract]
        List<FeedbackE> GetFeedbackList(FeedbackE objfeedback);
        [OperationContract]
         string PHPManageRTI(RTIE objRTI);
        /// <summary>
        /// //Configure Mail and Message for sending token ID to applicant 
        /// 
        /// Your application has been successfully submited with token no 890909090 .please 
        /// keep this token for future reference.
        /// </summary>
        /// <param name="objRTI"></param>
        /// <returns></returns>
        /// 


        [OperationContract]
         List<RTIE> PHPGetRTIList(RTIE objRTI);
        [OperationContract]
        List<RTIstate> PHPGetRTIStateList(RTIE objRTI);//--------------------------RTI State
        [OperationContract]
        List<RTIStatus> PHPGetRTIIStatusList(RTIE objRTI);//-----------------------RTI Status
        [OperationContract]
        List<RTIIdentity> PHPGetRTIIdentityList(RTIE objRTI);//--------------------RTI Identity




        [OperationContract]
        string PHPManageComplaint(ComplaintE objComplaint); 
        [OperationContract]
        List<ComplaintE> PHPGetComplaintList(ComplaintE objComplaint);
        [OperationContract]
        List<ComplainStatus> PHPGetComplaintStatusList(ComplaintE objComplaint);//-----------------------Compl Status

        [OperationContract]
        List<ComplainCategory> PHPGetComplaintCategoryList(ComplaintE objComplaint);//-----------------------Compl Category

        [OperationContract]
        List<ComplainDistrict> PHPGetComplaintDistList(ComplaintE objComplaint);//-----------------------Compl District

        [OperationContract]
        int SendEmailIDRTI(string ToMailId, string TokenNo);

        [OperationContract]
        int SendEmailIDComplaint(string ToMailId, string ApplicationNo, string TrackUrl, string ComplaintSubject);


     
    }

    [ServiceContract]
    interface IUploadFile
    {
         [OperationContract]
        void UploadFiles(File f);
       
    }

    [DataContract]
    public class File
    {
        [DataMember]
        public string FileName { get; set; }
        [DataMember]
        public byte[] Content { get; set; }
    }
}
