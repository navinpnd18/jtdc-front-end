using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for PayUMoney
/// </summary>
public class PaymentBLL : IDisposable
{
    Dictionary<string, object> loParam = null;
    public int foOutResult { get; set; }
    void IDisposable.Dispose()
    {

    }
    public PaymentBLL()
    {

    }
    public string SavePayment(RegEntity.BillDeskResponse foBillDeskResponse)
    {
        string lsMsg = "";
        try
        {
            using (DAL.DAL dal = new DAL.DAL())
            {
                loParam = new Dictionary<string, object>();
                loParam.Add("@TableName", foBillDeskResponse.stTableName);
                loParam.Add("@inRegId", foBillDeskResponse.inRegId);
                loParam.Add("@MerchantId", foBillDeskResponse.MerchantId);
                loParam.Add("@stCustomerID", foBillDeskResponse.stCustomerID);
                loParam.Add("@TxnReferenceNo", foBillDeskResponse.TxnReferenceNo);
                loParam.Add("@BankReferenceNo", foBillDeskResponse.BankReferenceNo);
                loParam.Add("@TxnAmount", foBillDeskResponse.TxnAmount);
                loParam.Add("@BankID", foBillDeskResponse.BankID);
                loParam.Add("@BankMerchantID", foBillDeskResponse.BankMerchantID);
                loParam.Add("@TxnType", foBillDeskResponse.TxnType);
                loParam.Add("@TxnDate", foBillDeskResponse.TxnDate);
                loParam.Add("@PaymentStatus", foBillDeskResponse.PaymentStatus);
                loParam.Add("@SettlementType", foBillDeskResponse.SettlementType);
                loParam.Add("@AuthStatus", foBillDeskResponse.AuthStatus);
                loParam.Add("@ErrorStatus", foBillDeskResponse.ErrorStatus);
                loParam.Add("@ErrorDescription", foBillDeskResponse.ErrorDescription);
                loParam.Add("@stTableName", foBillDeskResponse.stTableName);
                loParam.Add("@MSG", foBillDeskResponse.Msg);
                lsMsg = dal.ExecuteSP("usp_SavePayment", loParam, "@P_MsgOut");
            }
        }
        catch (Exception ex)
        {
            //CommonHelper.ErrorLogs(ex);
        }
        return lsMsg;
    }
    
    public int IsPaymentDone(string fsCustomerID)
    {
        int liSuccess = -1;
        try
        {
            using (DAL.DAL dal = new DAL.DAL())
            {
                loParam = new Dictionary<string, object>();
                loParam.Add("@CustomerID", fsCustomerID);
                int liCount = Convert.ToInt32(dal.ExecuteScalarQry("select COUNT(CustomerID) from BillDeskPaymentResp  WHERE PaymentStatus=1 AND  CustomerID=@CustomerID", loParam));
                if (liCount == 0)
                {
                    liSuccess = 0;
                }
                else
                {
                    liSuccess = 1;
                }
            }
        }
        catch (Exception ex)
        {
            liSuccess = -1;
        }
        return liSuccess;
    }

}