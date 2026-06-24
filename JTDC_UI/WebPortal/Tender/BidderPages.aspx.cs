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

public partial class Tender_BidderPages : System.Web.UI.Page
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
        //NewTenderList();
    }

    public void NewTenderList()
    {
        try
        {
            objTender.Action = "W";
            objList = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.FillCommonDropdown(objTender);
            }
            dtlTender.DataSource = objList;
            dtlTender.DataBind();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('"+ex.Message+"');", true);
        }

    }
}