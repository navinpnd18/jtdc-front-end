#region Page Info
//**********************************************************************************************
// File Name             : AddNotification.aspx.cs
// Description           : Manage Notification category details
// Created by            : Gaytri Prasad Das
// Created on            : 23-May-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_MANAGE_NOTIFIC_CATEGORY
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using CommonService;
using ManageUserSVC;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class ManageUser_AddNotification : System.Web.UI.Page
{
    #region "Declaration"
    string strMsg = string.Empty;
    string message = string.Empty;
    #endregion
    #region "PageLoad Event"
    protected void Page_Load(object sender, EventArgs e)
    {
        //this.Form.DefaultButton = this.btnSubmit.UniqueID.ToString();
        this.Form.DefaultFocus = txtCategory.ClientID;
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["CatgryId"] != null)
            {
                GetNotFicDtlsById(Convert.ToInt32(Request.QueryString["CatgryId"].ToString()));
                this.btnSubmit.Text = "Update";
                this.btnReset.Text = "Cancel";
            }
            else
            {
                this.btnSubmit.Text = "Submit";
                this.btnReset.Text = "Reset";
            }

        }
    }
    #endregion
    #region "Submit Button Click Event"


    protected string ValidateAll()
    {
        try
        {

            if (txtCategory.Text == string.Empty)
            {
                return txtCategory.ClientID + ";Please enter Category Name  !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtCategory, "Category Name") != "PASS")
                {
                    return txtCategory.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtCategory, "Category Name");
                }

            }
            if (txtDescrp.Text != string.Empty)
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtDescrp, "Description") != "PASS")
                {
                    return txtDescrp.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDescrp, "Description");
                }
            }

            return "1";
        }
        catch { return txtCategory.ClientID + ";Sorry ! You can not add Notification !"; }



    }




    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Notification objNotfic = new Notification();
        try
        {

            if ((strMsg = ValidateAll()) == "1")
            {

            if (Request.QueryString["CatgryId"] != null)
            {
                objNotfic.Action = "U";
                objNotfic.CategoryId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CatgryId"].ToString()));
            }
            else
            {
                objNotfic.Action = "A";
                objNotfic.CategoryId = 0;
            }
            objNotfic.CategoryName = txtCategory.Text.Trim();
            objNotfic.Description = txtDescrp.Text.Trim();
            objNotfic.IssueDate = DateTime.Now;
            objNotfic.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                strMsg = proxy.MngNotficCatgory(objNotfic);
            }
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
            if (strMsg == "4")
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
            }
            else if (strMsg == "1")
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='AddNotification.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
            }
            else if (strMsg == "2")
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewNotification.aspx?CatgryId=" +Server.UrlDecode( Request.QueryString["CatgryId"].ToString()) + "&ddlCatVal=" +Server.UrlDecode( Request.QueryString["ddlCatVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
            }
            else
            {
                if (Request.QueryString["CatgryId"] != null)
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewNotification.aspx?CatgryId=" +Server.UrlDecode( Request.QueryString["CatgryId"].ToString()) + "&ddlCatVal=" +Server.UrlDecode( Request.QueryString["ddlCatVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='AddNotification.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                }
            }

            }


             else
             {
                 string[] outValues = strMsg.Split(';');
                 ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                 outValues = null;
             }

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        finally
        {
            objNotfic = null;
        } 
    }
    #endregion
    #region "Reset Button Click Event"
    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["CatgryId"] != null)
        {
            Response.Redirect("ViewNotification.aspx?CatgryId=" +Server.UrlDecode( Request.QueryString["CatgryId"].ToString()) + "&ddlCatVal=" +Server.UrlDecode( Request.QueryString["ddlCatVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
        else
        {
            Response.Redirect("AddNotification.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
    }
    #endregion
    #region "Get Notification Category Details"
    private void GetNotFicDtlsById(int intDtlsId)
    {
        Notification objNotfic = new Notification();
        List<Notification> objLst = new List<Notification>();
        try
        {
            objNotfic.Action = "P";
            objNotfic.CategoryId = intDtlsId;
            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objLst = proxy.ViewNotficCatgoryDtls(objNotfic);
            }
            if (objLst.Count != 0)
            {
                txtCategory.Text = objLst[0].CategoryName;
                txtDescrp.Text = objLst[0].Description;
            }
            else
            {
                txtCategory.Text = "";
                txtDescrp.Text = "";
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objNotfic = null;
            objLst = null;
        }

    }
    #endregion
}