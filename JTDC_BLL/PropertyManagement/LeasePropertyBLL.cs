using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    //public partial class LeasePropertyBLL : ILeasePropertyBLL
    //{
       
    //}
    public partial class PropertyManageBL : IPropertyManageBL
    {
        public string MngLeaseLicense(LeaseProperty objLeasPrpty)
        {
            LeasePropertyDAL obj = new LeasePropertyDAL();
            return obj.MngLeaseLicense(objLeasPrpty);
        }
        public List<LeaseProperty> ViewLesseeDtls(LeaseProperty objLeasPrpty)
        {
            LeasePropertyDAL obj = new LeasePropertyDAL();
            return obj.ViewLesseeDtls(objLeasPrpty);
        }
        public string MngLeasePaymentConfig(LeasePaymentConfig objLeasPrpty)
        {
            LeasePropertyDAL obj = new LeasePropertyDAL();
            return obj.MngLeasePaymentConfig(objLeasPrpty);
        }
        public List<ClsLeasePropertyDtls> ViewPaymentConfigDtls(LeasePaymentConfig objLeasPrpty)
        {
            LeasePropertyDAL obj = new LeasePropertyDAL();
            return obj.ViewPaymentConfigDtls(objLeasPrpty);
        }
        public List<GenerateXMLDetails> GetTaxValue(LeasePaymentConfig objLeasPymntPrpty)
        {
            LeasePropertyDAL obj = new LeasePropertyDAL();
            return obj.GetTaxValue(objLeasPymntPrpty);
        }
        
    }
}
