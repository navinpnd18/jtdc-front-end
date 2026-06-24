
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.Customercare;
using System.Data;

namespace JTDC_DAL.CustomerCare
{
     public interface ICustomerCareDAL
     {

         #region Feedback
         string PHPManageFeedback(FeedbackE objfeedback);

         List<FeedbackE> GetFeedbackList(FeedbackE objfeedback);
        
         string ManageFeedback(FeedbackE objfeedback);
          List<FeedbackE> PHPGetFeedbackList(FeedbackE objfeedback);
         #endregion

         #region RTI
          string PHPManageRTI(RTIE objRTI);

          List<RTIE> PHPGetRTIList(RTIE objRTI);


          List<RTIE> GetRTIList(RTIE objRTI);
          List<RTIE> GetRTIDetailList(RTIE objRTI);
          string TakeAction(RTIE objRTI);//----------------------------------------------Take Action RTI
          
          //List<ComplaintE> GetComplaintDetailList(ComplaintE objRTI);
          
          List<RTIStatus> GetRTIIUserId(RTIE objRTI);//--------------------------------------------

          string MAXPHOTOID();
        #endregion




         #region Complaint


          string ManageComplaint(ComplaintE objComplaint);//----------------------------------------------Take Action Complaint
          List<ComplaintE> GetComplaintList(ComplaintE objComplaint);
          List<ForwaredUser> GetComplUserList(ComplaintE objComplaint);
          List<ComplainStatus> GetComplaintStatusFromComplaintId(ComplaintE objComplaint);


          List<ComplainStatus> PHPGetComplStatusList(ComplaintE objCompl);
          List<ComplainCategory> PHPGetComplCategoryList(ComplaintE objCompl);
          List<ComplainDistrict> PHPGetComplDistList(ComplaintE objCompl);
          List<ComplainStatus> GetComplStatusList(ComplaintE objCompl);

#endregion





          //Created by Subhashree Chinaray
          List<GlobalLink> GetGLink(RTIE ObjCom);
          List<PrimaryLink> GetPLink(RTIE ObjCom);
          List<Designation> GetDesignation(RTIE ObjCom);
          List<ComponentCls> GetComponent(RTIE ObjCom);
          List<RTIE> GetComponentList(RTIE ObjRTI);
          string ManageComponent(RTIE ObjRTI);


           string ManageAuthoritySetting(RTIE ObjRTI);
           List<RTIE> EDITApproveAuthority(RTIE objRTI);

           DataSet EDITApproveAuthorityDs(RTIE objRTI);
           List<RTIE> VIEWApproveAuthority(RTIE objRTI);
     }
}
