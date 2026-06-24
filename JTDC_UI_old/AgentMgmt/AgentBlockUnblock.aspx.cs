using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;



public partial class AgentBlockUnblock : System.Web.UI.Page
{
    AgentAffiliationE objmng = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    string strresult, message;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            txtEffdt.Attributes.Add("readonly", "readonly");
            txtEffdt.Text = DateTime.Now.ToString("dd-MMM-yyyy");
        }
        if (Request.QueryString["intaffilid"] != null)
        {
            if (Request.QueryString["intBlockSts"] != null)
            {
                if ( Server.UrlDecode( Request.QueryString["intBlockSts"]) == "0")
                {
                    btnSub.Text = "Block";
                }
                else if (Server.UrlDecode( Request.QueryString["intBlockSts"]) == "1")
                {
                    btnSub.Text = "Unblock";
                }
            }
        }
    }
    protected string ValidateAll()
    {
        try
        {
            if (txtEffdt.Text == string.Empty)
            {
                return txtEffdt.ClientID + ";Please enter Effective date !";
            }
            if (txtRemrk.Text == string.Empty)
            {
                return txtRemrk.ClientID + ";Please enter Remark !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtRemrk, "enter Remark") != "PASS")
                {
                    return txtRemrk.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRemrk, "enter Remark");
                }
            }

            return "1";
        }
        catch { return txtEffdt.ClientID + ";Sorry ! You can not add Effective date !"; }
    }

    protected void btnSub_Click(object sender, EventArgs e)
    {


        TakeAction();

    }

    private void TakeAction()
    {
        try
        {
            if ((strresult = ValidateAll()) == "1")
            {



                objmng.Action = "BLKO";
                if (btnSub.Text == "Block")
                {
                    objmng.intBlockSts = 1;
                    objmng.vchBlockRemrk = txtRemrk.Text;
                    objmng.vchBlockEffectiveDt = txtEffdt.Text;

                }
                else if (btnSub.Text == "Unblock")
                {
                    objmng.intBlockSts = 0;
                    objmng.vchUnblockRmrk = txtRemrk.Text;
                    objmng.vchEffectiveDt = txtEffdt.Text;
                }

                objmng.CreatedBy = Convert.ToInt32(Request.QueryString["UserId"]);

                if (Request.QueryString["intaffilid"] != null)
                {
                    objmng.PropertyID = Convert.ToInt32(Request.QueryString["intaffilid"]);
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
                    using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                    {

                        strresult = proxy.ManageAgentBlockUnblock(objmng);


                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='BlockUnblockTAView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    //window.location='BlockUnblockTAView.aspx?linkm=G2&linkn=6&btn=41&tab=50';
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

            throw new Exception(ex.Message);
        }

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Are you sure? You want to cancel!'))window.location='BlockUnblockTAView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "'", true);
    }
    //window.location='BlockUnblockTAView.aspx?linkm=G2&linkn=6&btn=41&tab=50
    
}
