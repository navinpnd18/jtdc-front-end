#region Page Info
//**********************************************************************************************
// File Name             : ReleaseBlockSeat.aspx.cs
// Description           : This page add Bus Block Seat Release
// Created by            :  Swasti Shashwati Jena
// Created on            :  17/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_ManageBus
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.IO;

using System.Text;


    public partial class ReleaseBlockSeat : System.Web.UI.Page
    {
        ManageBus objManageBus = new ManageBus();
        List<ManageBus> ObjList = new List<ManageBus>();
        string message = string.Empty;
        string strRetval = string.Empty;
      
        
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            this.Form.DefaultFocus = ddlRouteName.ClientID;
            this.Form.DefaultButton = btnSubmit.UniqueID;
            txtRelease.Attributes.Add("readonly", "");
            if (!Page.IsPostBack)
            {
                FillRoute();
                ButtonText(); 
            }
        }
        #endregion
        #region Member Function
        protected void FillRoute()
        {

            try
            {
                ObjList = new List<ManageBus>();
                objManageBus.Action = "FR";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetRoute(objManageBus);
                }
                ddlRouteName.DataSource = ObjList;
                ddlRouteName.DataValueField = "RouteNameId";
                ddlRouteName.DataTextField = "RouteName";
                ddlRouteName.DataBind();
                ddlRouteName.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        protected void FillBus()
        {

            try
            {
                ObjList = new List<ManageBus>();
                objManageBus.Action = "FB";
                objManageBus.RouteNameId =Convert.ToInt32(ddlRouteName.SelectedValue);
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetRoute(objManageBus);
                }
                ddlBusName.DataSource = ObjList;
                ddlBusName.DataValueField = "BusDtailsId";
                ddlBusName.DataTextField = "BusName";
                ddlBusName.DataBind();
                ddlBusName.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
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
        private void ClearAll()
        {
            ddlRouteName.SelectedValue = "0";
            ddlBusName.SelectedValue = "0";
            txtRelease.Text=string.Empty;
        }
        protected string ValidateAll()
        {
            try
            {
                if (ddlRouteName.SelectedValue == "0")
                {
                    return ddlRouteName.ClientID + ";Please select Route Name !";
                }
                if (ddlBusName.SelectedValue == "0")
                {
                    return ddlBusName.ClientID + ";Please select Bus Name !";
                }
                if (txtRelease.Text == string.Empty)
                {
                    return txtRelease.ClientID + ";Please choose Release Date !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtRelease, "Release Date") != "PASS")
                    {
                        return txtRelease.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRelease, "Release Date");
                    }
                }
                return "1";
            }
            catch { return ddlRouteName.ClientID + ";Sorry ! You can not add Release Details !"; }
        }
        private void Add()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    //if (Request.QueryString["CId"] == null)
                    //{
                        objManageBus.ReleseId = 0;
                    //}
                    //else
                    //{
                    //    objManageBus.ReleseId = Convert.ToInt32(Request.QueryString["CId"]);
                    //}
                    objManageBus.Action = "RR";

                    objManageBus.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objManageBus.BusDtailsId = Convert.ToInt32(ddlBusName.SelectedValue);
                    objManageBus.ReleaseDate = txtRelease.Text;
                    StringBuilder s = new StringBuilder();
                    if (chkBox1.Checked == true)
                    {
                        s.Append("1,");
                    }
                    if (chkBox2.Checked == true)
                    {
                        s.Append("2,");
                    }
                    if (chkBox3.Checked == true)
                    {
                        s.Append("3,");
                    }
                    if (chkBox4.Checked == true)
                    {
                        s.Append("4,");
                    }
                    if (chkBox5.Checked == true)
                    {
                        s.Append("5,");
                    }
                    if (chkBox6.Checked == true)
                    {
                        s.Append("6,");
                    }
                    if (chkBox7.Checked == true)
                    {
                        s.Append("7,");
                    }
                    if (chkBox8.Checked == true)
                    {
                        s.Append("8,");
                    }
                    if (chkBox9.Checked == true)
                    {
                        s.Append("9,");
                    }
                    if (chkBox10.Checked == true)
                    {
                        s.Append("10,");
                    }
                    if (!string.IsNullOrEmpty(s.ToString()))
                    {
                        objManageBus.BlockSeats = s.ToString().Trim(',');
                    }
                    using (TransportManagementClient proxy = new TransportManagementClient())
                    {
                        strRetval = proxy.ManageBus(objManageBus);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    ClearAll();
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ReleaseBlockSeat.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true); 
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
                objManageBus = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch { objManageBus = null; strRetval = null; }
            finally { objManageBus = null; }
        }
        public void GetData()
        {
           objManageBus.Action = "BR";
           objManageBus.BusDtailsId = Convert.ToInt32(ddlBusName.SelectedValue);
           ObjList = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.GetRoute(objManageBus);
            }
            foreach (var item in ObjList)
            {
                hdnId.Value = item.BusDtailsId.ToString();
                if(item.BlockSeats.Contains("1"))
                {
                    chkBox1.Checked = true;
                }
                if (item.BlockSeats.Contains("2"))
                {
                    chkBox2.Checked = true;
                }
                if (item.BlockSeats.Contains("3"))
                {
                    chkBox3.Checked = true;
                }
                if (item.BlockSeats.Contains("4"))
                {
                    chkBox4.Checked = true;
                }
                if (item.BlockSeats.Contains("5"))
                {
                    chkBox5.Checked = true;
                }
                if (item.BlockSeats.Contains("6"))
                {
                    chkBox6.Checked = true;
                }
                if (item.BlockSeats.Contains("7"))
                {
                    chkBox7.Checked = true;
                }
                if (item.BlockSeats.Contains("8"))
                {
                    chkBox8.Checked = true;
                }
                if (item.BlockSeats.Contains("9"))
                {
                    chkBox9.Checked = true;
                }
                if (item.BlockSeats.Contains("10"))
                {
                    chkBox10.Checked = true;
                }
            }
        }
  
        #endregion
        #region Button click
       
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {

            ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ReleaseBlockSeat.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "'</script>", false);
         
        }
        #endregion

        protected void ddlRouteName_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillBus();
        }
        protected void ddlBusName_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetData();
        }
    }
