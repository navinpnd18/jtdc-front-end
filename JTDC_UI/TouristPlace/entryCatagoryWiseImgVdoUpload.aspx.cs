using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace JTDC_UI.TouristPlace
{
    public partial class entryCatagoryWiseImgVdoUpload : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                lbluploading.Text = "Upload Video";
                divUploadVideo.Visible = true;
                divUploadImge.Visible = false;
                div1.Visible = false;
                div2.Visible = false;
            }
        }

        protected void RadioButtonList1_TextChanged(object sender, EventArgs e)
        {

        }


        protected void RadioButtonList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RadioButtonList2.SelectedValue == "Cat")
            {
                if (RadioButtonList1.SelectedValue == "Video")
                {
                    lbluploading.Text = "Upload Video";
                    divUploadVideo.Visible = true;
                    divUploadImge.Visible = false;
                    div1.Visible = false;
                    div2.Visible = false;
                }
                else if (RadioButtonList1.SelectedValue == "Image")
                {
                    lbluploading.Text = "Upload Image";
                    divUploadImge.Visible = true;
                    divUploadVideo.Visible = false;
                    div1.Visible = false;
                    div2.Visible = false;
                }
                else if (RadioButtonList1.SelectedValue == "Virtual")
                {
                    lbluploading.Text = "Upload Virtual Tour";
                    divUploadImge.Visible = false;
                    divUploadVideo.Visible = true;
                    div1.Visible = false;
                    div2.Visible = false;
                }
                else
                {

                    lbluploading.Text = "Upload Video";
                    divUploadVideo.Visible = true;
                    divUploadImge.Visible = false;
                    div1.Visible = false;
                    div2.Visible = false;

                }
            }



            else if (RadioButtonList2.SelectedValue == "Des")
            {
                if (RadioButtonList1.SelectedValue == "Video")
                {
                    lbluploading.Text = "Upload Video";
                    div1.Visible = true;
                    div2.Visible = false;
                    divUploadVideo.Visible = false;
                    divUploadImge.Visible = false;
                }
                else if (RadioButtonList1.SelectedValue == "Image")
                {
                    lbluploading.Text = "Upload Image";
                    div2.Visible = true;
                    div1.Visible = false;
                    divUploadVideo.Visible = false;
                    divUploadImge.Visible = false;
                }
                else if (RadioButtonList1.SelectedValue == "Virtual")
                {
                    lbluploading.Text = "Upload Virtual Tour";
                    div2.Visible = false;
                    div1.Visible = true;
                    divUploadVideo.Visible = false;
                    divUploadImge.Visible = false;
                }
                else
                {

                    lbluploading.Text = "Upload Video";
                    div1.Visible = true;
                    div2.Visible = false;
                    divUploadVideo.Visible = false;
                    divUploadImge.Visible = false;

                }
            }
            else
            {
                lbluploading.Text = "Upload Video";
                divUploadVideo.Visible = true;
                divUploadImge.Visible = false;
                div1.Visible = false;
                div2.Visible = false;
            }




        }

        protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RadioButtonList2.SelectedValue == "Cat")
            {
                if (RadioButtonList1.SelectedValue == "Video")
                {
                    lbluploading.Text = "Upload Video";
                    divUploadVideo.Visible = true;
                    divUploadImge.Visible = false;
                    div1.Visible = false;
                    div2.Visible = false;
                }
                else if (RadioButtonList1.SelectedValue == "Image")
                {
                    lbluploading.Text = "Upload Image";
                    divUploadImge.Visible = true;
                    divUploadVideo.Visible = false;
                    div1.Visible = false;
                    div2.Visible = false;
                }
                else if (RadioButtonList1.SelectedValue == "Virtual")
                {
                    lbluploading.Text = "Upload Virtual Tour";
                    divUploadImge.Visible = false;
                    divUploadVideo.Visible = true;
                    div1.Visible = false;
                    div2.Visible = false;
                }
                else
                {

                    lbluploading.Text = "Upload Video";
                    divUploadVideo.Visible = true;
                    divUploadImge.Visible = false;
                    div1.Visible = false;
                    div2.Visible = false;

                }
            }
            else if (RadioButtonList2.SelectedValue == "Des")
            {
                if (RadioButtonList1.SelectedValue == "Video")
                {
                    lbluploading.Text = "Upload Video";
                    div1.Visible = true;
                    div2.Visible = false;
                    divUploadVideo.Visible = false;
                    divUploadImge.Visible = false;
                }
                else if (RadioButtonList1.SelectedValue == "Image")
                {
                    lbluploading.Text = "Upload Image";
                    div2.Visible = true;
                    div1.Visible = false;
                    divUploadVideo.Visible = false;
                    divUploadImge.Visible = false;
                }
                else if (RadioButtonList1.SelectedValue == "Virtual")
                {
                    lbluploading.Text = "Upload Virtual Tour";
                    div2.Visible = false;
                    div1.Visible = true;
                    divUploadVideo.Visible = false;
                    divUploadImge.Visible = false;
                }
                else
                {

                    lbluploading.Text = "Upload Video";
                    div1.Visible = true;
                    div2.Visible = false;
                    divUploadVideo.Visible = false;
                    divUploadImge.Visible = false;

                }
            }
            else
            {

                lbluploading.Text = "Upload Video";
                divUploadVideo.Visible = true;
                divUploadImge.Visible = false;
                div1.Visible = false;
                div2.Visible = false;

            }





        }
    }
}