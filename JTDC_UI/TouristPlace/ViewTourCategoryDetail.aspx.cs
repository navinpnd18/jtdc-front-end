
#region Page Info
//**********************************************************************************************
// File Name             : ViewTourCategoryDetail.aspx
// Description           : This page is for View TOUR CATEGORY
// Created by            :  Subhashree Chinaray
// Created on            :  20/06/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_CATEGORY
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;

public partial class TouristPlace_ViewTourCategoryDetail : System.Web.UI.Page
{
    TourPackage objtour = new TourPackage();
    List<TourPackage> lst = new List<TourPackage>();
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
        {
            GetData();

        }
    }
    public void GetData()
    {
        objtour = new TourPackage();
        lst = new List<TourPackage>();
        objtour.Action = "ETC";
        objtour.intTourCategoryId = Convert.ToInt32(Request.QueryString["SId"].ToString());
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            lst = proxy.DisplayTourCatrgory(objtour);
        }

        foreach (var item in lst)
        {
            
            lblCatE.Text = item.vchTouristCategoryNameE.ToString();
            lblCatH.Text = item.nvchTouristCategoryNameH.ToString();
            lblSnipE.Text = item.vchSnipetE;
            lblSnipH.Text = item.nvchSnipetH;
            lblSqNo.Text = item.intSqNo.ToString();

        }
    }

}