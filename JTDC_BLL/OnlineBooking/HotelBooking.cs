using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.OnlineBooking;
using JTDC_BLL.Fault;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using JTDC_Entity;
using JTDC_DAL;
using JTDC_Entity.TourManagement;


namespace JTDC_BLL.OnlineBooking
{
    [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
    public partial class B_HotelBooking : IHotelBooking_BLL
    {

        public string BookHotel(HotelBook obj)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking objb = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return objb.BookHotel(obj);
        }

        public string UpdatePaymentDetails(PaymentDetails objPay)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking objb = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return objb.UpdatePaymentDetails(objPay);
        }
        //public string SaveExtraPerson(ExtraPersonMaster foExtraPersonMaster)
        //{
        //    JTDC_DAL.OfflineHotelBookingDAL objb = new JTDC_DAL.OfflineHotelBookingDAL();
        //    return objb.SaveExtraPersons(foExtraPersonMaster);
        //}
        public List<PaymentDetails> GetAffilationUserDetails(PaymentDetails objPay)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking objb = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return objb.GetAffilationUserDetails(objPay);
        }
        public List<ManageProperty> ViewHotelDetails(ManageProperty objProperty)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking obj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return obj.ViewHotelDtails(objProperty);
        }

        public List<JTDC_Entity.Registration.UserRegistration> ViewCustomerDetails(int UserID, string Action)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking obj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return obj.ViewCustomerDetails(UserID, Action);
        }

        public List<ManageProperty> CheckAvailability(ManageProperty objProperty)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking obj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return obj.ViewRoomAvailability(objProperty);
        }

        public List<HotelRoomType> GetRoomType(HotelRoomType objRoomTyp)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking obj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return obj.GetRoomType(objRoomTyp);
        }


        public List<TaxDetails> GetTaxDetils(TaxDetails objTax)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking obj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return obj.GetTaxDetils(objTax);
        }

        public List<HoteTarrif> GetHotelTarrif(int PropertyType)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking obj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return obj.GetHotelTarrif(PropertyType);
        }

        public List<PaymentSummary> GetPaymentSummarry()
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking obj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return obj.GetPaymentSummarry();
        }

        public List<RoomDetails> GetRoomDetails()
        {
            return null;
        }


        public List<PaymentDetails> GetPaymentDetails(int PaymentID)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking obj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return obj.GetPaymentDetails(PaymentID);
        }

        public string UpdateBookHotel(HotelBook obj)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking objj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return objj.UpdateBookHotel(obj);
        }

        public List<PaymentDetails> GetPaymentStatus(HotelBook objPay)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking objj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return objj.GetPaymentStatus(objPay);
        }
        public List<PaymentDetails> GetTaxAmountDetails(PaymentDetails objPayment)
        {
            JTDC_DAL.OnlineBooking.D_HotelBooking objj = new JTDC_DAL.OnlineBooking.D_HotelBooking();
            return objj.GetTaxAmountDetails(objPayment);
        }
















        //bool disposed = false;
        //// Instantiate a SafeHandle instance.
        //SafeHandle handle = new SafeFileHandle(IntPtr.Zero, true);
        //// Public implementation of Dispose pattern callable by consumers.
        //public void Dispose()
        //{
        //    Dispose(true);
        //    GC.SuppressFinalize(this);
        //}

        //// Protected implementation of Dispose pattern.
        //protected virtual void Dispose(bool disposing)
        //{
        //    if (disposed)
        //        return;

        //    if (disposing)
        //    {
        //        handle.Dispose();
        //        // Free any other managed objects here.
        //        //
        //    }

        //    // Free any unmanaged objects here.
        //    //
        //    disposed = true;
        //}
    }
}
