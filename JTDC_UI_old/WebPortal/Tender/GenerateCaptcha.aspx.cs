// ===============================================================================================================================================================
//  File Name             :  GenerateCaptcha.cs
//  Description           :  To generate captcha
//  Created by            :  Bindeswari Sahoo
//  Created on            :  27-Aug-2014
//  Modification History  :
//    <CR no.>                      <Date>             <Modified by>                <Modification Summary>'  
//  Table Used            : NA
//  Procedure Used        : NA                                                
// ===============================================================================================================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

public partial class GenerateCaptcha : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Response.Clear();
            int height = 35;
            int width = 120;
            Bitmap bmp = new Bitmap(width, height);

            RectangleF rectf = new RectangleF(10, 5, 0, 0);

            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawString(Session["captcha"].ToString(), new Font("Thaoma", 18, FontStyle.Italic), Brushes.Gray, rectf);
            g.DrawRectangle(new Pen(Color.Silver), 1, 1, width - 2, height - 2);
            g.Flush();
            Response.ContentType = "image/jpeg";
            bmp.Save(Response.OutputStream, ImageFormat.Jpeg);
            g.Dispose();
            bmp.Dispose();
        }
        catch (NullReferenceException ex)
        {
            throw new Exception(ex.Message);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}