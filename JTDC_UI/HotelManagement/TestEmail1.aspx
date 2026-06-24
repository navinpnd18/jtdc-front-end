<%@ page language="C#" autoeventwireup="true" inherits="HotelManagement_TestEmail1, App_Web_testemail1.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table>
            <tr>
                <td>
                    Email :
                </td>
                <td>
                    <asp:TextBox ID="Textbox2" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    Mail Body :
                </td>
                <td>
                    <asp:TextBox ID="Textbox1" runat="server" TextMode="MultiLine"></asp:TextBox>
                </td>
            </tr>
        </table>
        <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" />
    </div>
    </form>
</body>
</html>
