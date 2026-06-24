#region Page Info
//**********************************************************************************************
// File Name             : TagLSS_PickUpPoint.aspx
// Description           : This page is for Tag pickUp Point with Local Site Seeing
// Created by            : Subhashree Chinaray
// Created on            : 01/12/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_LSS_PICKUPPOINT
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
public partial class TouristPlace_TagLSS_PickUpPoint : System.Web.UI.Page
{
    #region Member Function
    PickUp objPick = new PickUp();
    List<PickUp> lstPick = new List<PickUp>();
    TourPackage objTourPackage = new TourPackage();
    List<TourPackage> ListTourPackage = new List<TourPackage>();
    List<LocalSite> ObjCat = new List<LocalSite>();
    LocalSite objLocalSite = new LocalSite();
    string strRetval = string.Empty;
    string message = string.Empty;
    private int pageSize = 10;
    private int pageIndex = 1;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!Page.IsPostBack)
        {
            FillPkg();
        }

    }

    #region Member Function

    protected void FillPkg()
    {
        try
        {
            ObjCat = new List<LocalSite>();
            objLocalSite.Action = "FP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                ObjCat = proxy.GetPackage(objLocalSite);
            }
            ddlPkgNm.DataSource = ObjCat;
            ddlPkgNm.DataValueField = "LocalSitePackageId";
            ddlPkgNm.DataTextField = "PackageName";
            ddlPkgNm.DataBind();
            ddlPkgNm.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }


    }

    protected void FillPickUpDetails()
    {
        objPick = new PickUp();
        lstPick = new List<PickUp>();
        try
        {

            objPick.Action = "T";
            objPick.intTourPackageId = Convert.ToInt32(ddlPkgNm.SelectedValue);
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                lstPick = proxy.GetLSSPickUpPoint(objPick);
            }
            if (lstPick.Count > 0)
            {
                grdTag.DataSource = lstPick;
                grdTag.DataBind();
                btnSubmit.Visible = true;
            }
            else
            {
                btnSubmit.Visible = false;
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            lstPick = null;
            objPick = null;
        }
    }

    private void AddTagPickUp()
    {
        try
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            objPick = new PickUp();
            objPick.Action = "TP";
            objPick.intTourPackageId = Convert.ToInt32(ddlPkgNm.SelectedValue);
            objPick.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            objPick.XML = CommonHelper.SerializeToXMLString(GetXMLData());
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                RetValue = proxy.AddLSSPickUpPoint(objPick);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            //if (rtnVal[0] == "1" )
            //{
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='TagLSS_PickUpPoint.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
            //}
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        finally
        {
            objPick = null;
        }
    }
    protected List<PickUp> GetXMLData()
    {
        List<PickUp> lstFaclty = new List<PickUp>();
        PickUp objXML = new PickUp();
        for (int i = 0; i <= grdTag.Rows.Count - 1; i++)
        {
            CheckBox chkItem = (CheckBox)grdTag.Rows[i].FindControl("chkSelectSingle");
            HiddenField hdnFacilityID = (HiddenField)grdTag.Rows[i].FindControl("hdnFacilityID");
            HiddenField hdnTagID = (HiddenField)grdTag.Rows[i].FindControl("hdnTagID");
            if (chkItem.Checked == true)
            {
                objXML = new PickUp();
                objXML.intPickupTagId = Convert.ToInt32(hdnTagID.Value);
                objXML.intPickUpId = Convert.ToInt32(hdnFacilityID.Value);
                lstFaclty.Add(objXML);
            }
        }
        return lstFaclty;
    }
    #endregion


    #region GridView Event
    protected void grdTag_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnStatus");
            CheckBox chkSelectSingle = (CheckBox)e.Row.FindControl("chkSelectSingle");
            if (hdnStatus.Value == "1")
            {
                chkSelectSingle.Checked = true;
            }
            else
            {
                chkSelectSingle.Checked = false;
            }
        }
    }

    #endregion

    protected void ddlTour_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillPickUpDetails();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddTagPickUp();
    }


}