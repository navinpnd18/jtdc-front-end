<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ActivateEmail.aspx.cs" Inherits="ActivateEmail" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 36%;
            height: 109px;
            background-color: #99FF99;
        }
        .auto-style2 {
            width: 146px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="XX-Large" Text="JTDC"></asp:Label>
        <br />
        <br />
        <asp:Label ID="Label2" runat="server" ForeColor="Fuchsia" Text="Activate your email Address"></asp:Label>
        <br />
        <br />
        <asp:Label ID="Label3" runat="server"></asp:Label>
        <br />
        <br />
        <br />
        <table border="1" class="auto-style1">
            <tr>
                <td class="auto-style2">Your Activation Code</td>
                <td>
                    <asp:TextBox ID="TextBox1" runat="server" Width="155px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">&nbsp;</td>
                <td>
                    <asp:Button ID="Button2" runat="server" BackColor="#CCFFFF" ForeColor="Black" Height="37px" Text="Verify Email" OnClick="Button2_Click" />
                </td>
            </tr>
        </table>

        <asp:Label ID="Label4" runat="server"></asp:Label>
    
    </div>
    </form>
</body>
</html>


