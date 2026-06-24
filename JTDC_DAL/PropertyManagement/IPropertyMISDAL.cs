using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;

namespace JTDC_DAL
{
    public interface IPropertyMISDAL
    {
        List<ManageProperty> ViewPropertyMisDtls(ManageProperty objPrpty);
        List<ClsLeasePropertyDtls> ViewLeasePropertyMisDtls(LeasePaymentConfig objLeasPrpty);
        List<ClsShopPropertyDtls> ViewShoppingComplxMisDtls(ShopPaymentConfig objShopPymntPrpty);

    }
}
