using System;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Data;
using Models;
using DocumentFormat.OpenXml;
using System.Web;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using ConvertApi;
public class AppCertificate : IDisposable
{
    void IDisposable.Dispose()
    {

    }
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

    public string Certificate(string fsAppType, int fiRegId)
    {
        string TempFilePath = null;
        try
        {
            close_existingMsWord();
            Random rnd = new Random();
            int x = rnd.Next(1, 6543);
            string lsFileName = null;
            string OriginalFilePath = null;
            OriginalFilePath = HttpContext.Current.Server.MapPath(@"~\Resources\");
            string lsCertFileName = null;
            switch (fsAppType)
            {
                case "Accommodation":
                    lsCertFileName = "Accom.docx";
                    lsFileName = "Accommodation" + x + ".docx";
                    break;
                case "TourGuide":
                    lsCertFileName = "TourGuide.docx";
                    lsFileName = "TourGuide" + x + ".docx";
                    break;
                case "TravelAgent":
                    lsCertFileName = "TravelAgent.docx";
                    lsFileName = "TravelAgent" + x + ".docx";
                    break;
                case "Entertainment":
                    lsCertFileName = "Entertainment.docx";
                    lsFileName = "Entertainment" + x + ".docx";
                    break;
                case "Tourism":
                    lsCertFileName = "Tourism.docx";
                    lsFileName = "Tourism" + x + ".docx";
                    break;
                case "TourOperator":
                    lsCertFileName = "TourOperator.docx";
                    lsFileName = "TourOperator" + x + ".docx";
                    break;
                case "Photographer":
                    lsCertFileName = "Photographer.docx";
                    lsFileName = "Photographer" + x + ".docx";
                    break;
            }
            string directoryPath = Path.GetDirectoryName(HttpContext.Current.Server.MapPath(@"~\Resources"));
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            TempFilePath = HttpContext.Current.Server.MapPath(@"~\Resources\" + lsFileName);
            File.Copy(OriginalFilePath + lsCertFileName, TempFilePath, true);

            string lsAppNo = null, lsAppDate = null, lsName = null, lsValidUpto = null,
                lsNameFirm = null, lsLocation = null, lsFirmAdd = null, lsCategory = null, lsPermanentAdd = null, lsPermanentAddFrim=null, lsActivity = null, lsFatherName = null,   lsAreaApplied = null;
            using (RegBLL loRegBLL = new RegBLL())
            {
                RegEntity.RegRequest loReq = new RegEntity.RegRequest
                {
                    inRegId = fiRegId
                };
                DataSet loDataSet = loRegBLL.GetAccomDetailsById(loReq);
                if (loDataSet != null && loDataSet.Tables.Count > 0)
                {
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

                    lsAreaApplied = Convert.ToString(loRow["stAreaApplied"]);
                    lsActivity = Convert.ToString(loRow["stActivity"]);
                    lsPermanentAddFrim = Convert.ToString(loRow["stPermantAddOwner"]);
                    lsPermanentAdd = Convert.ToString(loRow["stPermantAdd"]);
                    using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(TempFilePath, true))
                    {
                        var body = wordDoc.MainDocumentPart.Document.Body;
                        var par = body.Elements<Paragraph>();
                        ReplaceText(body, "token", lsAppNo);
                        ReplaceText(body, "#date#", lsAppDate);
                        ReplaceText(body, "#name#", lsName.ToUpper());
                        ReplaceText(body, "#validupto#", lsValidUpto);

                        switch (fsAppType)
                        {
                            case "Accommodation":
                                ReplaceText(body, "#located#", lsLocation);
                                ReplaceText(body, "#firm#", lsNameFirm.ToUpper());
                                ReplaceText(body, "{{firmlocation}}", lsFirmAdd);
                                ReplaceText(body, "#category#", lsCategory);
                                break;
                            case "TourGuide":
                                ReplaceText(body, "#located#", lsLocation);
                                ReplaceText(body, "#fathername#", lsFatherName);
                                ReplaceText(body, "#area#", lsAreaApplied);
                                break;
                            case "TravelAgent":
                                ReplaceText(body, "#located#", lsLocation);
                                ReplaceText(body, "#firm#", lsNameFirm.ToUpper());
                                ReplaceText(body, "{{firmlocation}}", lsFirmAdd);
                                ReplaceText(body, "#activity#", lsActivity);
                                break;
                            case "Entertainment":
                                ReplaceText(body, "#located#", lsLocation);
                                ReplaceText(body, "#firm#", lsNameFirm.ToUpper());
                                ReplaceText(body, "{{firmlocation}}", lsFirmAdd);
                                ReplaceText(body, "#activity#", lsActivity);
                                break;
                            case "Tourism":
                                ReplaceText(body, "#firm#", lsNameFirm.ToUpper());
                                ReplaceText(body, "{{firmlocation}}", lsFirmAdd);
                                ReplaceText(body, "#activity#", lsActivity);
                                break;
                            case "TourOperator":
                                ReplaceText(body, "#located#", lsLocation);
                                ReplaceText(body, "#firm#", lsNameFirm.ToUpper());
                                ReplaceText(body, "#permanent#", lsPermanentAddFrim);
                                ReplaceText(body, "#activity#", lsActivity);
                                break;
                            case "Photographer":
                                ReplaceText(body, "#fathername#", lsFatherName);
                                ReplaceText(body, "permanent", lsPermanentAdd);
                                ReplaceText(body, "#areaapplied#", lsAreaApplied);
                                break;
                        }


                        if (loDataSet != null && loDataSet.Tables.Count > 1)
                        {
                            loResult = loDataSet.Tables[2];
                            int i = 1;
                            var loDocument = wordDoc.MainDocumentPart.Document;
                            Table table = loDocument.MainDocumentPart.Document.Body.Elements<Table>().FirstOrDefault();

                            foreach (DataRow row in loResult.Rows)
                            {
                                TableRow tr = new TableRow();
                                TableCell tablecellService1 = new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stGuestRoom"])))));
                                TableCell tablecellService2 = new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stNoRoom"])))));
                                TableCell tablecellService3 = new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stAreaSqUnit"])))));
                                TableCell tablecellService4 = new TableCell(new Paragraph(new Run(new Text(Convert.ToString(row["stFacilities"])))));
                                tr.Append(tablecellService1, tablecellService2, tablecellService3, tablecellService4);
                                table.AppendChild(tr);
                                i += 1;
                            }
                        }
                        wordDoc.Close();
                    }
                }
            }
            string FileExtension = Path.GetExtension(TempFilePath);
            string lsInputLocation = HttpContext.Current.Server.MapPath("~/resources/" + lsFileName);
            string lsOutputLocation = HttpContext.Current.Server.MapPath("~/resources/" + lsFileName).Replace(FileExtension, ".pdf");
            Aspose.Words.Document doc = new Aspose.Words.Document(lsInputLocation);
            doc.Save(lsOutputLocation);
            TempFilePath = lsFileName.Replace(FileExtension, ".pdf");
        }
        catch (Exception ex)
        {
            HttpContext.Current.Response.Write(ex.Message);
        }
        return TempFilePath;
    }


    Match IsMatch(IEnumerable<Text> texts, int t, int c, string find)
    {
        int ix = 0;
        for (int i = t; i < texts.Count(); i++)
        {
            for (int j = c; j < texts.ElementAt(i).Text.Length; j++)
            {
                if (find[ix] != texts.ElementAt(i).Text[j])
                {
                    return null; // element mismatch
                }
                ix++; // match; go to next character
                if (ix == find.Length)
                    return new Match() { EndElementIndex = i, EndCharIndex = j }; // full match with no issues
            }
            c = 0; // reset char index for next text element
        }
        return null; // ran out of text, not a string match
    }

    class Match
    {
        /// <summary>
        /// Last matching element index containing part of the search text
        /// </summary>
        public int EndElementIndex { get; set; }
        /// <summary>
        /// Last matching char index of the search text in last matching element
        /// </summary>
        public int EndCharIndex { get; set; }
    }
    public void ReplaceText(Body paragraph, string find, string replaceWith)
    {
        var texts = paragraph.Descendants<Text>();
        for (int t = 0; t < texts.Count(); t++)
        {   // figure out which Text element within the paragraph contains the starting point of the search string
            Text txt = texts.ElementAt(t);
            for (int c = 0; c < txt.Text.Length; c++)
            {
                var match = IsMatch(texts, t, c, find);
                if (match != null)
                {   // now replace the text
                    string[] lines = replaceWith.Replace(Environment.NewLine, "\r").Split('\n', '\r'); // handle any lone n/r returns, plus newline.

                    int skip = lines[lines.Length - 1].Length - 1; // will jump to end of the replacement text, it has been processed.

                    if (c > 0)
                        lines[0] = txt.Text.Substring(0, c) + lines[0];  // has a prefix
                    if (match.EndCharIndex + 1 < texts.ElementAt(match.EndElementIndex).Text.Length)
                        lines[lines.Length - 1] = lines[lines.Length - 1] + texts.ElementAt(match.EndElementIndex).Text.Substring(match.EndCharIndex + 1);

                    txt.Space = new EnumValue<SpaceProcessingModeValues>(SpaceProcessingModeValues.Preserve); // in case your value starts/ends with whitespace
                    txt.Text = lines[0];

                    // remove any extra texts.
                    for (int i = t + 1; i <= match.EndElementIndex; i++)
                    {
                        texts.ElementAt(i).Text = string.Empty; // clear the text
                    }

                    // if 'with' contained line breaks we need to add breaks back...
                    if (lines.Count() > 1)
                    {
                        OpenXmlElement currEl = txt;
                        Break br;

                        // append more lines
                        var run = txt.Parent as Run;
                        for (int i = 1; i < lines.Count(); i++)
                        {
                            br = new Break();
                            run.InsertAfter<Break>(br, currEl);
                            currEl = br;
                            txt = new Text(lines[i]);
                            run.InsertAfter<Text>(txt, currEl);
                            t++; // skip to this next text element
                            currEl = txt;
                        }
                        c = skip; // new line
                    }
                    else
                    {   // continue to process same line
                        c += skip;
                    }
                }
            }
        }
    }
}
