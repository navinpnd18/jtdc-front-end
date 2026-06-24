using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class ActivateEmail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Label3.Text = "Your email is" + Request.QueryString["emailadd"].ToString() + ",Kindly check mail inbox for actication code";
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //string mycon = "Data Source=.;Initial Catalog=Techaltum;Integrated Security=True";
        string mycon = "Server=10.92.195.25;uid=jtdc;pwd=jtdc@6789;database=JTDC;Timeout=100000000;Pooling=false;";
        string myquery = "select *From EmailDetail where emailaddress='" + Request.QueryString["emailadd"] + "'";
        SqlConnection con = new SqlConnection(mycon);
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = myquery;
        cmd.Connection = con;
        SqlDataAdapter da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        DataSet ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            string activationcode;
            activationcode = ds.Tables[0].Rows[0]["activationcode"].ToString();
            if (activationcode == TextBox1.Text)
            {
                changestatus();
                Label4.Text = "Your email is verified successfully";
            }
            else
            {
                Label4.Text = "kindly check your emailaddress";
            }
        }
        con.Close();

    }
    private void changestatus()
    {
        string mycon = "Data Source=.;Initial Catalog=Techaltum;Integrated Security=True";
        string updatedata = "update EmailDetail set Status='Verified' where emailaddress='" + Request.QueryString["emailadd"] + "'";
        SqlConnection con = new SqlConnection(mycon);
        con.Open();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = updatedata;
        cmd.Connection = con;
        cmd.ExecuteNonQuery();

    }
}