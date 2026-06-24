using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_DAL.TaxAndRevenue;
using JTDC_Entity.TaxAndRevenue;
using System.ServiceModel;
using JTDC_Entity.OnlineBooking;
namespace JTDC_BLL.TaxRevenue
{
    [ServiceContract]
    partial interface ITaxRevenue
    {
        [OperationContract]
        string AddRevenueHead(ManageRavenueE mr);
        [OperationContract]
        List<ManageRavenueE> ViewManageRevenue(ManageRavenueE objMngRev);
        [OperationContract]
        string AddTaxConfig(ManageRavenueE mr);
        [OperationContract]
        List<ManageRavenueE> ViewTaxConfig(ManageRavenueE objMngRev);
        [OperationContract]
        string AddMiscRev(MiscRev entMiscRev);
        [OperationContract]
        List<MiscRev> ViewMiscRev(MiscRev objMngRev);
        [OperationContract]
        string AddConfigComm(ConfigComm enConfigComm);
        [OperationContract]
        List<ConfigComm> ViewConfigComm(ConfigComm objConfigComm);
        [OperationContract]
        string AddConfigTaxValue(ConfigTaxVal enConfigTaxVal);
        [OperationContract]
        List<ConfigTaxVal> ViewConfigTaxValue(ConfigTaxVal enConfigTaxVal);
        [OperationContract]
        string AddChildBookingPol(ChildBooking enChildBokng);
        [OperationContract]
        List<ChildBooking> ViewChildBookingPol(ChildBooking enChildBooking);

        [OperationContract]
        List<ReportRavenue> GetRevenueRpt(ReportRavenue objRevenue);
        [OperationContract]
        List<ReportRavenue> GetRevenueRptDetail(ReportRavenue objRevenue);
       
    }
}
