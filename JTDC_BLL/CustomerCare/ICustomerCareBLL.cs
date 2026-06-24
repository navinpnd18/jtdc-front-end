using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity.Customercare;
using JTDC_DAL.CustomerCare;
using System.Data;

namespace JTDC_BLL.CustomerCare
{
    [ServiceContract]
   public interface ICustomerCareBLL
    {
       
         [OperationContract]
        List<FeedbackE> GetFeedbackList(FeedbackE objfeedback);
         [OperationContract]
         string ManageFeedback(FeedbackE objfeedback);
        [OperationContract]
          List<RTIE> GetRTIList(RTIE objRTI);
         [OperationContract]
          List<RTIE> GetRTIDetailList(RTIE objRTI);
        [OperationContract]
          string TakeAction(RTIE objRTI);

        [OperationContract]
        string ManageRTI(RTIE objRTI);

        [OperationContract]
        List<ForwaredUser> GetRTIUserList(RTIE objRTI);

        [OperationContract]
        List<RTIStatus> GetRTIIUserId(RTIE objRTI);



        [OperationContract]
         string ManageComplaint(ComplaintE objComplaint);
        [OperationContract]
         List<ComplaintE> GetComplaintList(ComplaintE objComplaint);

        [OperationContract]
        List<ForwaredUser> GetComplUserList(ComplaintE objComplaint);
        [OperationContract]
        List<ComplainStatus> GetComplaintStatusFromComplaintId(ComplaintE objComplaint);

        [OperationContract]
        List<ComplainStatus> GetComplStatusList(ComplaintE objCompl);
        [OperationContract]
        string MAXPHOTOID();




        //Created by Subhashree Chinaray
        [OperationContract]
        List<GlobalLink> GetGLink(RTIE ObjCom);
        [OperationContract]
        List<PrimaryLink> GetPLink(RTIE ObjCom);
        [OperationContract]
        List<Designation> GetDesignation(RTIE ObjCom);
        [OperationContract]
        List<ComponentCls> GetComponent(RTIE ObjRTI); 
        [OperationContract]
        string ManageComponent(RTIE ObjRTI);

        [OperationContract]
        List<RTIE> GetComponentList(RTIE ObjRTI);

        [OperationContract]
        string ManageAuthoritySetting(RTIE ObjRTI);
        [OperationContract]
        List<RTIE> EDITApproveAuthority(RTIE objRTI);
        [OperationContract]
        DataSet EDITApproveAuthorityDs(RTIE objRTI);
        [OperationContract]
        List<RTIE> VIEWApproveAuthority(RTIE objRTI);
    }
}
