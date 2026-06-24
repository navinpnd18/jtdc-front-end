using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using System.ServiceModel;



    public partial class takeActionVisitorExperience : System.Web.UI.Page
    {
        CustomerReviewE objCust = new CustomerReviewE();
        string strRetval, message;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtReviewdt.Text = DateTime.Now.Date.ToString("dd-MMM-yyyy");
                txtReviewdt.Attributes.Add("readonly","true");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtRemark.Text = "";
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='VisitorReviewStatusWebsite.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            //window.location='VisitorReviewStatusWebsite.aspx?linkm=G16&linkn=68&btn=103&tab=170'
        }

        protected string ValidateAll()
        {
            try
            {

                if (txtReviewdt.Text == string.Empty)
                {
                    return txtReviewdt.ClientID + ";Please enter Date !";
                }
                if (txtRemark.Text == string.Empty)
                {
                    return txtRemark.ClientID + ";Please enter Remark !";
                }
                if (txtRemark.Text != string.Empty)
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtRemark, "Remark") != "PASS")
                    {
                        return txtRemark.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRemark, "Remark");
                    }
                }

                return "1";
            }
            catch { return txtReviewdt.ClientID + ";Sorry ! You can not Approve/Reject !"; }



        }


        protected void btnSub_Click(object sender, EventArgs e)
        {
            try
        {

            if ((strRetval = ValidateAll()) == "1")
            {
            objCust.ApproveSts = 1;
            TakeAction();
            }


            else
            {
                string[] outValues = strRetval.Split(';');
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
                objCust = null;
            }
        }
        protected void btnReject_Click(object sender, EventArgs e)
        {
             try
        {

            if ((strRetval = ValidateAll()) == "1")
            {
            objCust.RejectSts = 1;
            TakeAction();
            }


            else
            {
                string[] outValues = strRetval.Split(';');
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
                 objCust = null;
             }
        }


        private void TakeAction()
        {
            try
            {
                if (!string.IsNullOrEmpty(Request.QueryString["ReviewId"]))
                {

                    objCust.Action = "U";
                    objCust.ReviewId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["ReviewId"]));
                }

                objCust.TakeActionDate = txtReviewdt.Text;
                objCust.Remark = txtRemark.Text;

                objCust.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                using (PropertyManageBLClient clientobj = new PropertyManageBLClient())
                {
                    strRetval = clientobj.AddCustomerReview(objCust);

                }
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='VisitorReviewStatusWebsite.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                //window.location='VisitorReviewStatusWebsite.aspx?linkm=G16&linkn=68&btn=103&tab=170';
                
            }

            catch (Exception ex)
            {
                objCust = null;
                strRetval = string.Empty;
                throw new Exception(ex.Message);
            }
            finally
            {
                objCust = null;
            }
        }
    }
