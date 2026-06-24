using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using CommonService;
using TenderProcess;


    public partial class CommitteSetup : System.Web.UI.Page
    {
        #region Member Variables
        Tender objt = new Tender();
        List<Tender> listT = new List<Tender>();
        string retVal = "";
       
        #endregion 

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                FillddTenderNo(); fillUser();
                if (!string.IsNullOrEmpty(Request.QueryString["CID"]))
                {
                    GetData(sender,e);
                    
                    hdnfldSubmit.Value = "1";
                    btnSubmit.Text = "Update";
                    btnReset.Text = "Cancel";
                }
               
            } 
        }
        public void GetData(object sender, EventArgs e)
        {
            objt.Action = "V";
            objt.commitsetid = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CID"].ToString()));
            List<Tender> list = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                list = proxy.ViewCommittee(objt);
            }
           
            foreach (var item in list)
            {
                ddlTenderNo.SelectedValue = item.TenderNo.ToString();
                ddlTenderNo_SelectedIndexChanged(sender, e);
                ddworkno.SelectedValue = item.TenderId.ToString();
                ddtype.SelectedValue = item.committype.ToString();
                txtDescription.Text = item.commitdesc.Trim();
                foreach (string ItemID in item.commitmembers.Split('~'))
                {
                    lstcmtmembers.Items.FindByValue(ItemID).Selected = true;
                }
                //fillUserForEdit();
                //lstcmtmembers.Items.Add(new ListItem(item.commitmembers.ToString(), ""));
            }
        }
        public void fillUser()
        {
            try
            {
                objt = new Tender();
                objt.Action = "E";
                List<Tender> list = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    list = proxy.ViewCommittee(objt);
                }

                if (list.Count > 0)
                {
                    lstcmtmembers.DataSource = list;
                }
                else
                    lstcmtmembers.DataSource = null;
                lstcmtmembers.DataTextField = "commitmembers";
                lstcmtmembers.DataValueField = "commitsetid";
                lstcmtmembers.DataBind();
            }
            catch (Exception ex)
            { }
        }
        public void fillUserForEdit()
        {
            try
            {
                objt = new Tender();
                objt.Action = "F";
                objt.TenderId = int.Parse(ddworkno.SelectedValue);
                List<Tender> list = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    list = proxy.ViewCommittee(objt);
                }

                if (list.Count > 0)
                {

                    foreach (string ItemID in list[0].commitmembers.Split('~'))
                        {
                            lstcmtmembers.Items.FindByValue(ItemID).Selected = true;
                        }

                    //foreach (item in list[0].commitmembers.Split('~'))
                    //{
                    //    lstcmtmembers. += ","+list[i].commitmembers.ToString();
                    //}
                    //lstcmtmembers.Items.Add(list[0].commitmembers);
                }
                else
                    lstcmtmembers.Items.Remove(list[0].commitmembers);
                //lstcmtmembers.DataTextField = "commitmembers";
                //lstcmtmembers.DataValueField = "commitsetid";
                //lstcmtmembers.DataBind();
            }
            catch (Exception ex)
            { }
        }
        public void FillddTenderNo()
        {
            objt.Action = "P";
            List<Tender> lstdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstdp = proxy.Fillddlst(objt);
            }
            ddlTenderNo.DataSource = lstdp;
            ddlTenderNo.DataValueField = "TenderNo";
            ddlTenderNo.DataTextField = "TenderNo";
            ddlTenderNo.DataBind();
            ddlTenderNo.Items.Insert(0, new ListItem("--SELECT--", "0"));

        }
        public void Fillddworkno(string strTndNo)
        {
            objt.Action = "F";
            objt.TenderNo = strTndNo;
            List<Tender> lstwdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstwdp = proxy.FillWNddlst(objt);
            }
            ddworkno.DataSource = lstwdp;
            ddworkno.DataValueField = "TenderId";
            ddworkno.DataTextField = "WorkNo";
            ddworkno.DataBind();
            ddworkno.Items.Insert(0, new ListItem("--SELECT--", "0"));

        }
        #region Member Function
        private void CreateCommittesetup()
        {
            try
            {
                if (Request.QueryString["CID"] == null)
                {
                    objt.Action = "A";
                    objt.commitsetid= 0;
                }
                else
                {
                    objt.Action = "U";
                    objt.commitsetid = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CID"]));
                }  
                
                //objt.TenderNo = Convert.ToString(ddlTenderNo.SelectedValue);
                objt.TenderId = int.Parse(ddworkno.SelectedValue);
                foreach (ListItem item in lstcmtmembers.Items)
                {
                    if(item.Selected)
                        objt.commitsetids += item.Value+","; //lstcmtmembers.SelectedItem.Text.ToString();
                }
                objt.commitsetids = objt.commitsetids.Trim(',');
                objt.committype = ddtype.SelectedValue;
                objt.commitdesc = txtDescription.Text.ToString();
                
                objt.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageCommittee(objt);
                }

                switch (retVal)
                {
                    case "1":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                        break;
                    case "2":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='CommitteSetupView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                }
            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }

        }

        #endregion

        protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Fillddworkno(ddlTenderNo.SelectedValue);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            CreateCommittesetup();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            //ddlTenderNo.SelectedValue = "0";
            //ddworkno.SelectedValue = "0";
            //ddtype.SelectedValue = "0";
            //txtDescription.Text = "";
            if (string.IsNullOrEmpty(Request.QueryString["CID"]))
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to reset?');window.location.replace(window.location.href);", true);

            else
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='CommitteSetupView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        }

    }
