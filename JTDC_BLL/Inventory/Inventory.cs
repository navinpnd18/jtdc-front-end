using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_DAL.Inventory;
using JTDC_Entity.Inventory;


namespace JTDC_BLL.Inventory
{
    class Inventory:IInventory
    {
        public List<ItemCategory> ViewItemCategory(ItemCategory enObjItemCat)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.ViewItemCategory(enObjItemCat);
        }
        public string AddItemCategory(ItemCategory enObjItemCat)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.AddItemCategory(enObjItemCat);
        }
        public List<ItemSubCategory> ViewItemSubCategory(ItemSubCategory enObjItemSubCat)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.ViewItemSubCategory(enObjItemSubCat);
        }
        public string AddItemSubCategory(ItemSubCategory enObjItemSubCat)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.AddItemSubCategory(enObjItemSubCat);
        }
        public List<Item> ViewItem(Item enObjItem)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.ViewItem(enObjItem);
        }
        public string AddItem(Item enObjItem)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.AddItem(enObjItem);
        }
        public List<ReqIndent> ViewReqIndent(ReqIndent enObjReqIndent)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.ViewReqIndent(enObjReqIndent);
        }
        public string AddReqIndent(ReqIndent enObjReqIndent)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.AddReqIndent(enObjReqIndent);
        }
        public List<DispIndent> ViewDispIndent(DispIndent enObjDispIndent)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.ViewDispIndent(enObjDispIndent);
        }
        public string AddDispIndent(DispIndent enObjDispIndent)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.AddDispIndent(enObjDispIndent);
        }
        public List<RecvIndent> ViewRecvIndent(RecvIndent enObjRecvIndent)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.ViewRecvIndent(enObjRecvIndent);
        }
        public string AddRecvIndent(RecvIndent enObjRecvIndent)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.AddRecvIndent(enObjRecvIndent);
        }
        public List<ItemStock> ViewItemStock(ItemStock enObjItemStock)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.ViewItemStock(enObjItemStock);
        }
        public string AddItemStock(ItemStock enObjItemStock)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.AddItemStock(enObjItemStock);
        }
        public List<ItemStock> UnitWiseStockDetails(ItemStock enObjItemStock)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.UnitWiseStockDetails(enObjItemStock);
        }
        public List<InventoryRpt> InventoryReport(InventoryRpt enInvRpt)
        {
            IInventoryDAL objinvDal = new InventoryDAL();
            return objinvDal.InventoryReport(enInvRpt);
        }
    }
}
