    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
namespace JTDC_DAL
{
    public interface ILeasePropertyDAL
    {
        string MngLeaseLicense(LeaseProperty objLeasPrpty);
        List<LeaseProperty> ViewLesseeDtls(LeaseProperty objLeasPrpty);
        string MngLeasePaymentConfig(LeasePaymentConfig objLeasPymntPrpty);
        List<ClsLeasePropertyDtls> ViewPaymentConfigDtls(LeasePaymentConfig objLeasPymntPrpty);
        List<GenerateXMLDetails> GetTaxValue(LeasePaymentConfig objLeasPymntPrpty);
        string SaveLeasedProperty(LeasedPropertyModel foLeasedPropertyModel);
    }
}
