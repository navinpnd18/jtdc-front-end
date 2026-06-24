#region Page Info
//**********************************************************************************************
// File Name             : TagFacility.aspx.cs
// Description           : This page is for tag hotel to facility
// Created by            :  Kunja Bihari Sahoo
// Created on            :  28/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_HOTEL_FACILITY_ADD,USP_JTDC_PROPERTY_HOTEL_FACILITY_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



    public partial class TagFacility : System.Web.UI.Page
    {
        FacilityMaster objFacility = new FacilityMaster();
        List<FacilityMaster> lstFacility = new List<FacilityMaster>();
        string strRetval = string.Empty;
        string message = string.Empty;
        private int pageSize = 10;
        private int pageIndex = 1;

        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
            if (!Page.IsPostBack)
            {
                FillHotel();
            }
        }

        #region Member Function
        protected void FillHotel()
        {
            objFacility = new FacilityMaster();
            lstFacility = new List<FacilityMaster>();
            try
            {

                objFacility.Action = "U";
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstFacility = proxy.ViewFacilityMaster(objFacility);
                }
                ddHotelName.DataSource = lstFacility;
                ddHotelName.DataValueField = "HotelID";
                ddHotelName.DataTextField = "HotelName";
                ddHotelName.DataBind();
                ddHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objFacility = null;
                lstFacility = null;
            }
        }

        protected void FillFacilityDetails()
        {
            objFacility = new FacilityMaster();
            lstFacility = new List<FacilityMaster>();
            try
            {

                objFacility.Action = "T";
                objFacility.HotelID = Convert.ToInt32(ddHotelName.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstFacility = proxy.ViewFacilityMaster(objFacility);
                }
                if (lstFacility.Count > 0)
                {
                    grdTag.DataSource = lstFacility;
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
                objFacility = null;
                lstFacility = null;
            }
        }

        private void AddTagFacility()
        {
            try
            {
                string strRetval = string.Empty;
                string RetValue = string.Empty;
                objFacility = new FacilityMaster();
                objFacility.Action = "TF";
                objFacility.HotelID = Convert.ToInt32(ddHotelName.SelectedValue);
                objFacility.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objFacility.XML = CommonHelper.SerializeToXMLString(GetXMLData());
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    RetValue = proxy.AddFacilityMaster(objFacility);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                if (rtnVal[0] == "1")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='TagFacility.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] +  "';", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            finally
            {
                objFacility = null;
            }
        }
        protected List<FacilityMaster> GetXMLData()
        {
            List<FacilityMaster> lstFaclty = new List<FacilityMaster>();
            FacilityMaster objXML = new FacilityMaster();
            for (int i = 0; i <= grdTag.Rows.Count - 1; i++)
            {
                CheckBox chkItem = (CheckBox)grdTag.Rows[i].FindControl("chkSelectSingle");
                HiddenField hdnFacilityID = (HiddenField)grdTag.Rows[i].FindControl("hdnFacilityID");
                HiddenField hdnTagID = (HiddenField)grdTag.Rows[i].FindControl("hdnTagID");
                if (chkItem.Checked == true)
                {
                    objXML = new FacilityMaster();
                    objXML.FacilityDetailID = Convert.ToInt32(hdnTagID.Value);
                    objXML.FacilityID = Convert.ToInt32(hdnFacilityID.Value);
                    lstFaclty.Add(objXML);
                }
            }
            return lstFaclty;
        }
        #endregion

        protected void grdTag_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnStatus");
                CheckBox chkSelectSingle =(CheckBox)e.Row.FindControl("chkSelectSingle");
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

        protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
        {
             FillFacilityDetails();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddTagFacility();
        }

        protected void ddlUnit_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
}
