using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Net;
using System.Text;

/// <summary>
/// Summary description for SMSGateway
/// </summary>
public class SMSGateway
{
	public SMSGateway()
	{
		//
		// TODO: Add constructor logic here
		//

	}
    public string sendBulkSMS(String mobileNos, String message)
    {
        //SMSJTDC.kwantifysms smsService = new SMSJTDC.kwantifysms();
        string responseFromServer = string.Empty;        
        try
        {
            string text = string.Format("{0}@{1}@999@0.0.0.0", mobileNos, message);
            responseFromServer = "";// smsService.SendMessage(text);        
        }        
        catch (Exception ex)
        {
            throw ex;
            // ScriptManager.RegisterStartupScript(//(this, GetType(), "Online Self Seeding", "alert('"+er.Message.ToString()+"');", true);
        }
        return responseFromServer;
    }
}