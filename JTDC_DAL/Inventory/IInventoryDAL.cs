using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.Inventory;

namespace JTDC_DAL.Inventory
{
    public interface IInventoryDAL
    {
        List<ItemCategory> ViewItemCategory(ItemCategory enObjItemCat);
        string AddItemCategory(ItemCategory enObjItemCat);

        List<ItemSubCategory> ViewItemSubCategory(ItemSubCategory enObjItemSubCat);
        string AddItemSubCategory(ItemSubCategory enObjItemSubCat);

        List<Item> ViewItem(Item enObjItem);
        string AddItem(Item enObjItem);

        List<ReqIndent> ViewReqIndent(ReqIndent enObjReqIndent);
        string AddReqIndent(ReqIndent enObjReqIndent);

        List<DispIndent> ViewDispIndent(DispIndent enObjDispIndent);
        string AddDispIndent(DispIndent enObjDispIndent);

        List<RecvIndent> ViewRecvIndent(RecvIndent enObjRecvIndent);
        string AddRecvIndent(RecvIndent enObjRecvIndent);

        List<ItemStock> ViewItemStock(ItemStock enObjItemStock);
        string AddItemStock(ItemStock enObjItemStock);
        List<ItemStock> UnitWiseStockDetails(ItemStock enObjItemStock);
        List<InventoryRpt> InventoryReport(InventoryRpt enObjItemStock);
    }
}
