
#region Page Info
//**********************************************************************************************
// File Name             : uploadRTIGuideLine.aspx
// Description           : This page add RTI GuideLine
// Created by            :  Subhashree Chinaray
// Created on            :  01/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_CC_ManageRTI
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;



public partial class uploadRTIGuideLine : System.Web.UI.Page
{
    RTIE objRTI = new RTIE();
    string result, strMsg;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["UGId"]))
            {

                GetData();
            }
        }
    }

    private void ClearAll()
    {
        txtFromdt.Text = string.Empty;
        txtTodt.Text = string.Empty;
        ckeDesc.Text = string.Empty;
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearAll();
    }


    #region "Function for Serverside validation"
    public string SvrSdValidation()
    {
        try
        {
            TextBox1.Text = Server.HtmlDecode(ckeDesc.Text);
            strMsg = CommonHelper.ValidateCKEditor(TextBox1, "Enter guide line ");
            if (strMsg != "PASS")
            {
                return strMsg;
            }


            return "1";
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        try
        {
            if (txtFromdt.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('From date can't left blank!');", true);

            }

            else if (txtTodt.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('To date can't left blank!');", true);

            }

            else if (SvrSdValidation() == "1")
            {


                if (Request.QueryString["UGId"] == null)
                {
                    objRTI.Action = "UG";
                    objRTI.RTIId = 0;
                }
                else
                {
                    objRTI.Action = "UUG";
                    objRTI.RTIId = Convert.ToInt32(Request.QueryString["UGId"]);
                }

                objRTI.Fromdt = txtFromdt.Text.Trim();
                objRTI.Todt = txtTodt.Text.Trim();
                objRTI.UploadedGuideLine = ckeDesc.Text;
                objRTI.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
                {

                    result = proxy.ManageRTI(objRTI);

                }

                if (!string.IsNullOrEmpty(result))
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(result)) + "');window.location='viewUploadGuideLine.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    ClearAll();
                }

            }

            else
            {
                strMsg = SvrSdValidation();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strMsg + "');", true);
            }

        }
        catch (Exception ex)
        {

            objRTI = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(result)) + "');window.location='viewUploadGuideLine.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

        }

    }

    private void GetData()
    {
        objRTI.Action = "EUG";
        objRTI.RTIId = Convert.ToInt32(Request.QueryString["UGId"].ToString());
        List<RTIE> list = new List<RTIE>();
        using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
        {
            list = proxy.GetRTIList(objRTI);
        }

        foreach (var item in list)
        {
            txtFromdt.Text = item.Fromdt;
            txtTodt.Text = item.Todt;
            ckeDesc.Text = item.UploadedGuideLine;


        }
    }
}
