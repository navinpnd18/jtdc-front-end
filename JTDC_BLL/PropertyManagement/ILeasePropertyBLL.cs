using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    //[ServiceContract]
    //partial interface ILeasePropertyBLL
    //{
       
        
    //}
    partial interface IPropertyManageBL
    {
        [OperationContract]
        string MngLeaseLicense(LeaseProperty objLeasPrpty);
        [OperationContract]
        List<LeaseProperty> ViewLesseeDtls(LeaseProperty objLeasPrpty);
        [OperationContract]
        string MngLeasePaymentConfig(LeasePaymentConfig objLeasPymntPrpty);
        [OperationContract]
        List<ClsLeasePropertyDtls> ViewPaymentConfigDtls(LeasePaymentConfig objLeasPymntPrpty);
        [OperationContract]
        List<GenerateXMLDetails> GetTaxValue(LeasePaymentConfig objLeasPymntPrpty);

        
    }
}
