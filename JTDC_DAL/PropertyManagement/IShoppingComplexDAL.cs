using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;

namespace JTDC_DAL
{
    public interface IShoppingComplexDAL
    {
        string MngShop(ShoppingComplex objShopComplx);
        List<ShoppingComplex> ViewShopDtls(ShoppingComplex objShopComplx);
        string MngShopOwnerShip(ShoppingComplex objShopComplx);
        //List<ShoppingComplex> ViewShopOwnerShipDtls(ShoppingComplex objShopComplx);
        string MngShopPaymentConfig(ShopPaymentConfig objShopPymntPrpty);
        List<ClsShopPropertyDtls> ViewShopPaymentConfigDtls(ShopPaymentConfig objShopPymntPrpty);
        List<GenerateShopXMLDetails> GetShopTaxValue(ShopPaymentConfig objShopPymntPrpty);
    }
}
