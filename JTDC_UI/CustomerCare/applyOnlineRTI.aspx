<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="applyOnlineRTI.aspx.cs" Inherits="JTDC_UI.CustomerCare.applyOnlineRTI" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <script type="text/javascript">
         MasterTitle = "Add Online RTI";
         indicate = true;
        </script>

</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <script type = "text/javascript">
            function DisplayMultiLineAlert() {
                var newLine = "\r\n"
                var message = "Your application has been submitted successfully with Token No 20511110001."
                message += newLine;
                message += "Keep this Token no for future reference";
               
                alert(message);
            }
    </script>
    &nbsp;<strong>&nbsp;Apply RTI</strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    
        <table border="1" cellspacing="1" cellpadding="1">
            <tr>
                <td width="25%">
                Applicant Name</td>
                <td width="1%">
                    :</td>
                <td width="30%">
                 
                <asp:TextBox ID="TextBox13"  CssClass="form-control" runat="server" Width="180px"></asp:TextBox>
              
                    <span class="requireed">*</span></td>
            </tr>
            <tr>
                <td width="25%">
                &nbsp;Email Id</td>
                <td width="1%">
                    :</td>
                <td>
                 
                    <span class="requireed">
                 
                                 
                <asp:TextBox ID="TextBox11" runat="server" CssClass="form-control date-picker" 
                    data-date-format="dd-M-yyyy" Width="180px"></asp:TextBox>
              
                    *</span></td>
            </tr>
            <tr>
                <td width="25%">
                Mobile</td>
                <td width="1%">
                    :</td>
                <td>
                 
                <asp:TextBox ID="TextBox12"  CssClass="form-control" runat="server" Width="180px"></asp:TextBox>
              
                    </td>
            </tr>
            <tr>
                <td width="25%">
                Address</td>
                <td width="1%">
                    :</td>
                <td>
                 
                    <asp:TextBox ID="txtAddress10" runat="server" CssClass="form-control" 
                        MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                        TextMode="MultiLine" Width="180px"></asp:TextBox>
                    <span class="requireed">*</span> (Maximum&nbsp;
                    <asp:Label ID="lblchar10" runat="server" ForeColor="Red" Text="500"></asp:Label>
                    &nbsp; characters allowed)</td>
            </tr>
            <tr>
                <td width="25%">
                    Tittle</td>
                <td width="1%">
                    :</td>
                <td>
                 
                                 
                    <span class="requireed">
                 
                                 
                <asp:TextBox ID="TextBox14" runat="server" CssClass="form-control date-picker" 
                    data-date-format="dd-M-yyyy" Width="180px"></asp:TextBox>
              
                    </span></td>
            </tr>
            <tr>
                <td width="25%">
                Information Required</td>
                <td width="1%">
                    :</td>
                <td>
                    <asp:TextBox ID="txtAddress9" runat="server" CssClass="form-control" 
                        MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                        TextMode="MultiLine" Width="180px"></asp:TextBox>
                    <span class="requireed">*</span> (Maximum&nbsp;
                    <asp:Label ID="lblchar9" runat="server" ForeColor="Red" Text="500"></asp:Label>
                    &nbsp; characters allowed)</td>
            </tr>
            <tr>
                <td width="25%">
        <table>
            <tr>
                <td>
                </td>
                <td align="center" width="10">
                </td>
                <td>
                    <asp:Button ID="Button7" runat="server" cssClass="btn btn-success btn-sm" 
                        Text="Submit"  OnClientClick="DisplayMultiLineAlert()" />
                    &nbsp;<asp:Button ID="Button8" runat="server" cssClass="btn btn-danger btn-sm" 
                        Text="Reset" />
                </td>
            </tr>
        </table>
                </td>
                <td width="1%">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td width="25%">
                View RTI GuidLine
                </td>
                <td width="1%">
                    &nbsp;</td>
                <td>
                    <asp:LinkButton ID="LinkButton1" runat="server">Link To DownLoad</asp:LinkButton> </td>
            </tr>
            </table>
    </div>
    </form>
</body>
</html>
