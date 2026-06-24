<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Email.aspx.cs" Inherits="Email" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 36%;
            height: 156px;
            background-color: #66FFFF;
        }
        .auto-style2 {
            width: 152px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="XX-Large" Font-Strikeout="False" Text="JTDC "></asp:Label>
        <br />
        <br />
        <br />
        <asp:Label ID="Label2" runat="server" ForeColor="#FF6666" Text="Send Activation Code to Verify to User Email"></asp:Label>
        <br />
        <br />
        <table border="1" class="auto-style1">
            <tr>
                <td class="auto-style2">Your Name</td>
                <td>
                    <asp:TextBox ID="TextBox1" runat="server" Height="29px" Width="160px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Your Email Address</td>
                <td>
                    <asp:TextBox ID="TextBox2" runat="server" Height="29px" Width="160px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">&nbsp;</td>
                <td>
                    <asp:Button ID="Button1" runat="server" BackColor="#FF6699" Height="41px" OnClick="Button1_Click" Text="Send Activation Code" Width="128px" />
                </td>
            </tr>
        </table>
        <br />
        <br />
        <br />
        <br />
        <br />
    
    </div>
    </form>
</body>
</html>