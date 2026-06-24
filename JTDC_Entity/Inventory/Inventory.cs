using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.Inventory
{
    public class ItemCategory:CommonProp
    {
        public int ItemCategoryId { get; set; }
        public string ItemCategoryIds { get; set; }
        public string ItemCategoryName { get; set; }
        public string Description { get; set; }
        
    }
    public class ItemSubCategory : ItemCategory
    {
        public int ItemSubCategoryId { get; set; }
        public string ItemSubCategoryIds { get; set; }
        public string ItemSubCategoryName { get; set; }
    }
    public class Item : ItemSubCategory
    {
        public int ItemId { get; set; }
        public string ItemIds { get; set; }
        public string ItemName { get; set; }
    }
    public class ReqIndent : Item
    {
        public int ReqIndentMastId { get; set; }
        public int ReqIndentId { get; set; }
        public string ReqIndentNo { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public int HotelId { get; set; }
        public string HotelName { get; set; }
        public int NoOfItems { get; set; }
        public int TICId { get; set; }
        public string OfcName { get; set; }
        public int HOId{ get; set; }
        
        public List<ReqIndent> REQ_INDENT_XML { get; set; }
    }
    public class DispIndent : ReqIndent
    {
        public int DispatchIndentId{ get; set; }
        public string DateOfDispatch { get; set; }
        public string Status { get; set; }
        public int NoOfItemsDisp { get; set; }
        public int Id { get; set; }
        public string OrderBy { get; set; }
        public string Name { get; set; }
        public List<DispIndent> DISP_INDENT_XML { get; set; }
        
    }
    public class RecvIndent : DispIndent
    {
        public int RcvIndentId { get; set; }
        public string InvoiceNo { get; set; }
        public string RcvStatus { get; set; }
        public string Remarks { get; set; }
        public int NoOfItemRcv { get; set; }
        public int NoOfItemDamage { get; set; }
        public string RcvDate { get; set; }
        public List<DispIndent> RECV_INDENT_XML { get; set; }
    }
    public class ItemStock : RecvIndent
    {
        public int ItemStockEntryMastId { get; set; }
        public int ItemStockEntryId { get; set; }
        public string ItemStockEntryIds { get; set; }
        public string PurchaseDate { get; set; }
        public int SerialNo { get; set; }
        
        public List<ItemStock> STOCK_ENTRY_XML { get; set; }
    }
    public class InventoryRpt: ItemStock
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string ReqDate { get; set; }
       
    }
}
