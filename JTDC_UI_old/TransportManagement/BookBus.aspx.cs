#region Page Info
//**********************************************************************************************
// File Name             : BookBus.aspx.cs
// Description           : This page add Bus Block Seat Release
// Created by            :  Swasti Shashwati Jena
// Created on            :  18/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_BookingBus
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


    public partial class BookBus : System.Web.UI.Page
    {
        ManageBus objManageBus = new ManageBus();
        List<ManageBus> ObjList = new List<ManageBus>();
        string message = string.Empty;
        string strRetval = string.Empty;
        List<ManageBus> seats = null;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            txtBooking.Attributes.Add("readonly", "");
           
            if (!Page.IsPostBack)
            {
                FillCityFrom();
                //FillCityTo();
                txtBooking.Text = DateTime.Today.ToString("dd-MMM-yyyy");
                FillGridview1();
            }
        }
        #endregion
        #region Member Function
        protected void FillCityFrom()
        {

            try
            {
                ObjList = new List<ManageBus>();
                objManageBus.Action = "FF";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetCity(objManageBus);
                }
                ddlFrom.DataSource = ObjList;
                ddlFrom.DataValueField = "CityName";
                ddlFrom.DataTextField = "CityName";
                ddlFrom.DataBind();
                ddlTo.DataSource = ObjList;
                ddlTo.DataValueField = "CityName";
                ddlTo.DataTextField = "CityName";
                ddlTo.DataBind();
                ddlTo.Items.Insert(0, new ListItem("--Select--", "0"));

                ddlFrom.Items.Insert(0, new ListItem("--Select--", "0"));  
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected void FillCityTo()
        {

            try
            {
                ObjList = new List<ManageBus>();
                objManageBus.Action = "FT";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetCity(objManageBus);
                }
                ddlTo.DataSource = ObjList;
                ddlTo.DataValueField = "City";
                ddlTo.DataTextField = "CityName";
                ddlTo.DataBind();
                ddlTo.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void GetData()
        {

            objManageBus.Action = "S";
            objManageBus.RouteFrom = ddlFrom.SelectedItem.Text;
            objManageBus.RouteTo = ddlTo.SelectedItem.Text;
            List<ManageBus> list = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.ViewBusBooking(objManageBus);
            }

            foreach (var item in list)
            {
                hdnStreamStatus.Value = item.StreamStatus.ToString();
            }
        }
        protected void FillGridview()
        {
            objManageBus.Action = "V";
            objManageBus.BookingDate = txtBooking.Text;
            objManageBus.RouteFrom = ddlFrom.SelectedItem.Text;
            objManageBus.RouteTo = ddlTo.SelectedItem.Text;
            objManageBus.StreamStatus =Convert.ToInt32(hdnStreamStatus.Value);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.ViewBusBooking(objManageBus);
            }
            grdBus.DataSource = ObjList;
            grdBus.DataBind(); 
        }
        protected void FillGridview1()
        {
            objManageBus.Action = "VVV";
            objManageBus.BookingDate = txtBooking.Text;
            objManageBus.RouteFrom = ddlFrom.SelectedItem.Text;
            objManageBus.RouteTo = ddlTo.SelectedItem.Text;
            objManageBus.StreamStatus = Convert.ToInt32(hdnStreamStatus.Value);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.ViewBusBooking(objManageBus);
            }
            grdBus.DataSource = ObjList;
            grdBus.DataBind();
        }
        #endregion

        protected void grdBus_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                
                HiddenField hdn = (HiddenField)e.Row.FindControl("HiddenField1");
                HiddenField hdnBlockSeats = (HiddenField)e.Row.FindControl("hdnBlockSeats");
                HiddenField hdnDescp = (HiddenField)e.Row.FindControl("hdnDescp");
               

                //string val = e.Row.Cells[4].Text;
                string val = hdn.Value;
                CheckBoxList chkBx = (CheckBoxList)e.Row.FindControl("CheckBoxList1");
                bindseats(Convert.ToInt16(val), chkBx);
                string SeatsDisable = string.Empty;
                if (hdnBlockSeats.Value != "0")
                {
                    if (hdnDescp.Value != "0,0")
                    {
                        SeatsDisable = hdnBlockSeats.Value + "," + hdnDescp.Value;
                    }
                    else
                    {
                        SeatsDisable = hdnBlockSeats.Value;
                    }
                }
                else
                {
                    if (hdnDescp.Value != "0")
                    {
                        SeatsDisable = hdnDescp.Value;
                    }
                    else
                    {
                        SeatsDisable = "";
                    }
                }
                string[] seats = null;
                seats = SeatsDisable.Split(',');
                for (int i = 0; i < seats.Length; i++)
                {
                    if (seats[i].ToString() != "0")
                    {
                        chkBx.Items.FindByValue(seats[i].ToString()).Enabled = false;
                    }
                }
                    
                Button btnBook = (Button)e.Row.FindControl("btnBook");
                


            }
        }

        private void bindseats(int seatno,CheckBoxList chlkist)
        {

            System.Data.DataTable seats = new System.Data.DataTable();
            System.Data.DataColumn id = new System.Data.DataColumn("id");
            seats.Columns.Add(id);
            System.Data.DataRow r = null;
            for (int i = 1; i <= seatno; i++)
            {
                r = seats.NewRow();
                r["id"] = i.ToString();
                seats.Rows.Add(r);
            }
            chlkist.DataTextField = "id";
            chlkist.DataValueField = "id";
            chlkist.DataSource = seats;       
            chlkist.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            GetData();
            FillGridview();
        }
        protected void btnBook_Click(object sender, EventArgs e)
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            Button btnBook = (Button)sender;
            GridViewRow row = (GridViewRow)btnBook.NamingContainer;
            HiddenField hdnBusFare = (HiddenField)row.FindControl("hdnBusFare");
            HiddenField hdnBusNm = (HiddenField)row.FindControl("hdnBusNm");
            HiddenField hdnBusDtlId = (HiddenField)row.FindControl("hdnBusDtlId");
            CheckBoxList chkBx = (CheckBoxList)row.FindControl("CheckBoxList1");
            Label Depatr = (Label)row.FindControl("lblDep");
            Label Arrv = (Label)row.FindControl("lblArv");
            int rowIndex = row.RowIndex;
            string BusDtailsId = grdBus.DataKeys[row.RowIndex].Values["BusDtailsId"].ToString();
            string RouteNameId = grdBus.DataKeys[row.RowIndex].Values["RouteNameId"].ToString();
            string RouteMapId = grdBus.DataKeys[row.RowIndex].Values["RouteMapId"].ToString();
            string Bookseats = string.Empty;
            foreach (ListItem item in chkBx.Items)
            {
                if (item.Selected)
                {
                    Bookseats = item.Value + "," + Bookseats;
                }
                //else
                //{
                //    Bookseats = " ";
                //}
            }
            string[] rtnVal = new string[50];
            int SeatsCount = 0;
            string abc = string.Empty;
            if (Bookseats != "")
            {
                abc = Bookseats.TrimEnd(',');
                rtnVal = abc.Split(',');
                SeatsCount = rtnVal.Count();
            }
            else
            {
                SeatsCount = 0;
            }
           
            string Depat = Depatr.Text;
            string Arrvl = Arrv.Text;
            string MessageValues = "Please choose seat";
            try
            {
                objManageBus.Action = "BF";
                objManageBus.BusDtailsId =Convert.ToInt32( hdnBusDtlId.Value);
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.ViewBusBooking(objManageBus);
                }
                if (ObjList.Count() > 0)
                {
                    if (ObjList[0].BusFare != Convert.ToDecimal(hdnBusFare.Value))
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Some Error Occured .You can not proceed further .Go back and Try booking again .');", true);
                    }
                    else if (SeatsCount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + MessageValues + "');", true);
                    }
                    else
                    {
                        objManageBus.Action = "AB";
                        objManageBus.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objManageBus.BusDtailsId = Convert.ToInt32(BusDtailsId);
                        objManageBus.RouteNameId = Convert.ToInt32(RouteNameId);
                        objManageBus.RouteMapId = Convert.ToInt32(RouteMapId);
                        objManageBus.SeatAvaible = SeatsCount;
                        objManageBus.RouteFrom = ddlFrom.SelectedItem.Text;
                        objManageBus.RouteTo = ddlTo.SelectedItem.Text;
                        objManageBus.BusName = hdnBusNm.Value;
                        objManageBus.BookingDate = txtBooking.Text;
                        objManageBus.StartDeparture = Depat;
                        objManageBus.EndingArival = Arrvl;
                        objManageBus.StreamStatus = Convert.ToInt32(hdnStreamStatus.Value);
                        objManageBus.bookedSeat = abc;
                        objManageBus.BusFare = Convert.ToDecimal(Convert.ToDecimal(hdnBusFare.Value) * Convert.ToDecimal(SeatsCount));
                        using (TransportManagementClient proxy = new TransportManagementClient())
                        {
                            strRetval = proxy.AddBusBooking(objManageBus);
                        }
                        string[] rtnVal1 = new string[4];
                        rtnVal1 = strRetval.Split('/');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal1[0]));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='BusBookSeat.aspx?var=" + Server.UrlEncode(rtnVal1[1]) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PageIndex=" + Server.UrlEncode(Request.QueryString["PageIndex"]) + "';", true);
                    }

                }

                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Some Error Occured .You can not proceed further .Go back and Try booking again .');", true);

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
       
}
