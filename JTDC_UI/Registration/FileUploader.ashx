<%@ WebHandler Language="C#" Class="FileUploader" %>
using System.Web.Script.Serialization;
using System;
using System.Web;
using System.IO;
using System.Net;
using System.Collections.Generic;
using Newtonsoft.Json;
public class FileUploader : IHttpHandler {

    public void ProcessRequest(HttpContext context)
    {
        if (context.Request.Files.Count > 0)
        {
            string lsFolderPath = context.Server.MapPath("~/Registration/temp");
            string lsDocOf = null;
            //Fetch the Uploaded File.
            HttpFileCollection postedFile = context.Request.Files;
            List<string> files = new List<string>();
            List<Documents> loDocumentList = new List<Documents>();
            Documents loDocument = null;
            if (context.Request.Files.Count > 0 && context.Request.QueryString["filename"]!=null)
            {
                HttpFileCollection SelectedFiles = context.Request.Files;
                string lsFileExtension, lsFileName;
                string lsUploadFolder = context.Request.QueryString["UploadFolder"];
                string lsDocPath = "/Registration/"+lsUploadFolder;
                Random loRandom = null;
                int liId = 0;
                if (!Directory.Exists(lsFolderPath))
                {
                    Directory.CreateDirectory(lsFolderPath);
                    //lsFolderPath = context.Server.MapPath("~" + lsDocPath);
                }

                //if (!Directory.Exists(context.Server.MapPath("~"+lsDocPath)))
                //{
                //    Directory.CreateDirectory((context.Server.MapPath("~" + lsDocPath)));
                //    lsFolderPath = context.Server.MapPath("~" + lsDocPath);
                //}
                //else
                //{
                //    lsFolderPath = context.Server.MapPath("~"+lsDocPath);

                //}
                for (int i = 0; i < SelectedFiles.Count; i++)
                {
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    HttpPostedFile PostedFile = SelectedFiles[i];
                    if (!string.IsNullOrEmpty(PostedFile.FileName))
                    {

                        loRandom= new Random();

                        //Set the File Name.
                        lsFileName = Path.GetFileName(PostedFile.FileName);
                        liId = loRandom.Next(89998);
                        lsFileExtension = Path.GetExtension(PostedFile.FileName);
                        lsDocOf = context.Request.QueryString["filename"];// PostedFile.FileName.Substring(0,PostedFile.FileName.IndexOf('.'));

                        lsFileName = lsDocOf.ToUpper()+"_"+  liId + lsFileExtension;
                        if (File.Exists(lsFileName))
                        {
                            File.Delete(lsFileName);
                        }
                        //Save the File in Folder.
                        PostedFile.SaveAs(lsFolderPath +@"\"+ lsFileName);
                        loDocument = new Documents()
                        {
                            stDocName = lsFileName,
                            stDocPath = lsDocPath,
                            stDocof = lsDocOf.ToUpper()
                        };
                        loDocumentList.Add(loDocument);
                    }

                }

                string jsonString = (new JavaScriptSerializer()).Serialize(loDocument);
                // jsonString = jsonString.Replace("/\\n / g", "\\n").Replace(@"/\\'/g", "\\'").Replace(@"/\\/g", '\\"').Replace(@"/\\&/g", "\\&").Replace(@"/\\r/g", "\\r")
                //.Replace(@"/\\t/g", "\\t")
                //.Replace(@"/\\b/g", "\\b")
                //.Replace(@"/\\f/g", "\\f");
                // // remove non-printable and other non-valid JSON chars
                // jsonString = jsonString.Replace("/[\u0000-\u0019]+/g","");
                context.Response.StatusCode = (int)HttpStatusCode.OK;
                context.Response.ContentType = "text/json";
                context.Response.Write(jsonString);
                context.Response.End();
            }

            else
            {

                context.Response.ContentType = "text/plain";

                context.Response.Write("Please Select Files");

            }
        }
    }
    public class Documents
    {
        public string stDocof { get; set; }
        public string stDocPath { get; set; }
        public string stDocName { get; set; }
    }
    public bool IsReusable {
        get {
            return false;
        }
    }

}