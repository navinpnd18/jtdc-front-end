
<%@ WebHandler Language="C#" Class="Download" %>

using System;
using System.Web;
using System.Web.SessionState;
public class Download : IHttpHandler, IRequiresSessionState
{

    public void ProcessRequest(HttpContext context)
    {
        string file = "";
        string FolderNm = "";
        string filename = "";


        if (context.Request.QueryString["GUIDSTR"] != null)
        {
            if (context.Session["GUIDSTR"].ToString() == context.Request.QueryString["GUIDSTR"].ToString())
            {



                if (context.Request.QueryString["TIC"] != null)
                {
                    if (context.Request.QueryString["fid"] != null && context.Request.QueryString["TIC"] != null && context.Request.QueryString["fnm"] != null)
                    {
                        file = context.Request.QueryString["fid"].ToString();
                        FolderNm = context.Request.QueryString["fnm"].ToString();
                        filename = context.Server.MapPath("~/" + FolderNm + "/" + file);
                    }

                }

                else
                {

                    if (context.Request.QueryString["fid"] != null && context.Request.QueryString["fnm"] != null)
                    {
                        file = context.Request.QueryString["fid"].ToString();
                        FolderNm = context.Request.QueryString["fnm"].ToString();
                        filename = context.Server.MapPath("~/Files/" + FolderNm + "/" + file);
                    }

                }

                // string filename =  HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/"+FolderNm+"/" + file;


                System.IO.FileInfo fileInfo = new System.IO.FileInfo(filename);
                try
                {
                    if (fileInfo.Exists)
                    {
                        context.Response.Clear();
                        context.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + fileInfo.Name + "");
                        context.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
                        context.Response.ContentType = "application/octet-stream";
                        context.Response.TransmitFile(filename);
                        context.Response.Flush();
                        context.Response.End();
                    }
                    else
                    {
                        throw new Exception("File not found");
                    }
                }
                catch (Exception ex)
                {
                    context.Response.ContentType = "text/plain";
                    context.Response.Write(ex.Message);
                }
                finally
                {
                    context.Response.End();
                }
            }

            else
            {
                throw new Exception("File is not accessable");
            }

        }

        else
        {
            throw new Exception("File is not accessable");
        }


    } 
    public bool IsReusable {
        get {
            return false;
        }
    }

}