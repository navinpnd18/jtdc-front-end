
#region Page Info
//**********************************************************************************************
// File Name             : TransportAffiliationAction.aspx
// Description           : This page approves Transport Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  02/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_TRANSPORT_AFFILIATION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using HotelAffiliationSVC;


    public partial class TransportAffiliationAction : System.Web.UI.Page
    {
            TransportAffiliationE objmng = new TransportAffiliationE();
            List<TransportAffiliationE> list = new List<TransportAffiliationE>();
            string strresult, message;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["intaffilid"] != null)
                {


                    GetData();
                }
            }
            txtApprovedt.Text = DateTime.Now.Date.ToString("dd-MMM-yyyy");
            txtApprovedt.Attributes.Add("readonly", "true");
            //txtContractStrted.Attributes.Add("readonly", "true");
            //txtContractEnded.Attributes.Add("readonly", "true");
            txtPayable.Attributes.Add("readonly", "true");
            GetAmount();
        }
        protected void GetData()
        {
            objmng = new TransportAffiliationE();
            objmng.Action = "GD";
            objmng.intaffilId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["intaffilid"]));

            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetTransportAffiliation(objmng);
            }
            foreach (var item in list)
            {
                txtApprovedt.Text = item.dtmapproveddt;
                //txtContractStrted.Text = item.dtmcontractstarteddt;
                //txtContractEnded.Text = item.dtmcontractendeddt;
             
            }
        }
        protected void GetAmount()
        {
            objmng = new TransportAffiliationE();
            objmng.Action = "Fee";


            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetTransportAffiliation(objmng);
            }
            foreach (var item in list)
            {

                txtPayable.Text = Convert.ToString(item.amount);
            }
            if (txtPayable.Text == string.Empty || txtPayable.Text == "0" || txtPayable.Text == "0.00")
            {
                lblMsg.Visible = true;
            }
            else
            {
                lblMsg.Visible = false;
            }
        }
        private void TakeAction()
        {
            try
            {
                if (Request.QueryString["intpropertyid"] != null)
                {
                    objmng.PropertyID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["intpropertyid"]));
                }
                if (Request.QueryString["intNoofApproval"] != null)
                {
                    objmng.intNoofApproval = Convert.ToInt32(Server.UrlDecode( Request.QueryString["intNoofApproval"]));
                }
                if (Request.QueryString["intaffilid"] != null)
                {
                    objmng.intaffilId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["intaffilid"]));
                }
                if (Request.QueryString["intlevelid"] != null)
                {
                    objmng.intlevelid = Convert.ToInt32( Server.UrlDecode( Request.QueryString["intlevelid"]));
                }
                if (Request.QueryString["vchapplicationno"] != null)
                {
                    objmng.vchApplicationNo =Server.UrlDecode( Request.QueryString["vchapplicationno"]);
                }
              
                objmng.vchRemark = txtActionInfo.Text;
               
                    objmng.dtmapproveddt = txtApprovedt.Text;
               
                    //objmng.dtmcontractendeddt = txtContractEnded.Text;
                    //objmng.dtmcontractstarteddt = txtContractStrted.Text;
                
                    if (txtPayable.Text == "")
                    {
                        txtPayable.Text = "0.00";
                    }
                    objmng.amount = Convert.ToDecimal(txtPayable.Text);
                    
               
                objmng.CreatedBy = Convert.ToInt32(Session["DesigID"]);
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {

                    strresult = proxy.ManageTransportAffiliation(objmng);


                }
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewAplcsnStusTrasprt.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewAplcsnStusTrasprt.aspx?linkm=G6&linkn=40&btn=56&tab=77&ranNum=FEBEFE1CC5C87748EA02036DBE9E3D67'", true);
                //window.location='viewAplcsnStusTrasprt.aspx?linkm=G15&linkn=30&btn=17&tab=134';


            }

            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        protected string ValidateAll()
        {
            try
            {


                if (txtApprovedt.Text == string.Empty)
                {
                    return txtApprovedt.ClientID + ";Please enter Approve Date !";
                }
                //if (txtContractStrted.Text == string.Empty)
                //{
                //    return txtContractStrted.ClientID + ";Please enter Contract From !";
                //}
                //if (txtContractEnded.Text == string.Empty)
                //{
                //    return txtContractEnded.ClientID + ";Please enter Contract To !";
                //}
                if (CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPayable, "Payable", 10) != "PASS")
                {

                    return txtPayable.ClientID + ";" + CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPayable, "Payable", 10);

                }
                if (txtActionInfo.Text == string.Empty)
                {
                    return txtActionInfo.ClientID + ";Please enter Remark   !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtActionInfo, "enter Remark") != "PASS")
                    {
                        return txtActionInfo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtActionInfo, "enter Remark");
                    }
                }
                return "1";
            }
            catch { return txtApprovedt.ClientID + ";Sorry ! You can not Approve/Reject !"; }
        }

        protected string ValidateReject()
        {
            try
            {


                if (txtApprovedt.Text == string.Empty)
                {
                    return txtApprovedt.ClientID + ";Please enter Approve Date !";
                }

                if (txtActionInfo.Text == string.Empty)
                {
                    return txtActionInfo.ClientID + ";Please enter Remark   !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtActionInfo, "enter Remark") != "PASS")
                    {
                        return txtActionInfo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtActionInfo, "enter Remark");
                    }

                }
                return "1";
            }
            catch { return txtApprovedt.ClientID + ";Sorry ! You can not Approve/Reject !"; }
        }


        protected void btnSub_Click(object sender, EventArgs e)
        {
           // objmng.intApprovalSts = 1;
             try
            {

                if ((strresult = ValidateAll()) == "1")
                {
                    objmng.Action = "T";
                    if (Request.QueryString["intApprovalSts"] != null)
                    {
                        objmng.intApprovalSts = Convert.ToInt32(Request.QueryString["intApprovalSts"]);

                    }
                    TakeAction();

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
        }
        finally
        {
            objmng = null;
        }
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            //objmng.intApprovalSts = 2;

              try
            {

                if ((strresult = ValidateReject()) == "1")
                {

            objmng.Action = "RE";
            TakeAction();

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
              }
              finally
              {
                  objmng = null;
              }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='viewAplcsnStusTrasprt.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            //window.location='viewAplcsnStusTrasprt.aspx?&linkm=G15&linkn=30&btn=17&tab=134';
        }
    }
