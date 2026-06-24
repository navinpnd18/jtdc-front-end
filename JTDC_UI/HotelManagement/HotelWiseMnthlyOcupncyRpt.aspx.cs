#region Page Info
//**********************************************************************************************
// File Name             : HotelWiseMnthlyOcupncyRpt.aspx.cs
// Description           : View Hotel Wise Monthly Occupancy Details
// Created by            : Gaytri Prasad Das
// Created on            : 07-Jun-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                              1                       03-Mar-2017         Sonasri Tripathy           Put Expert to Excel and PDF for download
// Procedures Used       :  USP_JTDC_DASHBOARD_REPORT
// **********************************************************************************************'*****************
#endregion

#region Usings
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using PropertyManagement;
using System.Text;
#endregion

public partial class HotelManagement_HotelWiseMnthlyOcupncyRpt : System.Web.UI.Page
{
    #region "Declaration"
    ManageProperty objProperty = new ManageProperty();
    List<ManageProperty> lstProperty = new List<ManageProperty>();
    string strMsg = string.Empty;
    string message = string.Empty;
    private int pageSize = 12;
    private int pageIndex = 1;
    private int tableDataCount
    {
        get
        {
            return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
        }
        set { ViewState["PAGE.SIZE"] = value; }
    }
    #endregion

    #region "Page Load event"
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        scriptManager.RegisterPostBackControl(this.img_export);

        System.Threading.Thread.Sleep(1000);

        if (!Page.IsPostBack)
        {
            FillDropDown();

            if (Session["EntityType"].ToString() == "1")
            {
                ddlHotel.SelectedValue = Session["EntityID"].ToString();
                ddlHotel.Enabled = false;
            }

            FillGridview(pageIndex, pageSize);
        }
    }
    #endregion

    #region "Fill DropDown List"
    protected void FillDropDown()
    {
        try
        {
            CommonHelper.PopulateList("FU", ddlHotel);
            CommonHelper.PopulateList("FY", ddlYr);
            ddlYr.Items.RemoveAt(0);
            ddlYr.SelectedValue = DateTime.Now.Year.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion

    #region MemberFunctions
    protected void FillGridview(int pageIndex, int PageSize)
    {
        ManageProperty objProperty = new ManageProperty();
        List<ManageProperty> objLst = new List<ManageProperty>();
        try
        {
            objProperty.Action = "HOR";
            objProperty.PropertyID = Convert.ToInt32(ddlHotel.SelectedValue);
            objProperty.DefaultID = Convert.ToInt32(ddlYr.SelectedValue);

            //if (Session["EntityType"].ToString() == "1")
            //{
            //    objProperty.PropertyID = Convert.ToInt32(Session["EntityID"].ToString());
            //}
            //else
            //{
            //    objProperty.PropertyID = 0;
            //}

            objProperty.PageSize = 12;

            objProperty.PageNo = pageIndex;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                objLst = proxy.GetHotlOcupncyData(objProperty);
            }
            if (objLst.Count > 0)
            {
                grdCatgoryDtls.DataSource = objLst;
                grdCatgoryDtls.DataBind();
                divReport.Visible = true;
                img_export.Visible = true;
                //imgPdf.Visible = true;              
            }
            else
            {
                grdCatgoryDtls.DataSource = null;
                grdCatgoryDtls.DataBind();
                img_export.Visible = false;
                //imgPdf.Visible = false;              
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objLst = null;
            objProperty = null;
        }
    }

    #endregion    

    #region "Show button click event"
    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (ddlHotel.SelectedValue != "0" && ddlYr.SelectedValue != "")
            lblmsg.Text = "Hotel Wise Monthly Occupancy of" + " " + ddlHotel.SelectedItem.Text + " " + "in" + ddlYr.SelectedItem.Text;
        else
            lblmsg.Text = "Hotel Wise Monthly Occupancy in" + " " + ddlYr.SelectedItem.Text;
        FillGridview(pageIndex, pageSize);

    }
    #endregion

    #region "GridView Row DataBound"
    protected void grdCatgoryDtls_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //System.Web.UI.HtmlControls.HtmlAnchor Editt = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("Edit");


            Label Label1 = (Label)e.Row.FindControl("Label1");
            if (Label1.Text == "0")
            {
                // Editt.HRef = "#";
            }
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
    #endregion

    #region Download Format
    protected void img_export_Click(object sender, ImageClickEventArgs e)
    {
        string strFileName = string.Empty;
        if (lblmsg.Text != "")
            strFileName = lblmsg.Text;
        else
            strFileName = "Hotel Wise Monthly Occupancy";

        ExportGridToExcel(strFileName, grdCatgoryDtls);
    }

    private void ExportGridToExcel(string strFileName, GridView lGridview)
    {
        try
        {
            string Header = string.Empty;
            if (lblmsg.Text != "")
                Header = lblmsg.Text;
            else
                Header = "Hotel Wise Monthly Occupancy";
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = strFileName.Replace(",", " ").Replace(":", " ").Replace("/", " ") + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            grdCatgoryDtls.GridLines = GridLines.Both;
            grdCatgoryDtls.HeaderRow.Style.Add("background-color", "BurlyWood");
            grdCatgoryDtls.HeaderStyle.Font.Bold = true;
            grdCatgoryDtls.RenderControl(htmltextwrtter);
            string headerTable = @"<Table style='font-size:14.0pt; font-family:Calibri; background:LightCoral;'><tr><td colspan='3' rowspan='2' style='text-align:center'><B> " + strFileName + " </B></td></tr></Table>";
            Response.Write(headerTable);
            Response.Write(strwritter.ToString());
            Response.End();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    protected void Edit_Click(object sender, EventArgs e)
    {

        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
        string[] strArry = Edit.CommandName.Split(',');
        string url = "HotelWiseMnthlyOcupncyRpt2.aspx?CId=" + Server.UrlEncode(ddlHotel.SelectedItem.ToString()) + "&MonthNm=" + Server.UrlEncode(strArry[0]) + "&Month=" + Server.UrlEncode(strArry[1]) + "&HotelId=" + (ddlHotel.SelectedValue) + "&Year=" + Server.UrlEncode(ddlYr.SelectedValue) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]);
        Response.Redirect(url);

    }

    //protected void imgPdf_Click(object sender, ImageClickEventArgs e)
    //{
    //    try
    //    {
    //        string Header = string.Empty;
    //        if (lblmsg.Text != "")
    //            Header = lblmsg.Text;
    //        else
    //            Header = "Hotel Wise Monthly Occupancy";

    //        string strFileName = string.Empty;
    //        if (lblmsg.Text != "")
    //            strFileName = lblmsg.Text;
    //        else
    //            strFileName = "Hotel Wise Monthly Occupancy";

    //        string Filename = strFileName + ".pdf";
    //        Response.ContentType = "application/pdf";
    //        Response.AddHeader("content-disposition", "attachment;filename=" + Filename.Replace(",", " ").Replace(":", " ").Replace("/", " ") + " ");
    //        Response.Cache.SetCacheability(HttpCacheability.NoCache);

    //        StringBuilder resp = new StringBuilder("<html><head><link href='../css/print.css' rel='stylesheet'></head><body>");
    //        resp.Append("<div align='center' id='printLine'></div>");
    //        resp.Append("<div align='center' id='printLine'>" + Header + "</div>");
    //        resp.Append("<div align='left' id='printLine'><br></div>");
    //        resp.Append("</body></html>");
    //        Response.Charset = String.Empty;

    //        StringWriter stringWriter = new StringWriter(resp);
    //        HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
    //        divReport.RenderControl(htmlTextWriter);

    //        StringReader stringReader = new StringReader(stringWriter.ToString());
    //        Document Doc = new Document(PageSize.A4, 10f, 10f, 80f, 0f);
    //        HTMLWorker htmlparser = new HTMLWorker(Doc);
    //        PdfWriter.GetInstance(Doc, Response.OutputStream);

    //        Doc.Open();
    //        htmlparser.Parse(stringReader);
    //        Doc.Close();
    //        Response.Output.Write(stringWriter);
    //        Response.Flush();
    //        Response.End();
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>  jAlert('Sorry " + ex.Message.Replace("'", "").Replace("-", "").Replace(":", "").Replace(".", "").Take(100) + "' , 'JTDC');   </script>", false);
    //    }
    //}

    //protected void imgPdf_Init(object sender, EventArgs e)
    //{
    //    ImageButton btnPrint = (ImageButton)sender;
    //    ScriptManager.GetCurrent(this).RegisterPostBackControl(btnPrint);
    //}
    #endregion

}