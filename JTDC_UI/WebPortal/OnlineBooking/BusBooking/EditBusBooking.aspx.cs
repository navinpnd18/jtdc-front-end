using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;


public partial class BookPayment_EditBusBooking : System.Web.UI.Page
{
    ManageBus objMangeBus = new ManageBus();
    List<ManageBus> ObjCat = new List<ManageBus>();
    List<ManageBus> NewList = null;
    ManageBus newdetails = null;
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
            SetInitialRow();
            GetData();
            BindGrid();
            hdnSS.Value = Request.Form["SS"];
            //btnNext.Enabled = false;

        }

    }
    #endregion
    public void GetData()
        
    {
        objMangeBus.BookingRefNo = Request.Form["referanceNo"];
        objMangeBus.UserType = Convert.ToInt32(Request.Form["userType"]);
        objMangeBus.Action = "VB";
        List<ManageBus> list = new List<ManageBus>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.ViewBusBooking(objMangeBus);
            ViewState["Booking"] = list;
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
            txtVisitorNm.Text = item.CustomerName;
            txtMobile.Text = item.CustomerMob;
            txtEmail.Text = item.CustomerMailId;
            txtAddress.Text = item.CustomerAddress;
            lblFrom.Text = item.RouteFrom;
            lblTo.Text = item.RouteTo;
            txtDeparture.Text = item.StartDeparture;
            txtArrival.Text = item.EndingArival;
            lblBusNm.Text = item.BusName;
            lblFare.Text = item.BusFare.ToString();
            lblDateJourny.Text = item.BookingDate;
            //txtPickupDate.Text = item.BookingDate;
            lblNoOfPerson.Text = item.SeatNos;
            lblDiscount.Text = item.Discount.ToString();
            lblAftrDisAmt.Text = item.AfterDiscountAmt.ToString();
            lblServiceTax.Text = item.ServiceTax.ToString();
            lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
            hdnType.Value = item.BookingType;
            hdnUserType.Value = item.UserTypeId.ToString();
            hdnDiscountPer.Value = item.DiscountValue.ToString();
            lblDixPer.Text = item.DiscountValue.ToString();
            hdnUser.Value = item.TBookingId.ToString();
            lblTaxPer.Text = item.TaxValue.ToString();
            Bookseats = item.SeatNos;
            hdnBusId.Value = item.BusDtailsId.ToString();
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
    public void BindGrid()
    {
        objMangeBus.BookingRefNo = Request.QueryString["referanceNo"];
        objMangeBus.Action = "VT";
        List<ManageBus> list = new List<ManageBus>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.ViewBusBooking(objMangeBus);
        }
        grvTarif.DataSource = list;
        grvTarif.DataBind();
        ViewState["CurrentList"] = list;
    }
    protected string Validate()
    {
        try
        {
            strRetval = CommonHelper.Validatedropdown(ddlTitle, "Title ");
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtName, "Name ", 100);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtAge, "Age ", 2);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
           
            return "1";
        }
        catch { return ddlTitle.ClientID + ";Sorry ! You can not add Traveler details !"; }
    }
    protected string ValidateAll()
    {
        try
        {

            strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtVisitorNm, "Name ", 100);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateEmailTextBox(txtEmail, "Email-Id ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "Address ", 500);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateMobile(txtMobile, "Mobile ", "YES");
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            if (!(grvTarif.Rows.Count > 0))
            {
                return strRetval = "Please add Passenger Details";
            }
            
            return "1";
        }
        catch { return ddlTitle.ClientID + ";Sorry ! You can not add Traveler details !"; }
    }
    private void SetInitialRow()
    {
        ObjCat = new List<ManageBus>();
        try
        {
            ViewState["CurrentList"] = ObjCat;
            grvTarif.DataSource = ObjCat;
            grvTarif.DataBind();
        }
        catch { }
        finally { ObjCat = null; }
    }
    protected void ClearAll()
    {
        try
        {
            ddlTitle.SelectedValue = "0";
            txtName.Text = string.Empty;
            txtAge.Text = string.Empty;
            hdnAcc1.Value = "0";

        }
        catch { }
        finally { }

    }
    private void AddMore()
    {
        List<ManageBus> ObjCat = new List<ManageBus>();
        objMangeBus = new ManageBus();
        try
        {
            if ((strRetval = Validate()) == "1")
            {
                if (ViewState["CurrentList"] != null)
                {
                    ObjCat = (List<ManageBus>)ViewState["CurrentList"];
                    
                    objMangeBus.TBookingId = Convert.ToInt32(hdnAcc1.Value);
                    objMangeBus.BookingId = Convert.ToInt32(hdnBookingId.Value);
                    objMangeBus.Title = ddlTitle.SelectedValue;
                    objMangeBus.Name = txtName.Text;
                    objMangeBus.Age =Convert.ToInt32(txtAge.Text);
                    if (btnAddmore.Text == "Add More")
                    {
                        //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);
                       
                             var LncNumber = ObjCat.Where((LncNumb, index) => LncNumb.AddValue == ddlTitle.SelectedValue && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));

                            var q = from x in ObjCat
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
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Passenger Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                            }
                            else if (TotalCnt > Convert.ToInt32( hdnCount.Value))
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Total " + hdnCount.Value + " Passenger detail you can add !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                            }
                            else if (ddlTitle.SelectedValue == "0")
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Passenger Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                            }
                        else
                        {
                            ObjCat.Add(objMangeBus);
                            ClearAll();
                        }
                    }
                    else
                    {
                        if (ViewState["UpdateRowIndex"] != null)
                        {
                            ObjCat = (List<ManageBus>)ViewState["CurrentList"];
                            var LncNumber = ObjCat.Where((LncNumb, index) => LncNumb.AddValue == ddlTitle.SelectedValue && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                             var q = from x in ObjCat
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
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Passenger Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                                }
                                else if (TotalCnt > Convert.ToInt32(hdnCount.Value))
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Total " + hdnCount.Value + " Passenger detail you can add !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                                }
                            else
                            {
                                ObjCat.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                ObjCat.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objMangeBus);
                                ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                ClearAll();

                            }
                        }
                    }
                    ViewState["CurrentList"] = ObjCat;
                    grvTarif.DataSource = ObjCat;
                    grvTarif.DataBind();
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Passenger details.", true);
                }
            }
            else
            {
                strRetval = Validate();
                ScriptManager.RegisterStartupScript(btnAddmore, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
            }
        }
        catch { ObjCat = null; objMangeBus = null; }
        finally { ObjCat = null; objMangeBus = null; }
    }
    public StateBag ReturnViewState()
    {
        return ViewState;
    }
    #region Gridview Events
    protected void grvTarif_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        ObjCat = new List<ManageBus>();
        try
        {
            if (ViewState["CurrentList"] != null)
            {
                ViewState["UpdateRowIndex"] = e.RowIndex;
                ObjCat = (List<ManageBus>)ViewState["CurrentList"];
                ddlTitle.SelectedValue = ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("HiddenField1"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("HiddenField1"))).Value.ToString();
                txtName.Text = grvTarif.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                txtAge.Text = grvTarif.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
                hdnAcc1.Value = ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString();
                btnAddmore.Text = "Update";
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
            }
        }
        catch { ObjCat = null; }
        finally { ObjCat = null; }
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
    protected void btnNext_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
            string RetValue = string.Empty;
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (ViewState["CurrentList"] == null || ((List<ManageBus>)ViewState["CurrentList"]).Count == 0)
                    {
                        strRetval = ddlTitle.ClientID + ";Please enter Passenger details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    else if (((List<ManageBus>)ViewState["CurrentList"]).Count != Convert.ToInt32(hdnCount.Value))
                    {
                        strRetval = ddlTitle.ClientID + ";Please enter complete Passenger details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    else
                    {
                        objMangeBus.CreatedBy = Convert.ToInt32(hdnUser.Value);
                        objMangeBus.BookingId = Convert.ToInt32(hdnBookingId.Value);
                        objMangeBus.CustomerMailId = txtEmail.Text;
                        objMangeBus.CustomerMob = txtMobile.Text;
                        objMangeBus.CustomerName = txtVisitorNm.Text;
                        objMangeBus.CustomerAddress = txtAddress.Text;
                        objMangeBus.bookedSeat = lblNoOfPerson.Text;
                        objMangeBus.StreamStatus = Convert.ToInt32(hdnSS.Value); 
                        ObjCat.Add(objMangeBus);
                        ViewState.Add("NewList", ObjCat.ToArray());
                        ManageBus[] newArray = (ManageBus[])ViewState["NewList"];

                        List<ManageBus> newList = new List<ManageBus>(newArray);
                        ViewState["NewList"] = newList;
                        Server.Transfer("BusBooking.aspx", true);
                    }
                }
                else
                {
                    strRetval = Validate();
                    ScriptManager.RegisterStartupScript(btnNext, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }

            catch (FaultException ex)
            {
                objMangeBus = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch { objMangeBus = null; strRetval = null; }
            finally { objMangeBus = null; }
        }
    //protected void btnCheck_Click(object sender, EventArgs e)
    //{
    //    try
    //    {

    //        if ((strRetval = ValidateAll()) == "1")
    //        {

    //            objMangeBus.Action = "CA";
    //            objMangeBus.BookingDate = txtPickupDate.Text;
    //            objMangeBus.RouteFrom = lblFrom.Text;
    //            objMangeBus.RouteTo = lblTo.Text;
    //            objMangeBus.BusDtailsId = Convert.ToInt32(hdnBusId.Value);
    //            objMangeBus.StreamStatus = Convert.ToInt32(hdnSS.Value);
    //            List<ManageBus> list = new List<ManageBus>();
    //            using (TransportManagementClient proxy = new TransportManagementClient())
    //            {
    //                list = proxy.ViewBusBooking(objMangeBus);
    //            }
    //            foreach (var item in list)
    //            {

    //                hdnSeatAvl.Value = item.BlockSeats + "," + item.Descp;
    //                hdnSS.Value = item.SeatAvaible.ToString();
    //                if (hdnSeatAvl.Value.Contains(lblNoOfPerson.Text))
    //                {
    //                    divMsg.Visible = true;
    //                    lblMsg.Text = "Seat Not Available";
    //                    btnNext.Enabled = false;
    //                }
    //                else
    //                {
    //                    divMsg.Visible = true;
    //                    lblMsg.Text = "Seat Available";
    //                    btnNext.Enabled = true;
    //                }
    //            }

    //        }
    //        else
    //        {
    //            strRetval = ValidateAll();
    //            ScriptManager.RegisterStartupScript(btnCheck, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
    //        }

    //    }

    //    catch (FaultException ex)
    //    {
    //        objMangeBus = null; strRetval = null;
    //        ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
    //    }
    //}

}



        


    //    string strRetval = string.Empty;
    //    string RetValue = string.Empty;

    //    try
    //    {
    //            objMangeBus.BookingId = Convert.ToInt32(hdnBookingId.Value);
    //            objMangeBus.Action = "UO";
    //            objMangeBus.CustomerMailId = txtEmail.Text;
    //            objMangeBus.CustomerMob = txtMobile.Text;
    //            objMangeBus.UserType =Convert.ToInt32(Request.QueryString["userType"]);
    //            objMangeBus.bookedSeat = lblNoOfPerson.Text;
    //            objMangeBus.XMlSeat = (List<ManageBus>)ViewState["CurrentList"];
    //            using (TransportManagementClient proxy = new TransportManagementClient())
    //            {
    //                strRetval = proxy.AddBusBooking(objMangeBus);
    //            }
    //            string[] rtnVal = new string[2];
    //            rtnVal = strRetval.Split(',');
    //            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
    //            ClearAll();
    //            SetInitialRow();
               
    //           if (rtnVal[0] == "2")
    //            {
    //                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='BusBooking.aspx?Boking=" + hdnBookingId.Value + "&userType=" + Request.QueryString["userType"] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
    //            }
    //            else
    //            {
    //                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='EditBusBooking.aspx';", true);
    //            }    
    //    }

    //    catch (FaultException ex)
    //    {
    //        objMangeBus = null; strRetval = null;
    //        ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
    //    }
    //    catch { objMangeBus = null; strRetval = null; }
    //    finally { objMangeBus = null; }
    

