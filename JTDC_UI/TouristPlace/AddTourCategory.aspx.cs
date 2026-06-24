#region Page Info
//**********************************************************************************************
// File Name             : AddTourCategory.aspx
// Description           : This page is for ADD AND UPDATE TOUR CATEGORY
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
using System.Text.RegularExpressions;


public partial class TouristPlace_AddTourCategory : System.Web.UI.Page
{
    TourPackage objtour = new TourPackage();
    List<TourPackage> lst = new List<TourPackage>();
    string message = string.Empty;
    string strRetval = string.Empty;
    char[] chararry = { '<', '>', '\'', '\"','%','!','=' };
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            //FillTour();
           
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                hdnCID.Value =Server.UrlDecode( Request.QueryString["CId"]);
                GetData();
                ButtonText();
            }
            else
            {
                hdnCID.Value = "0";
            }
        }


    }
    #endregion

    #region Member Function
    private void ClearAll()
    {
        txtCategoryE.Text = string.Empty;
        txtCategoryH.Text = string.Empty;
        txtSniptE.Text = string.Empty;
        txtSniptH.Text = string.Empty;
        txtSeqNo.Text = string.Empty;

    }
    public void GetData()
    {
        objtour = new TourPackage();
        lst = new List<TourPackage>();
        objtour.Action = "ETC";
        objtour.intTourCategoryId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            lst = proxy.DisplayTourCatrgory(objtour);
        }

        foreach (var item in lst)
        {
            hdnId.Value = item.intTourCategoryId.ToString();
            txtCategoryE.Text = item.vchTouristCategoryNameE.ToString();
            txtCategoryH.Text = item.nvchTouristCategoryNameH.ToString();
            txtSniptE.Text = item.vchSnipetE;
            txtSniptH.Text = item.nvchSnipetH;
            txtSeqNo.Text = item.intSqNo.ToString();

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

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Add();
    }

    protected string ValidateAll()
    {
        try
        {
            if (txtCategoryE.Text == string.Empty)
            {

                return txtCategoryE.ClientID + ";Please enter Category Name (In English) !";
            }
            else
            {

                if (txtCategoryE.Text[0] == '!' || txtCategoryE.Text[0] == '@' || txtCategoryE.Text[0] == '#' || txtCategoryE.Text[0] == '$' || txtCategoryE.Text[0] == '%' || txtCategoryE.Text[0] == '^' || txtCategoryE.Text[0] == '&' ||
                   txtCategoryE.Text[0] == '*' || txtCategoryE.Text[0] == '(' || txtCategoryE.Text[0] == ')' || txtCategoryE.Text[0] == '-' || txtCategoryE.Text[0] == '_' || txtCategoryE.Text[0] == '+' || txtCategoryE.Text[0] == '=' ||
                   txtCategoryE.Text[0] == '{' || txtCategoryE.Text[0] == '}' || txtCategoryE.Text[0] == '[' || txtCategoryE.Text[0] == ']' || txtCategoryE.Text[0] == '|' || txtCategoryE.Text[0] == ';' || txtCategoryE.Text[0] == ':' ||
                   txtCategoryE.Text[0] == '<' || txtCategoryE.Text[0] == '>' || txtCategoryE.Text[0] == '?' || txtCategoryE.Text[0] == ',' || txtCategoryE.Text[0] == '.' || txtCategoryE.Text[0] == '/' || txtCategoryE.Text[0] == '\\' ||
                   txtCategoryE.Text[0] == '~' || txtCategoryE.Text[0] == '`' || txtCategoryE.Text[0] == '\'' || txtCategoryE.Text[0] == '\"')
                {

                    return txtCategoryE.ClientID + ";Cannot allow special characters in 1st place of Category Name (In English) !";

                }

                
                if (chararry.Any(c => txtCategoryE.Text.Contains(c)))
                {
                    return txtCategoryE.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in enter Category Name (In English) !";


                }
                
            }
            if (txtCategoryH.Text == string.Empty)
            {
                return txtCategoryH.ClientID + ";Please enter Category Name (In Hindi) !";
            }
            else
            {
                if (txtCategoryH.Text[0] == '!' || txtCategoryH.Text[0] == '@' || txtCategoryH.Text[0] == '#' || txtCategoryH.Text[0] == '$' || txtCategoryH.Text[0] == '%' || txtCategoryH.Text[0] == '^' || txtCategoryH.Text[0] == '&' ||
                  txtCategoryH.Text[0] == '*' || txtCategoryH.Text[0] == '(' || txtCategoryH.Text[0] == ')' || txtCategoryH.Text[0] == '-' || txtCategoryH.Text[0] == '_' || txtCategoryH.Text[0] == '+' || txtCategoryH.Text[0] == '=' ||
                  txtCategoryH.Text[0] == '{' || txtCategoryH.Text[0] == '}' || txtCategoryH.Text[0] == '[' || txtCategoryH.Text[0] == ']' || txtCategoryH.Text[0] == '|' || txtCategoryH.Text[0] == ';' || txtCategoryH.Text[0] == ':' ||
                  txtCategoryH.Text[0] == '<' || txtCategoryH.Text[0] == '>' || txtCategoryH.Text[0] == '?' || txtCategoryH.Text[0] == ',' || txtCategoryH.Text[0] == '.' || txtCategoryH.Text[0] == '/' || txtCategoryH.Text[0] == '\\' ||
                  txtCategoryH.Text[0] == '~' || txtCategoryH.Text[0] == '`' || txtCategoryH.Text[0] == '\'' || txtCategoryH.Text[0] == '\"')
                {

                    return txtCategoryH.ClientID + ";Cannot allow special characters in 1st place of Category Name (In Hindi) !";

                }

                if (chararry.Any(c => txtCategoryH.Text.Contains(c)))
                {
                    return txtCategoryH.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in enter Category Name (In Hindi) !";

                }
                
            }
            if (txtSniptE.Text == string.Empty)
            {
                return txtSniptE.ClientID + ";Please enter Snippet (In English) !";
            }
            else
            {

                if (txtSniptE.Text[0] == '!' || txtSniptE.Text[0] == '@' || txtSniptE.Text[0] == '#' || txtSniptE.Text[0] == '$' || txtSniptE.Text[0] == '%' || txtSniptE.Text[0] == '^' || txtSniptE.Text[0] == '&' ||
                 txtSniptE.Text[0] == '*' || txtSniptE.Text[0] == '(' || txtSniptE.Text[0] == ')' || txtSniptE.Text[0] == '-' || txtSniptE.Text[0] == '_' || txtSniptE.Text[0] == '+' || txtSniptE.Text[0] == '=' ||
                 txtSniptE.Text[0] == '{' || txtSniptE.Text[0] == '}' || txtSniptE.Text[0] == '[' || txtSniptE.Text[0] == ']' || txtSniptE.Text[0] == '|' || txtSniptE.Text[0] == ';' || txtSniptE.Text[0] == ':' ||
                 txtSniptE.Text[0] == '<' || txtSniptE.Text[0] == '>' || txtSniptE.Text[0] == '?' || txtSniptE.Text[0] == ',' || txtSniptE.Text[0] == '.' || txtSniptE.Text[0] == '/' || txtSniptE.Text[0] == '\\' ||
                 txtSniptE.Text[0] == '~' || txtSniptE.Text[0] == '`' || txtSniptE.Text[0] == '\'' || txtSniptE.Text[0] == '\"')
                {

                    return txtSniptE.ClientID + ";Cannot allow special characters in 1st place of Snippet (In English) !";

                }
                //if (chararry.Any(c => txtSniptE.Text.Contains(c)))
                //{
                //    return txtSniptE.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in enter Snippet (In English) !";

                //}
            }
            if (txtSniptH.Text == string.Empty)
            {
                return txtSniptH.ClientID + ";Please enter Snippet (In Hindi) !";
            }
            else
            {
                if (txtSniptH.Text[0] == '!' || txtSniptH.Text[0] == '@' || txtSniptH.Text[0] == '#' || txtSniptH.Text[0] == '$' || txtSniptH.Text[0] == '%' || txtSniptH.Text[0] == '^' || txtSniptH.Text[0] == '&' ||
                 txtSniptH.Text[0] == '*' || txtSniptH.Text[0] == '(' || txtSniptH.Text[0] == ')' || txtSniptH.Text[0] == '-' || txtSniptH.Text[0] == '_' || txtSniptH.Text[0] == '+' || txtSniptH.Text[0] == '=' ||
                 txtSniptH.Text[0] == '{' || txtSniptH.Text[0] == '}' || txtSniptH.Text[0] == '[' || txtSniptH.Text[0] == ']' || txtSniptH.Text[0] == '|' || txtSniptH.Text[0] == ';' || txtSniptH.Text[0] == ':' ||
                 txtSniptH.Text[0] == '<' || txtSniptH.Text[0] == '>' || txtSniptH.Text[0] == '?' || txtSniptH.Text[0] == ',' || txtSniptH.Text[0] == '.' || txtSniptH.Text[0] == '/' || txtSniptH.Text[0] == '\\' ||
                 txtSniptH.Text[0] == '~' || txtSniptH.Text[0] == '`' || txtSniptH.Text[0] == '\'' || txtSniptH.Text[0] == '\"')
                {

                    return txtSniptH.ClientID + ";Cannot allow special characters in 1st place of Snippet (In Hindi) !";

                }
                if (chararry.Any(c => txtSniptH.Text.Contains(c)))
                {
                    return txtSniptH.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in enter Snippet (In Hindi) !";

                }
            }
            if (txtSeqNo.Text == string.Empty)
            {
                return txtSeqNo.ClientID + ";Please enter Sequence No. !";
            }
           
            return "1";
        }
        catch { return txtCategoryE.ClientID + ";Sorry ! You can not add Category details !"; }
    }
    private void Add()
    {
        objtour = new TourPackage();
        lst = new List<TourPackage>();

        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {

                if (hdnCID.Value != "0")
                {

                    objtour.Action = "UTC";
                    objtour.intTourCategoryId = Convert.ToInt32(hdnCID.Value);

                }
                else
                {
                    objtour.Action = "ATC";
                }

                objtour.intTourCategoryId = Convert.ToInt32(hdnCID.Value);
                objtour.vchTouristCategoryNameE = txtCategoryE.Text;
                objtour.nvchTouristCategoryNameH = txtCategoryH.Text;
                objtour.vchSnipetE = txtSniptE.Text;
                objtour.nvchSnipetH = txtSniptH.Text;
                objtour.intSqNo = Convert.ToInt32(txtSeqNo.Text);

                objtour.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());


                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    strRetval = proxy.AddTourCategory(objtour);
                }


                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewTourCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }

        }

        catch (Exception ex) { throw ex; }
        finally { objtour = null; strRetval = null; }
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
            catch (Exception ex)
            {
                throw ex;
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewTourCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "'</script>", false);
        }
    }
}