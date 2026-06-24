using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
   public class RestaurantBillDetils
    {
        public string Action { get; set; }
        public int BookingID { get; set; }
        public string ReferenceNo { get; set; }
        public int PropertyID { get; set; }
        public string PropertyName { get; set; }
        public string CustomerName { get; set; }
        public int FoodItemCatId { get; set; }
        public string FoodItem { get; set; }
        public decimal FoodItemRate { get; set; }
        public int NoOfItem { get; set; }
        public decimal TotalAmount { get; set; }
        public string BillDate { get; set; }
        public string Remarks { get; set; }
        public string XMLData { get; set; }
        public string CheckinDate { get; set; }
        public string CheckOutDate { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int Status { get; set; }
        public int ResturantBillID { get; set; }
        public string ResturantBillIDs { get; set; }
        public int TotalCount { get; set; }
        public decimal Amount { get; set; }
        public decimal MiscllaneousAmount { get; set; }
        public int ModeOfPayment { get; set; }
        public string PaymentMode { get; set; }
        public string IssueDate { get; set; }
        public string ChequeDDNo { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string EmailId { get; set; }
        public string MobileNo { get; set; }
        public string BillNo { get; set; }
    }
}
