using System;
using System.Data;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using ManageUserSVC;

public partial class ExecuteQuery : System.Web.UI.Page
{
    DataTable dtTbl = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    #region "Execute Query Button Click Enent"
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblMsg.Text = "";
        lblResult.ForeColor = System.Drawing.Color.Green;
        gvQuery.DataSource = null;
        gvQuery.DataBind();
        if (rbCRUD.SelectedValue == "0")
        {
            FillGridview();
        }
        else
        {
            CUD();
        }
    }
    #endregion
    #region "FillGridView"
    protected void FillGridview()
    {
        string listReport;
        try
        {
            ManageUserBalClient proxy = new ManageUserBalClient();
            listReport = proxy.ExecuteQuery(txtArea.InnerText.Trim());
            if (!string.IsNullOrEmpty(listReport))
            {
                if (listReport.Contains("Error:-"))
                {
                    lblResult.Text = listReport;
                    lblResult.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    if (rbCRUD.SelectedValue == "1")
                    {
                        lblResult.Text = "Total Rows(s) Effected-" + listReport;
                    }
                    else
                    {
                        StringReader theReader = new StringReader(listReport);
                        DataSet ds = new DataSet();
                        ds.ReadXml(theReader);
                        gvQuery.DataSource = ds;
                        gvQuery.DataBind();
                        lblResult.Text = "Total Record(s) Found " + gvQuery.Rows.Count.ToString();
                    }
                }
            }
            //if (dtTbl.Rows.Count > 0)
            //{

            //    gvQuery.DataSource = dtTbl;
            //    gvQuery.DataBind();

            //}
            else
            {
                gvQuery.DataSource = null;
                gvQuery.DataBind();
            }
        }
        catch (Exception ex)
        {
            lblResult.Text = ex.Message;

            //throw new Exception(ex.Message);
        }
        finally
        {
            dtTbl = null;
        }
    }
    protected void CUD()
    {
        string listReport;
        try
        {
            if (fupload.HasFile)
            {
                string inputContent;
                using (StreamReader inputStreamReader = new StreamReader(fupload.PostedFile.InputStream))
                {
                    inputContent = inputStreamReader.ReadToEnd();
                }
                txtArea.InnerText = inputContent;
            }
            listReport = ExecuteNonQuery(txtArea.InnerText.Trim());
            if (!string.IsNullOrEmpty(listReport))
            {
                if (listReport.Contains("Error:-"))
                {
                    lblResult.ForeColor = System.Drawing.Color.Red;
                    lblResult.Text =listReport;
                }
                else
                {
                    if (listReport != "-1")
                    {
                        lblResult.Text = "Total Row(s) " + listReport + " Effected";
                    }
                    else
                    {
                        lblResult.Text = "Executed Successfully...";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblResult.Text = ex.Message;

            //throw new Exception(ex.Message);
        }
        finally
        {
            dtTbl = null;
        }
    }
    public string ExecuteNonQuery(string strQuery)
    {
        string listReport;
        SqlConnection sqlcon = new SqlConnection(ConfigurationManager.ConnectionStrings["ApplicationServices"].ConnectionString);
        try
        {
            using (SqlCommand loSqlCommand = new SqlCommand())
            {
                if (sqlcon.State == System.Data.ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                loSqlCommand.Connection = sqlcon;
                loSqlCommand.CommandType = CommandType.Text;
                loSqlCommand.CommandText = strQuery;
                listReport = Convert.ToString(loSqlCommand.ExecuteNonQuery());
            }
        }
        catch (Exception ex)
        {
            listReport = "Error:-" + ex.Message.ToString();
            //throw new Exception(ex.Message.ToString());
        }
        finally
        {
            sqlcon.Close();
        }
        return listReport;
    }
    #endregion

}