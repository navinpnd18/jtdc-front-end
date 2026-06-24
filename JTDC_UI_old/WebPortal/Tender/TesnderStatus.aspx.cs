#region Page Info
//**********************************************************************************************
// File Name             : BidderPages.aspx.cs
// Description           : To avail all Bidder related Operation against Tender.
// Created by            : Bindeswari Sahoo
// Created on            : 16-Mar-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

public partial class WebPortal_Tender_TesnderStatus : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = new Tender();
    List<Tender> objList = new List<Tender>();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Session Expired!');window.location='BidderLogin.aspx';", true);
        }
        
    }


    protected void lbtnLogout_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Response.Redirect("BidderLogin.aspx");
    }
}