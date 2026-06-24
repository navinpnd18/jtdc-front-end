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
    //class PropertyMISBLL
    //{
    //}
    public partial class PropertyManageBL : IPropertyManageBL
    {
        public List<ManageProperty> ViewPropertyMisDtls(ManageProperty objPrpty)
        {
            PropertyMISDAL obj = new PropertyMISDAL();
            return obj.ViewPropertyMisDtls(objPrpty);
        }
        public List<ClsLeasePropertyDtls> ViewLeasePropertyMisDtls(LeasePaymentConfig objLeasPrpty)
        {
            PropertyMISDAL obj = new PropertyMISDAL();
            return obj.ViewLeasePropertyMisDtls(objLeasPrpty);
        }
        public List<ClsShopPropertyDtls> ViewShoppingComplxMisDtls(ShopPaymentConfig objShopPrpty)
        {
            PropertyMISDAL obj = new PropertyMISDAL();
            return obj.ViewShoppingComplxMisDtls(objShopPrpty);
        }
    }
}
