using System;
using _word = Microsoft.Office.Interop.Word;
using System.Configuration;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;
using System.IO;
using Models;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Data;
using System.Linq;
using System.Net;

public partial class PaymentResponse : System.Web.UI.Page
{
    String hash = String.Empty;
    string strMessage = string.Empty;
    string strTxnReferenceNo = string.Empty;
    string strBankReferenceNo = string.Empty;
    string strTxnAmount = string.Empty;
    string strTxnStatus = string.Empty;
    string strReqId = string.Empty;
    string fpath = string.Empty;
    string strMSG = string.Empty;
    //string strTxnDate;
    string msg = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            using (AppCertificate loCertificate = new AppCertificate())
            {
                string lsFileName = null, lsFilePath = null;
                lsFileName = loCertificate.Certificate("Accommodation", 23);
                Response.Clear();
                //string[] loDoc = lsFileName.ToString().Split('/');
                //string lsFilePath = lsFileName;
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + lsFileName);
                //lsFilePath = Server.MapPath(lsFilePath);
                // Response.TransmitFile(lsFilePath);
                WebClient client = new WebClient();
                //client.DownloadFile(lsFilePath, loDoc[2]);
                //Response.WriteFile(lsFilePath);
                Byte[] buffer = client.DownloadData(Server.MapPath("~/resources/" + lsFileName));
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("content-length", buffer.Length.ToString());
                Response.BinaryWrite(buffer);
                Response.End();
            }
            return;

            string strCheckSumKey = ConfigurationManager.AppSettings["CheckSumKey"];
            String hash1 = String.Empty;
            //strMSG = "XNSBRJDU|SIDD2474|VHMP9548318471|019891|1.00|HMP|541919|03|INR|MDDIRECT|02-NA|NA|00000000.00|11-12-2020 12:49:21|0300|NA|7059679707|sidrtech@gmail.com|62|siddhartha|NA|NA|NA|NA|PGS10001-Success|AB545CCB9BF6B18E06AADB33968FFC9A7AE147CB46B9D92671CADF18A35E0A80";
            strMSG = Request.Form["msg"];
            if (!string.IsNullOrEmpty(strMSG))
            {
                System.IO.File.WriteAllText(Server.MapPath("~/Registration/BillDeskResponse/PaymentResponse" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt"), strMSG);

                strTxnReferenceNo = strMSG.ToString();
                string[] strValue = strTxnReferenceNo.Split('|');

                SHASample dataprg = new SHASample();
                String hash = String.Empty;

                string _paymentResp = strMSG;

                string[] arrResponse = _paymentResp.Split('|'); //PG

                string txnReferenceNo = arrResponse[2];
                string customerId = Convert.ToString(arrResponse[1]);

                //using (PaymentBLL loPaymentBLL = new PaymentBLL())
                //{
                //    if (Convert.ToInt32(loPaymentBLL.IsPaymentDone(customerId)) > 0)
                //    {
                //        ScriptManager.RegisterStartupScript(this, GetType(), "", "alert('Already completed transaction');window.location='/index.aspx';", true);
                //        return;
                //    }
                //    if (Convert.ToInt32(loPaymentBLL.IsPaymentDone(customerId)) == -1)
                //    {
                //        ScriptManager.RegisterStartupScript(this, GetType(), "", "alert('Transaction failed,try again');window.location='/index.aspx';", true);
                //        return;
                //    }
                //}
                string strMessage3 = strValue[13].ToString();
                string strMessage4 = strTxnReferenceNo.Substring(0, (((strTxnReferenceNo.Length) - (strMessage3.Length)) - 1));
                hash1 = dataprg.GetHMACSHA256(strMessage4, strCheckSumKey);
                string merchantId = arrResponse[0];
                string bankReferenceNo = arrResponse[3];
                decimal txnAmount = Convert.ToDecimal(arrResponse[4]);
                string bankId = arrResponse[5];
                string bankMerchantId = arrResponse[6];
                string txnType = arrResponse[7];
                string currency = arrResponse[8];
                string itemCode = arrResponse[9];
                string securityType = arrResponse[10];
                string securityId = arrResponse[11];
                string securityPassword = arrResponse[12];
                string txnDate = arrResponse[13]; //dd-mm-yyyy
                string authStatus = arrResponse[14];
                string settlementType = arrResponse[15];
                int liRegId = Convert.ToInt32(arrResponse[16]);//RegId
                string lsName = arrResponse[17]; //name
                string lsMobileNo = arrResponse[18];//mobileno
                string lsEmailId = arrResponse[19];//email
                string lsTableName = arrResponse[20];//tableName
                string additionalInfo7 = arrResponse[22];
                string errorStatus = arrResponse[23];
                string _errorDescription = arrResponse[24];
                Int16 Paymentstatus = 0;

                if (authStatus == "0300")
                {
                    Paymentstatus = 1;
                }
                string lsFailPage = "/Payment/Failure.aspx";
                //    if (strValue[0] == "0410")
                //{
                //System.IO.File.WriteAllText(Server.MapPath(".") + "Refund Response" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strMSG);

                RegEntity.BillDeskResponse loBillDeskResponse = new RegEntity.BillDeskResponse
                {
                    stTableName = lsTableName,
                    inRegId = liRegId,
                    MerchantId = merchantId,
                    stCustomerID = customerId,
                    TxnReferenceNo = txnReferenceNo,
                    BankReferenceNo = bankReferenceNo,
                    TxnAmount = txnAmount,
                    BankID = bankId,
                    BankMerchantID = bankMerchantId,
                    TxnType = txnType,
                    TxnDate = txnDate,
                    PaymentStatus = Paymentstatus,
                    SettlementType = settlementType,
                    AuthStatus = authStatus,
                    ErrorStatus = errorStatus,
                    ErrorDescription = _errorDescription,
                    Msg = _paymentResp
                };
                using (PaymentBLL loPaymentBLL = new PaymentBLL())
                {
                    msg = loPaymentBLL.SavePayment(loBillDeskResponse);
                    if (msg == "1")
                    {
                        string lsMsg = null;
                        lsMsg = msg == "1" ? "Thank you for your join with us!" : "Transaction Failed,Try again!";
                        if (Paymentstatus == 1)
                        {
                            if (!String.IsNullOrEmpty(lsEmailId))
                            {
                                try
                                {
                                    using (AppCertificate loCertificate = new AppCertificate())
                                    {
                                        string lsFileName = null, lsFilePath = null;
                                        lsFilePath = loCertificate.Certificate("Accommodation", 24);
                                        lsFileName = System.IO.Path.GetFileName(lsFilePath);
                                        lsFilePath = Server.MapPath("~/resources/" + lsFileName);

                                        //string lsWord = WordAttach(lsTableName, liRegId);
                                        CommonHelper.SendMail("sidrtech@gmail.com", "Hello", null, "Hello", null, null, lsFilePath);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    //CommonHelper.ErrorLogs(ex);
                                }
                            }
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "window.location='/Success.aspx?name=" + lsName + "&email=" + lsEmailId + "&AppFor=" + lsTableName + "&RegId=" + liRegId + "';", true);

                            //if (!String.IsNullOrEmpty(additionalInfo2))
                            //{
                            //    try
                            //    {
                            //        CommonHelper.SendSMS(lsMsg, additionalInfo2);
                            //    }
                            //    catch (Exception ex)
                            //    {
                            //        CommonHelper.ErrorLogs(ex);
                            //    }
                            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "window.location='/Success.aspx?name=" + additionalInfo1 + "&email=" + additionalInfo3 + "&customerType=" + additionalInfo4 + "&CustomerId=" + additionalInfo5 + "';", true);
                            //    //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "LoadMessage('" + lsMsg + "');", true);
                            //    //}
                            //    //else
                            //    //{
                            //    //    Response.Redirect(lsFailPage, false);
                            //    //    Context.ApplicationInstance.CompleteRequest();
                            //    //}
                            //}

                            //else
                            //{
                            //    //Response.Write("<script>alert('Transaction Failed,try again');window.location='Login.aspx';</script>");
                            //    ScriptManager.RegisterStartupScript(this, GetType(), "", "sweetErrorAlert('Transaction Failed,try again');", true);
                            //}
                            //else
                            //{
                            //    Response.Redirect(lsFailPage, false);
                            //    Context.ApplicationInstance.CompleteRequest();
                            //}
                        }
                    }
                    else
                    {
                        Response.Redirect("/Registration/Trackapplication.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //CommonHelper.ErrorLogs(ex);
            //ScriptManager.RegisterStartupScript(this, GetType(), "", "alert('Transaction Failed');window.location='/Trackapplication.aspx';", true);
        }

    }
    public Microsoft.Office.Interop.Word.Document wordDocument { get; set; }

    private void Email()
    {
        try
        {
            //close_existingMsWord();
            //_word.Application appWord = new _word.Application();
            //var l = appWord.Documents.Open(@"E:\Donation5167481.docx");
            //l.ExportAsFixedFormat(@"E:\Donation4990279.pdf", _word.WdExportFormat.wdExportFormatPDF);
            //Random rnd = new Random();
            //int x = rnd.Next(1, 9999999);
            //string lsFileName = "Donation" + x + ".docx";
            //string OriginalFilePath = Server.MapPath("~\\Resources\\Donation.docx");
            //string TempFilePath = Server.MapPath("~\\Resources\\" + lsFileName);
            //System.IO.File.Copy(OriginalFilePath, TempFilePath, true);

            //_word.Application wordApp = new _word.Application { Visible = false };
            //_word.Document aDoc = wordApp.Documents.Open(TempFilePath, ReadOnly: false, Visible: false);
            //Response.Write("hi" + aDoc);

            //aDoc.Activate();
            //aDoc.ExportAsFixedFormat(Server.MapPath(@"~\Resources\") + lsFileName + ".pdf", _word.WdExportFormat.wdExportFormatPDF, false);
            //string[] str=lsFileName.Split('.');
            //System.Diagnostics.Process.Start(Server.MapPath(@"~\Resources\") + str[0] + ".pdf");

            //GC.Collect();
            //GC.WaitForPendingFinalizers();
            //File.SetAttributes(lsFilePath, FileAttributes.Normal);
            //FileInfo file = new FileInfo(lsFilePath);
            //string[] loPath=lsPdfPath.Split('.');
            //string lsWord = loPath[0] + ".docx";
            //while (IsFileLocked(file))
            //    Thread.Sleep(1000);
            //if (File.Exists(lsPdfPath))
            //{
            //    File.Delete(lsPdfPath);
            //}
            //if (File.Exists(lsWord))
            //    {
            //        File.Delete(lsWord);
            //    }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
    protected virtual bool IsFileLocked(FileInfo file)
    {
        FileStream stream = null;

        try
        {
            stream = file.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        }
        catch (IOException ex)
        {
            //the file is unavailable because it is:
            //still being written to
            //or being processed by another thread
            //or does not exist (has already been processed)
            return true;
        }
        finally
        {
            if (stream != null)
                stream.Close();
        }

        //file is not locked
        return false;
    }

    public string WordAttachs(string fsAppType, int fiRegId)
    {
        close_existingMsWord();


        Random rnd = new Random();
        int x = rnd.Next(1, 9999999);
        string TempFilePath = null;
        string lsFileName = "Certificate" + x + ".docx";
        string OriginalFilePath = null;
        try
        {
            try
            {
                close_existingMsWord();
                OriginalFilePath = Server.MapPath(@"~\Resources\Certificate Format.docx");
                string lsOrgFileName = null;
                switch (fsAppType)
                {
                    case "Accommodation":
                        lsOrgFileName = "Accom.docx";
                        break;
                    case "TourGuide":
                        lsOrgFileName = "TourGuide.docx";
                        break;
                }
                string directoryPath = Path.GetDirectoryName(Server.MapPath(@"~\Resources"));
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                TempFilePath = Server.MapPath(@"~\Resources\" + lsFileName);
                File.Copy(OriginalFilePath, TempFilePath, true);
                close_existingMsWord();
                using (RegBLL loRegBLL = new RegBLL())
                {
                    RegEntity.RegRequest loReq = new RegEntity.RegRequest
                    {
                        Action = "Accom",
                        inRegId = fiRegId
                    };
                    DataSet loDataSet = loRegBLL.GetAccomDetailsById(loReq);
                    if (loDataSet != null && loDataSet.Tables.Count > 0)
                    {
                        string lsAppNo = null, lsAppDate = null, lsName = null, lsValidUpto = null,
                            lsNameFirm = null, lsLocation = null, lsFirmAdd = null, lsCategory = null;
                        var loResult = loDataSet.Tables[0];
                        DataRow loRow = loResult.Rows[0];
                        lsAppNo = Convert.ToString(loRow["stApplicationNo"]);
                        lsAppDate = Convert.ToString(loRow["stAppDate"]);
                        lsName = Convert.ToString(loRow["stName"]);
                        lsValidUpto = Convert.ToString(loRow["stValidUpto"]);
                        lsNameFirm = Convert.ToString(loRow["stNameFirm"]);
                        lsLocation = Convert.ToString(loRow["stLocation"]);
                        lsFirmAdd = Convert.ToString(loRow["stAddress"]);
                        lsCategory = Convert.ToString(loRow["stCategoryUnit"]);

                        using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(TempFilePath, true))
                        {

                            //    string docText = null;

                            //    //1. Copy all the file into a string
                            var body = wordDoc.MainDocumentPart.Document.Body;
                            var par = body.Elements<Paragraph>();

                            //var texts = paragraphs.SelectMany(p => p.Elements<Run>()).SelectMany(r => r.Elements<Text>());
                            //    foreach (Text text in texts)
                            //    {
                            //        if (text.Text.Contains("#date#"))
                            //        {
                            //            text.Text = text.Text.Replace("#date#", lsAppDate);
                            //        }
                            //        else if (text.Text.Contains("#regno#"))
                            //        {
                            //            text.Text = text.Text.Replace("#regno#", lsAppNo);
                            //        }
                            //        else if (text.Text.Contains("#validupto#"))
                            //        {
                            //            text.Text = text.Text.Replace("#validupto#", lsAppNo);
                            //        }
                            //    }
                            //wordDoc.SaveAs(TempFilePath);

                            //wordDoc.Close();
                            // Change the document type to Document
                           


                            //foreach (var text in body.Descendants<Text>()) // <<< Here
                            //{

                            //    //    if (text.Text.Contains("<date>"))
                            //    //    {
                            //    //        text.Text = text.Text.Replace("<date>", "replaced-text");
                            //    //    }

                            //    //// mainPart.Document.Save();
                            //    //foreach (var para in paras)
                            //    //{
                            //    //    foreach (var run in para.Elements<Run>())
                            //    //    {
                            //    //        foreach (var text in run.Elements<Text>())
                            //    //  
                            //    if (text.Text.Contains("token"))
                            //    {
                            //        text.Text = text.Text.Replace("token", lsAppNo);
                            //    }
                            //    if (text.Text == "#date#")
                            //    {
                            //        text.Text = text.Text.Replace("#date#", lsAppDate);
                            //    }
                            //    if (text.Text.Contains("#name#"))
                            //    {
                            //        text.Text = text.Text.Replace("#name#", lsName);
                            //    }
                            //    if (text.Text.Contains("#located#"))
                            //    {
                            //        text.Text = text.Text.Replace("#located#", lsLocation);
                            //    }
                            //    if (text.Text.Contains("#firm#"))
                            //    {
                            //        text.Text = text.Text.Replace("#firm#", lsNameFirm);
                            //    }
                            //    if (text.Text == "{{firmlocation}}")
                            //    {
                            //        text.Text = text.Text.Replace("{{firmlocation}}", lsFirmAdd);
                            //    }
                            //    if (text.Text.Contains("#validupto#"))
                            //    {
                            //        text.Text = text.Text.Replace("#validupto#", lsValidUpto);
                            //    }
                            //    if (text.Text.Contains("#category#"))
                            //    {
                            //        text.Text = text.Text.Replace("#category#", lsCategory);
                            //    }

                            //    //else if (text.Text.Contains("Amount"))
                            //    //{
                            //    //    text.Text = text.Text.Replace("Amount", fsAmount);
                            //    //}
                            //    break;
                            //}
                            if (loDataSet != null && loDataSet.Tables.Count > 1)
                            {
                                loResult = loDataSet.Tables[2];
                                int i = 1;
                                var doc = wordDoc.MainDocumentPart.Document;
                                Table table = doc.MainDocumentPart.Document.Body.Elements<Table>().FirstOrDefault();
                                var tableProps = new TableProperties();
                                tableProps.TableJustification = new TableJustification { Val = TableRowAlignmentValues.Center };
                                table.Append(tableProps);
                                foreach (DataRow row in loResult.Rows)
                                {
                                    TableRow tr = new TableRow();
                                    //TableCell tablecellService1 = new TableCell(new Paragraph(new Run(new Text(Convert.ToString(i.ToString())))));
                                    TableCell tablecellService1 = new TableCell(new Paragraph(), new Run(new Text(Convert.ToString(row["stGuestRoom"]))));
                                    TableCellProperties cellProp = new TableCellProperties();
                                    GridSpan gridSpan = new GridSpan();
                                    gridSpan.Val = 30;
                                    tablecellService1.Append(gridSpan);
                                    TableCell tablecellService2 = new TableCell(new TableCellProperties(new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }), new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text(Convert.ToString(row["stNoRoom"])))));
                                    TableCell tablecellService3 = new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stAreaSqUnit"])))));
                                    TableCell tablecellService4 = new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stFacilities"])))));
                                    tr.Append(tablecellService1, tablecellService2, tablecellService3, tablecellService4);
                                    table.AppendChild(tr);
                                    i += 1;
                                }
                                //Table t in body.Descendants<Table>()
                                //foreach (DataRow row in loResult.Rows)
                                //{
                                //    t.Append(new TableRow(new TableCell(new Paragraph(new Run(new Text(i.ToString())))), new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stGuestRoom"]))))), new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stNoRoom"]))))), new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stAreaSqUnit"]))))), new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stFacilities"])))))), new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stGuestRoom"]))))), new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stNoRoom"]))))), new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stAreaSqUnit"]))))), new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stRoomTariff"]))))));
                                //    i += 1;
                                //}
                                wordDoc.Save();
                            }
                            //wordDoc.Save();
                            //wordDoc.Close();
                            //}
                            //string[] str = TempFilePath.Split('.');
                            //    string FileExtension = Path.GetExtension(TempFilePath);
                            //    //string ChangeExtension = lsFileName.Replace(TempFilePath, ".pdf");
                            //    Aspose.Words.Document doc = new Aspose.Words.Document(TempFilePath);
                            //    FileExtension = FileExtension.Replace(FileExtension, ".pdf");
                            //    doc.Save(str[0]+ FileExtension);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("error" + ex.Message);
            }
        }
        catch (Exception ex)
        {
            Response.Write("File Error-" + ex.Message);
        }
        //string lsPath = Server.MapPath("~\\Resources\\Donation" + x + ".pdf");
        return TempFilePath;
    }
    // public Microsoft.Office.Interop.Word.Document wordDocument { get; set; }
    private void close_existingMsWord()
    {
        try
        {
            Process[] pr = Process.GetProcesses();
            foreach (Process ps in pr)
            {
                if (ps.ProcessName.Contains("WINWORD"))
                {
                    ps.Kill();
                }
            }
        }
        catch (Exception ex)
        {
            return;
        }
    }

    public class SHASample
    {
        public SHASample() { }

        public string GetHMACSHA256(string text, string key)
        {
            UTF8Encoding encoder = new UTF8Encoding();

            byte[] hashValue;
            byte[] keybyt = encoder.GetBytes(key);
            byte[] message = encoder.GetBytes(text);

            HMACSHA256 hashString = new HMACSHA256(keybyt);
            string hex = "";

            hashValue = hashString.ComputeHash(message);
            foreach (byte x in hashValue)
            {
                hex += String.Format("{0:x2}", x);
            }
            return hex;
        }
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {

    }
    
}