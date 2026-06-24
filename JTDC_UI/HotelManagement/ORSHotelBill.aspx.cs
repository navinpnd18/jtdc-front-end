using System;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Web.UI;

public partial class HotelManagement_ORSHotelBill : System.Web.UI.Page
{

    public int miInvoice = 0;

    protected void Page_Load(object sender, EventArgs e)
    {

    }
    public class CustomerInfo
    {
        public int inPropertyID { get; set; }
        public int stPropertyName { get; set; }
        public string stBookingRefNo { get; set; }
        public string tmCheckInTime { get; set; }

        public string tmCheckOutTime { get; set; }
        public string stCustomerName { get; set; }
        public string stCustomerAddress { get; set; }
        public string stState { get; set; }
        public int inStateCode { get; set; }

        public string stGSTIN { get; set; }
        public string stMRNumber { get; set; }
        public string stBookingType { get; set; }
        public string stEmailID { get; set; }

        public string stMobileNo { get; set; }
    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        GetORSBillDetails(txtBookingrefNo.Text.Trim());
    }
    private void  GetORSBillDetails(string fsBookingRefNo)
    {
        //ORSBillDetailsResp loORSBillDetailsResp = null;
        //HttpResponseMessage loHttpResponseMessage = moClient.PostAsync("GetHotelBillDetails", new StringContent(
        //    new JavaScriptSerializer().Serialize(foORSBillReq), Encoding.UTF8, "application/json")).Result;
        //if (loHttpResponseMessage.IsSuccessStatusCode)
        //{
        //    loORSBillDetailsResp = new ORSBillDetailsResp();
        //    loORSBillDetailsResp = JsonConvert.DeserializeObject<ORSBillDetailsResp>(loHttpResponseMessage.Content.ReadAsStringAsync().Result);
        //}
        //return loORSBillDetailsResp;
        using (SqlConnection loSqlConnection = new SqlConnection())
        {
            loSqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            using (SqlCommand loSqlCommand = new SqlCommand())
            {
                loSqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                loSqlCommand.Connection = loSqlConnection;
                loSqlCommand.CommandText = "usp_GetInvoice";
                loSqlCommand.Parameters.AddWithValue("@P_CHRACTION", "V");
                loSqlCommand.Parameters.AddWithValue("@stBookingRefNo", fsBookingRefNo);
                try
                {
                    DataTable loDataTable = null;
                    using (SqlDataAdapter loSqlDataAdapter = new SqlDataAdapter())
                    {
                        loSqlDataAdapter.SelectCommand = loSqlCommand;
                        loSqlConnection.Open();
                        loDataTable = new DataTable();
                        loSqlDataAdapter.Fill(loDataTable);
                    }
                    if(loDataTable!=null && loDataTable.Rows.Count>0)
                    {
                        DataRow dtRow = loDataTable.Rows[0];
                        hfPropertyId.Value = Convert.ToString(dtRow["inPropertyID"]);
                        lblName.Text = Convert.ToString(dtRow["stCustomerName"]);
                        lblHotelName.Text = Convert.ToString(dtRow["stPropertyName"]);
                        if (Convert.ToInt16(dtRow["inInvoice"]) > 0)
                        {
                        miInvoice = Convert.ToInt16(dtRow["inInvoice"]);
                        txtORSNo.Enabled = txtCheckinTime.Enabled = txtCheckOutTime.Enabled = txtRoomNo.Enabled = false;
                        }
                        else
                        {
                            txtORSNo.Enabled = txtCheckinTime.Enabled = txtCheckOutTime.Enabled = txtRoomNo.Enabled = true;
                        }
                        txtCheckinTime.Text = Convert.ToString(dtRow["tmCheckInTime"]);
                        txtCheckOutTime.Text = Convert.ToString(dtRow["tmCheckOutTime"]);
                        lblAdd.Text = Convert.ToString(dtRow["stCustomerAddress"]);
                        txtRoomNo.Text= Convert.ToString(dtRow["stRoomNo"]);
                        txtORSNo.Text= Convert.ToString(dtRow["stRegORSNo"]);
                        lblMrNo.Text = Convert.ToString(dtRow["stMRNumber"]);
                        lblEmailId.Text = Convert.ToString(dtRow["stEmailID"]);
                        lblMobileNo.Text = Convert.ToString(dtRow["stMobileNo"]);
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }
    }


    protected void btnGetInvoice_Click(object sender, EventArgs e)
    {
        if(lblMobileNo.Text != "" &&  lblName.Text!="" && lblMrNo.Text!="")
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='../HotelManagement/Invoice.aspx?PropertyId=" + hfPropertyId.Value + "&BookingRefNo=" + txtBookingrefNo.Text.Trim() + "&RoomNo=" + txtRoomNo.Text.Trim() + "&CheckinTime=" + txtCheckinTime.Text.Trim() + "&CheckoutTime=" + txtCheckOutTime.Text.Trim() +  "&RegORSNo=" + txtORSNo.Text.Trim() + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
        }
    }
}