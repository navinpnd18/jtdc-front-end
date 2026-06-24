
using System.Collections.Generic;
using JTDC_Entity.SchemeMonitor;
using System.ServiceModel;


namespace JTDC_BLL.SchemeMonitor
{
   [ServiceContract]
    partial interface ISchemeMonitorBLL
    {
        [OperationContract]
        string AddScheme(SchemeE sm);
        [OperationContract]
        List<SchemeE> ViewScheme(SchemeE sm);
        [OperationContract]
        string AddSchemeAllotment(SchemeAllotment sa);
        [OperationContract]
        List<SchemeAllotment> ViewSchemeAllotment(SchemeAllotment sa);
        [OperationContract]
        string AddStatus(Status sa);
        [OperationContract]
        List<Status> ViewStatus(Status sa);
        [OperationContract]
        List<Report> ViewReport(Report re);
    }
}
