using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    partial interface IPropertyManageBL
    {
        [OperationContract]
        List<ManageProperty> ViewPropertyMisDtls(ManageProperty objPrpty);
        [OperationContract]
        List<ClsLeasePropertyDtls> ViewLeasePropertyMisDtls(LeasePaymentConfig objLeasPymntPrpty);
        [OperationContract]
        List<ClsShopPropertyDtls> ViewShoppingComplxMisDtls(ShopPaymentConfig objShopPymntPrpty);
    }
}
