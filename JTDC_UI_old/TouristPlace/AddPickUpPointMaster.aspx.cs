#region Page Info
//**********************************************************************************************
// File Name             : AddPickUpPointMaster.aspx.cs
// Description           : This page add pickup point
// Created by            : Subhashree Chinaray
// Created on            :  03/10/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
                                                                                                                                 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_PICKUPPOINT
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using System.ServiceModel;
public partial class TouristPlace_AddPickUpPointMaster : System.Web.UI.Page
{

    #region Member Veriable

    PickUp objPick = new PickUp();
    List<PickUp> lstpick = new List<PickUp>();
    string strRetval = string.Empty;
    string message = string.Empty;

    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!Page.IsPostBack)
        {
            txtPickUp.Focus();
            if (!string.IsNullOrEmpty(Request.QueryString["PId"]))
            {
                GetData();
                ButtonText();
            }
        }
        txtPickUpTime.Attributes.Add("readonly","true");
    }

    #region Member Function
  

    
    protected string ValidateAll()
    {
        try
        {

            if (txtPickUp.Text == string.Empty)
            {
                return txtPickUp.ClientID + ";Please Enter PickUp Point !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtPickUp, "PickUp Point ") != "PASS")
                {
                    return txtPickUp.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtPickUp, "PickUp Point");
                }
            }
            if (txtPickUpTime.Text == string.Empty)
            {
                return txtPickUpTime.ClientID + ";Please Enter PickUp Time !";
            }
            if (txtPickUpTime.Text != string.Empty)
            {

                if (CommonHelper.ValidateTextbox_First_Char(txtPickUpTime, " PickUp Time ") != "PASS")
                {
                    return txtPickUpTime.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtPickUpTime, " PickUp Time ");
                }


            }
            //if(grvProperty.Rows.Count==0)
            //{
            //    return txtDescription.ClientID + ";Please Add Photo Details !";
            //}
            return "1";
        }
        catch { return txtPickUp.ClientID + ";Sorry ! You can not add PickUp Point !"; }
    }

    private void AddPickUpPoint()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        objPick = new PickUp();
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {
                //if (ViewState["CurrentList"] == null || ((List<FacilityMaster>)ViewState["CurrentList"]).Count == 0)
                //{
                //    strRetval = txtFaciTitle.ClientID + ";Please Add Facility details !";
                //    string[] outValues = strRetval.Split(';');
                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                //    outValues = null;
                //}
                //else
                //{

                objPick.Action = "A";
                objPick.intPickUpId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["PId"]));
                objPick.vchPickUpPtNm = txtPickUp.Text;
                objPick.vchPickUpTime = txtPickUpTime.Text;

                objPick.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    RetValue = proxy.AddPickUpPoint(objPick);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                if (hdnId.Value == "0")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AddPickUpPointMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewPickUpMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
            }
            //}
            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }
        }

        catch (FaultException ex)
        {
            objPick = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        catch { objPick = null; strRetval = null; }
        finally { objPick = null; }
    }

    public void GetData()
    {
        objPick = new PickUp();
        lstpick = new List<PickUp>();
        try
        {
            objPick.Action = "V";
            objPick.intPickUpId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["PId"]));
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                lstpick = proxy.GetPickUpPoint(objPick);
            }
            if (lstpick.Count > 0)
            {
                foreach (var item in lstpick)
                {
                    hdnId.Value = item.intPickUpId.ToString();
                    txtPickUp.Text = item.vchPickUpPtNm;
                    txtPickUpTime.Text = item.vchPickUpTime;
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objPick = null;
            lstpick = null;
        }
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

    #region Button Click

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddPickUpPoint();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (hdnId.Value == "0")
        {
            txtPickUp.Text = string.Empty;
            txtPickUpTime.Text = string.Empty;
            ButtonText();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='viewPickUpMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
    }
    #endregion


  

}