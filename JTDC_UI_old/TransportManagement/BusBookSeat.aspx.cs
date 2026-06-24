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


    public partial class BusBookSeat : System.Web.UI.Page
    {
        ManageBus objManageBus = new ManageBus();
        List<ManageBus> ObjList = new List<ManageBus>();
        string message = string.Empty;
        string strRetval = string.Empty;
        int TotalCnt = 1;
        string[] rtnVal = new string[50];
        string Bookseats = string.Empty;
        string abc = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = txtEmail.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;
                GetData();
                SetInitialRow();
                //BindGrid();
            }

        }
        #endregion
        public void GetData()
        {
            objManageBus.Action = "X";
            objManageBus.BookingId = Convert.ToInt32(Request.QueryString["var"]);
            List<ManageBus> list = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.ViewBusBooking(objManageBus);
            }
            foreach (var item in list)
            {
                hdnBookingId.Value = item.BookingId.ToString();
                if (item.DiscountIn == 1)
                {
                    lblDiscountIn.Text = "%";
                }
                else if (item.DiscountIn == 2)
                {
                    lblDiscountIn.Text = "Rs";
                }
                lblFrom.Text = item.RouteFrom;
                lblTo.Text = item.RouteTo;
                txtDeparture.Text = item.StartDeparture;
                txtArrival.Text = item.EndingArival;
                lblBusNm.Text = item.BusName;
                lblDateJourny.Text = item.BookingDate;
                lblNoOfPerson.Text = item.SeatNos;
                lblFare.Text = item.BusFare.ToString();
                lblDiscountPer.Text = item.DiscountValue.ToString();
                lblDiscount.Text = item.Discount.ToString();
                lblAftrDisAmt.Text = item.AfterDiscountAmt.ToString();
                lblServiceTax.Text = item.ServiceTax.ToString();
                lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
                lblTaxValue.Text = item.TaxValue.ToString();
                Bookseats = item.SeatNos;
                if (Bookseats != "")
                {
                    abc = Bookseats.TrimEnd(',');
                    rtnVal = abc.Split(',');
                    hdnCount.Value = rtnVal.Count().ToString();
                }
                else
                {
                    hdnCount.Value = "0";
                }
            }
        }
        //public void BindGrid()
        //{
        //    objManageBus.Action = "Y";
        //    objManageBus.BookingId = Convert.ToInt32(Request.QueryString["var"]);
        //    List<ManageBus> list = new List<ManageBus>();
        //    using (TransportManagementClient proxy = new TransportManagementClient())
        //    {
        //        list = proxy.ViewBusBooking(objManageBus);
        //    }
        //    grvTarif.DataSource = list;
        //    grvTarif.DataBind();
        //    ViewState["CurrentList"] = list;
        //}
        protected string Validate()
        {
            try
            {
                strRetval = CommonHelper.Validatedropdown(ddlTitle, "Title ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtName, "Name ", 50);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtAge, "Age ", 2);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                //if (ddlTitle.SelectedValue == "0")
                //{
                //    return ddlTitle.ClientID + ";Please select Title!";
                //}
                //if (txtName.Text == string.Empty)
                //{
                //    return txtName.ClientID + ";Please enter  Name!";
                //}
                //if (txtAge.Text == string.Empty)
                //{
                //    return txtAge.ClientID + ";Please enter Age!";
                //}
                return "1";
            }
            catch { return ddlTitle.ClientID + ";Sorry ! You can not add Traveler details !"; }
        }
        protected string ValidateAll()
        {
            try
            {
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtEmail, "Email-Id ", 50);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }

                strRetval = CommonHelper.ValidateEmailTextBox(txtEmail, "Email-Id ",50);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateMobile(txtMobile, "Mobile No. ", "YES");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                //if (txtEmail.Text == string.Empty)
                //{
                //    return txtEmail.ClientID + ";Please enter  Email-Id!";
                //}
                //if (txtMobile.Text == string.Empty)
                //{
                //    return txtMobile.ClientID + ";Please enter Mobile No.!";
                //}
                return "1";
            }
            catch { return ddlTitle.ClientID + ";Sorry ! You can not add Traveler details !"; }
        }
        private void SetInitialRow()
        {
            ObjList = new List<ManageBus>();
            try
            {
                ViewState["CurrentList"] = ObjList;
                grvTarif.DataSource = ObjList;
                grvTarif.DataBind();
            }
            catch { }
            finally { ObjList = null; }
        }
        protected void ClearAll()
        {
            try
            {
                ddlTitle.SelectedValue = "0";
                txtName.Text = string.Empty;
                txtAge.Text = string.Empty;
                //hdnAcc1.Value = "0";
            }
            catch { }
            finally { }

        }
        private void AddMore()
        {
            List<ManageBus> ObjList = new List<ManageBus>();
            objManageBus = new ManageBus();
           
            try
            {
                if ((strRetval = Validate()) == "1")
                {
                    if (ViewState["CurrentList"] != null)
                    {
                        ObjList = (List<ManageBus>)ViewState["CurrentList"];
                        objManageBus.TBookingId = Convert.ToInt32(hdnAcc1.Value);
                        objManageBus.BookingId = Convert.ToInt32(hdnBookingId.Value);
                        objManageBus.Title = ddlTitle.SelectedValue;
                        objManageBus.Name = txtName.Text;
                        objManageBus.Age = Convert.ToInt32(txtAge.Text);
                        if (btnAddmore.Text == "Add More")
                        {
                            //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);
                            var LncNumber = ObjList.Where((LncNumb, index) => LncNumb.AddValue == ddlTitle.SelectedValue && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));

                            var q = from x in ObjList
                                    group x by x.Title into g
                                    let count = g.Count()
                                    orderby count descending
                                    select new { Name = g.Key, Count = count, ID = g.First().Title };
                            foreach (var x in q)
                            {
                                TotalCnt = TotalCnt + x.Count;
                            }

                            if (LncNumber.Count<ManageBus>() > 0)
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Traveler Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                            }
                            else if (TotalCnt > Convert.ToInt32( hdnCount.Value))
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Total " + hdnCount.Value + " Traveler detail you can add !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                            }
                            else if (ddlTitle.SelectedValue == "0")
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Traveler Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                            }
                            else
                            {
                                ObjList.Add(objManageBus);
                                ClearAll();
                            }
                        }
                        else
                        {
                           
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                ObjList = (List<ManageBus>)ViewState["CurrentList"];
                                var LncNumber = ObjList.Where((LncNumb, index) => LncNumb.AddValue == ddlTitle.SelectedValue && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));

                                var q = from x in ObjList
                                        group x by x.Title into g
                                        let count = g.Count()
                                        orderby count descending
                                        select new { Name = g.Key, Count = count, ID = g.First().Title };
                                foreach (var x in q)
                                {
                                    TotalCnt = TotalCnt + x.Count;
                                }

                                if (LncNumber.Count<ManageBus>() > 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Traveler Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                                }
                                else if (TotalCnt > Convert.ToInt32(hdnCount.Value))
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Total " + hdnCount.Value + " Traveler detail you can add !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                                }
                                else
                                {
                                    ObjList.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                    ObjList.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objManageBus);
                                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                    ClearAll();

                                }
                            }
                        }
                        ViewState["CurrentList"] = ObjList;
                        grvTarif.DataSource = ObjList;
                        grvTarif.DataBind();
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Traveler details.", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                    //string[] outValues = strRetval.Split(';');
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    //outValues = null;
                    ////ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
                }
            }
            catch { ObjList = null; objManageBus = null; }
            finally { ObjList = null; objManageBus = null; }
        }
        private void Add()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (ViewState["CurrentList"] == null || ((List<ManageBus>)ViewState["CurrentList"]).Count == 0)
                    {
                        strRetval = ddlTitle.ClientID + ";Please enter Traveler details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    else if (((List<ManageBus>)ViewState["CurrentList"]).Count != Convert.ToInt32(hdnCount.Value))
                    {
                        strRetval = ddlTitle.ClientID + ";Please enter complete Travelers details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    else
                    {
                        objManageBus.Action = "AA";
                        objManageBus.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objManageBus.BookingId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["var"]));
                        objManageBus.DiscountValue = Convert.ToDecimal(lblDiscountPer.Text);
                        objManageBus.Discount = Convert.ToDecimal(lblDiscount.Text);
                        objManageBus.AfterDiscountAmt = Convert.ToDecimal(lblAftrDisAmt.Text);
                        objManageBus.ServiceTax = Convert.ToDecimal(lblServiceTax.Text); ;
                        objManageBus.AfterServiceTaxAmt = Convert.ToDecimal(lblPaybleAmt.Text);
                        objManageBus.bookedSeat = lblNoOfPerson.Text;
                        objManageBus.CustomerMailId = txtEmail.Text;
                        objManageBus.CustomerMob = txtMobile.Text;
                        objManageBus.XMlSeat = (List<ManageBus>)ViewState["CurrentList"];
                        using (TransportManagementClient proxy = new TransportManagementClient())
                        {
                            strRetval = proxy.AddBusBooking(objManageBus);
                        }
                        string[] rtnVal = new string[2];
                        rtnVal = strRetval.Split('/');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                        ClearAll();
                        SetInitialRow();
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='BusInvoiceGenerate.aspx?var=" + rtnVal[1] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                    //string[] outValues = strRetval.Split(';');
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    //outValues = null;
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
        
        #region Gridview Events
        protected void grvTarif_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            ObjList = new List<ManageBus>();
            try
            {
                if (ViewState["CurrentList"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    ObjList = (List<ManageBus>)ViewState["CurrentList"];
                    ddlTitle.SelectedValue = ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("HiddenField1"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("HiddenField1"))).Value.ToString();
                    txtName.Text = grvTarif.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                    txtAge.Text = grvTarif.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
                    hdnAcc1.Value = ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString();
                    btnAddmore.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { ObjList = null; }
            finally { ObjList = null; }
        }

        #endregion
        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            try
            {
                AddMore();
            }
            catch { }
            finally { }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add();
        }
    }
