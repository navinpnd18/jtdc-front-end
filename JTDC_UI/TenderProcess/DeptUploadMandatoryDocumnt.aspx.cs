using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using TenderProcess;


    public partial class DeptuploadMandatoryDocumnt : System.Web.UI.Page
    {
        #region Member Variables
        // Variable Declaration
        Tender objTender = new Tender();
        List<Tender> objList = new List<Tender>();
        string retVal = "";
        #endregion

        #region Member Functions
        public void FillTender()
        {
            try
            {
                // Fill All Tenders in dropdown
                objTender = new Tender();
                objTender.Action = "S";
                objList = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.Fillddlst(objTender);
                }
                ddlTenderNo.DataSource = objList;
                ddlTenderNo.DataValueField = "TenderNo";
                ddlTenderNo.DataTextField = "TenderNo";
                ddlTenderNo.DataBind();
                ddlTenderNo.Items.Insert(0, new ListItem("--SELECT--", "0"));
            }
            catch (FaultException ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                objTender = null;
                objList = null;
            }

        }
        public void FillWorks(string strTndNo)
        {
            try
            {
                // To fill work no against Tender.
                objTender = new Tender();
                ddlWorkNo.Items.Clear();
                objTender.Action = "F";
                objTender.TenderNo = strTndNo;
                objList = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.FillWNddlst(objTender);
                }
                ddlWorkNo.DataSource = objList;
                ddlWorkNo.DataValueField = "TenderId";
                ddlWorkNo.DataTextField = "WorkNo";
                ddlWorkNo.DataBind();
                ddlWorkNo.Items.Insert(0, new ListItem("--SELECT--", "0"));
            }
            catch (FaultException ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                objTender = null;
                objList = null;
            }

        }
        public void GetData()
        {
            try
            {
                // To Edit Uploaded Documents.
                objTender = new Tender();
                objTender.Action = "E";
                objTender.UploadDocId = Convert.ToInt32(Request.QueryString["TNID"].ToString());
                List<Tender> list = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    list = proxy.ViewMandatoryDocument(objTender);
                }

                foreach (var item in list)
                {
                    ddlTenderNo.SelectedIndex = ddlTenderNo.Items.IndexOf(ddlTenderNo.Items.FindByText(item.TenderNo.ToString()));
                    FillWorks(ddlTenderNo.SelectedValue);
                    ddlWorkNo.SelectedIndex = ddlWorkNo.Items.IndexOf(ddlWorkNo.Items.FindByText(item.WorkNo.ToString()));
                    txtSeqNo.Text = item.SeqNo.Trim();
                    txtAtchmentNm.Text = item.AttachMntNm.Trim();
                    txtDescription.Text = item.Description.Trim();
                }
            }
            //catch (FaultException<CustomFault> ex)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            //}
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                objTender = null;
                objList = null;
            }
        }
        private void CreateUploadDoc()
        {
            try
            {
                
                ///Assign Property Values
                if (Request.QueryString["TNID"] == null)
                {
                    objTender.Action = "A";
                    objTender.UploadDocId = 0;
                }
                else
                {
                    objTender.Action = "U";
                    objTender.UploadDocId = Convert.ToInt32(Request.QueryString["TNID"]);
                }

                objTender.TenderNo = Convert.ToString(ddlTenderNo.SelectedValue);
                objTender.WorkNo = Convert.ToString(ddlWorkNo.SelectedValue);
                objTender.SeqNo = txtSeqNo.Text.ToString();
                objTender.AttachMntNm = txtAtchmentNm.Text.ToString();
                objTender.Description = txtDescription.Text.ToString();
                objTender.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.AddMandatoryDocument(objTender);
                }
                // Display messages.
                switch (retVal)
                {
                    case "1":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                        break;
                    //case "2":
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='ViewTndrDoc.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                    //    break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                }
            }

            catch (FaultException ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                objTender = null;
            }

        }
        #endregion
        
        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillTender();
                // Edit Uploaded Document.
                if (!string.IsNullOrEmpty(Request.QueryString["TNID"]))
                {
                    GetData();
                    hdnfldSubmit.Value = "1";
                    btnSubmit.Text = "Update";
                    btnReset.Text = "Cancel";
                }
            }
        }
        #endregion

        #region Button Load
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            // Save uploaded document details.
            CreateUploadDoc();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            // To reset/cancel.
            if (string.IsNullOrEmpty(Request.QueryString["TNID"]))
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to reset?');window.location.replace(window.location.href);", true);

            else
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='ViewTndrDoc.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
   
        }
        #endregion

        #region Dropdown List Event
        protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Fill Work No. Against Tender.
            FillWorks(ddlTenderNo.SelectedValue);
        }
        #endregion
}
