<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="entryOnlineComplain.aspx.cs" Inherits="JTDC_UI.CustomerCare.entryOnlineComplain" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <script type="text/javascript">
         MasterTitle = "Entry Complain";
         indicate = true;
         printMe = true;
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
        <div class="clearfix">
        </div>
         <strong>  Online Complaint Entry</strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    
        <div class="searchTable">
            <table border="1" cellspacing="1" cellpadding="1">
                <tr>
                    <td width="25%">
                        Complaint Catagory</td>
                    <td width="1%">
                        :</td>
                    <td width="30%">
                        <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control" 
                            Width="180px">
                            <asp:ListItem>--Select--</asp:ListItem>
                            <asp:ListItem>Inter District related Permit</asp:ListItem>
                            <asp:ListItem>Room Service</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span></td>
                </tr>
                <tr>
                    <td width="25%">
                        Complaint
                        Name
                    </td>
                    <td width="1%">
                        :</td>
                    <td>
                        <asp:TextBox ID="TextBox12" runat="server" CssClass="form-control" 
                            Width="180px"></asp:TextBox>
                        <span class="requireed">*</span></td>
                </tr>
                <tr>
                    <td width="25%">
                        Address</td>
                    <td width="1%">
                        :</td>
                    <td width="70%">
                        <asp:TextBox ID="txtAddress3" runat="server" CssClass="form-control" 
                            MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                            TextMode="MultiLine" Width="180px"></asp:TextBox>
                        <span class="requireed">*</span> (Maximum&nbsp;
                        <asp:Label ID="lblchar3" runat="server" ForeColor="Red" Text="500"></asp:Label>
                        &nbsp; characters allowed)</td>
                </tr>
                <tr>
                    <td width="25%">
                        Gender</td>
                    <td width="1%">
                        :</td>
                    <td>
                        <asp:RadioButtonList ID="RadioButtonList3" runat="server" 
                            CssClass="form-control" RepeatDirection="Horizontal">
                            <asp:ListItem Selected="">Male</asp:ListItem>
                            <asp:ListItem>FeMale</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td width="25%">
                        Email
                    </td>
                    <td width="1%">
                        :</td>
                    <td>
                        <asp:TextBox ID="TextBox13" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy" Width="180px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="25%">
                        Phone No</td>
                    <td width="1%">
                        :</td>
                    <td>
                        <asp:TextBox ID="TextBox14" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy" Width="180px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="25%">
                        Date</td>
                    <td width="1%">
                        :</td>
                    <td>
                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control date-picker" 
                                data-date-format="dd-M-yyyy" PlaceHolder="DD-MM-YYYY" Width="180px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="25%">
                        Enter Complain Details in Brief</td>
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
                        Upload Document</td>
                    <td width="1%">
                        :</td>
                    <td>
                        <asp:FileUpload ID="FileUpload3" runat="server" CssClass="form-control" />
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td>
                    </td>
                    <td align="center" width="10">
                    </td>
                    <td>
                        <asp:Button ID="Button7" runat="server" cssClass="btn btn-success btn-sm" 
                            Text="Submit" OnClientClick="DisplayMultiLineAlert()" />
                        <asp:Button ID="Button8" runat="server" cssClass="btn btn-danger btn-sm" 
                            Text="Reset" />
                    </td>
                </tr>
            </table>
        </div>
        <br />
        <br />
    
    </div>
    </form>
</body>
</html>
