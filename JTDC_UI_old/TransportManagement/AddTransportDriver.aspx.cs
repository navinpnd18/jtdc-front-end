

#region Page Info
//**********************************************************************************************
// File Name             : AddTransportDriver.aspx.cs
// Description           : This page add Category
// Created by            :  Subhashree Chinaray
// Created on            :  01/09/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;

public partial class TransportManagement_AddTransportDriver : System.Web.UI.Page
{

    #region MemberFunction
    ManageVehicle objMangeVehicle = new ManageVehicle();
    string message = string.Empty;
    string strRetval = string.Empty;
    #endregion
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            this.Form.DefaultFocus = txtDriverNm.ClientID;
            this.Form.DefaultButton = btnSubmit.UniqueID;
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                GetData();
                ButtonText();
            }
        }
    }
    #endregion
    #region Member Function
    private void AddDriver()
    {

        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {
                if (Request.QueryString["CId"] == null)
                {
                    objMangeVehicle.Action = "AD";
                    objMangeVehicle.intDriverId = 0;
                }
                else
                {
                    objMangeVehicle.Action = "UD";
                    objMangeVehicle.intDriverId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                }

                objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objMangeVehicle.vchDriverName = txtDriverNm.Text.Trim();
                objMangeVehicle.vchMob = txtMobile.Text.Trim();
                objMangeVehicle.vchVehicleNo = txtVehicleNo.Text.Trim();
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    strRetval = proxy.AddBookingDetails(objMangeVehicle);
                }
                string[] rtnVal = new string[2];
                rtnVal = strRetval.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                if (hdnId.Value == "0")
                {

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AddTransportDriver.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewTransportDriver.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
            }
            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
            }
        }

        catch { objMangeVehicle = null; strRetval = null; }
        finally { objMangeVehicle = null; }
    }
    private void ClearAll()
    {
        txtDriverNm.Text = string.Empty;
        txtMobile.Text = string.Empty;
        txtVehicleNo.Text = string.Empty;
    }
    public void GetData()
    {
        objMangeVehicle.Action = "VD";
        objMangeVehicle.intDriverId = Convert.ToInt32( Server.UrlDecode( Request.QueryString["CId"].ToString()));

        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.ExploreVehicle(objMangeVehicle);
        }

        foreach (var item in list)
        {
            hdnId.Value = item.intDriverId.ToString();
            txtDriverNm.Text = item.vchDriverName.Trim();
            txtMobile.Text = item.vchMob.Trim();
            txtVehicleNo.Text = item.vchVehicleNo.Trim();

        }
    }
    protected string ValidateAll()
    {
        try
        {
            if (txtDriverNm.Text == string.Empty)
            {
                return txtDriverNm.ClientID + ";Please enter Driver Name !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtDriverNm, "Driver Name") != "PASS")
                {
                    return txtDriverNm.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDriverNm, "Driver Name");
                }

            }

            if (txtMobile.Text == string.Empty)
            {
                return txtMobile.ClientID + ";Please enter Mobile No. !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtMobile, "Mobile No.") != "PASS")
                {
                    return txtMobile.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtMobile, "Mobile No.");
                }

            }
            if (txtVehicleNo.Text == string.Empty)
            {
                return txtVehicleNo.ClientID + ";Please enter Vehicle No. !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtVehicleNo, "Vehicle No.") != "PASS")
                {
                    return txtVehicleNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtVehicleNo, "Vehicle No.");
                }

            }
            return "1";
        }
        catch { return txtDriverNm.ClientID + ";Sorry ! You can not add Driver details !"; }
    }
    private void ButtonText()
    {
        if (hdnId.Value == "0")
        {
            btnSubmit.Text = "Submit";
            btnReset.Text = "Reset";
        }
        else
        {
            btnSubmit.Text = "Update";
            btnReset.Text = "Cancel";
        }
    }
    #endregion
    #region Button Click event
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddDriver();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (hdnId.Value == "0")
        {
            try
            {
                ClearAll();
                ButtonText();
            }
            catch { }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewTransportDriver.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "'</script>", false);
        }
    }
    #endregion

}