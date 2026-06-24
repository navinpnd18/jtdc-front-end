
#region Page Info
//**********************************************************************************************
// File Name             : VisitorBlkUblk.aspx
// Description           : This page used to block and unblock visitors
// Created by            :  Subhashree Chinaray
// Created on            :  05/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_USER_USERREGISTRATION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ManageUserSVC;

public partial class ManageUser_VisitorBlkUblk : System.Web.UI.Page
{
    #region MemberVariable
    ManageUserE objmng = new ManageUserE();
    List<ManageUserE> list = new List<ManageUserE>();
    string strresult, message;
    #endregion

    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["RegistrationId"] != null)
            {
                if (Request.QueryString["intBlockSts"] != null)
                {
                    if (Server.UrlDecode( Request.QueryString["intBlockSts"].ToString()) == "0")
                    {
                        btnSub.Text = "Block";
                    }
                    else if (Server.UrlDecode( Request.QueryString["intBlockSts"].ToString() )== "1")
                    {
                        btnSub.Text = "Unblock";
                    }
                }
            }
            txtEffdt.Text = DateTime.Now.Date.ToString("dd-MMM-yyyy");
            txtEffdt.Attributes.Add("readonly", "true");
        }

    }

    #endregion

    #region PageEvent


    protected string ValidateAll()
    {
        try
        {

            if (txtEffdt.Text == string.Empty)
            {
                return txtEffdt.ClientID + ";Please enter Effective Date !";
            }
            
           
            if (txtRemrk.Text == string.Empty)
            {
                return txtRemrk.ClientID + ";Please enter Remark  !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtRemrk, "Remark ") != "PASS")
                {
                    return txtRemrk.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRemrk, "Remark");
                }
            }

            return "1";
        }
        catch { return txtEffdt.ClientID + ";Sorry ! You can not Block or Unblock Visitor !"; }



    }


    protected void btnSub_Click(object sender, EventArgs e)
    {
        TakeAction();
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //window.location='ViewVisitor.aspx?linkm=G21&linkn=80&btn=137&tab=244';
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ViewVisitor.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }

    #endregion


    #region MemberFunction
   
    private void TakeAction()
    {
        try
        {
            if ((strresult = ValidateAll()) == "1")
            {

                objmng = new ManageUserE();
                objmng.Action = "BLK";
                if (btnSub.Text == "Block")
                {
                    objmng.intBlockUnblockId = 1;
                    objmng.vchBlkRemrk = txtRemrk.Text;
                    objmng.dtBlkEffective = txtEffdt.Text;

                }
                else if (btnSub.Text == "Unblock")
                {
                    objmng.intBlockUnblockId = 0;
                    objmng.vchBlkRemrk = txtRemrk.Text;
                    objmng.dtBlkEffective = txtEffdt.Text;
                }

                objmng.CreatedBy = Convert.ToInt32(Session["UserId"]);

                if (Request.QueryString["RegistrationId"] != null)
                {
                    objmng.intUserId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["RegistrationId"]));
                }

                if (txtRemrk.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please enter remark !');", true);

                }
                else if (txtEffdt.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please select effective date !');", true);
                }
                else
                {
                    using (ManageUserBalClient proxy = new ManageUserBalClient())
                    {

                        strresult = proxy.ManageVisitor(objmng);


                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));
                    //window.location='ViewVisitor.aspx?linkm=G21&linkn=80&btn=137&tab=244';
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVisitor.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
            }
            else
            {
                string[] outValues = strresult.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }
        }
        catch (Exception ex)
        {

            objmng = null;
            strresult = null;
            throw new Exception(ex.Message);
        }
        finally
        {
            objmng = null;
        }
    }
    #endregion
}