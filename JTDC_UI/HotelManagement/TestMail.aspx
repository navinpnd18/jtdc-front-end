<%@ page language="C#" autoeventwireup="true" inherits="HotelManagement_TestMail, App_Web_testmail.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
       To Mail :
     </td>
     <td>
     <asp:TextBox ID="txtToMail" runat="server"></asp:TextBox>
     </td>
     </tr>
     <tr>
     <td>
       Message :
     </td>
     <td>
     <asp:TextBox ID="txtMesage" runat="server"></asp:TextBox>
     </td>
     </tr>
     <tr>
       <td></td>
       <td><asp:Button ID="btnSend" runat="server" Text="Send" onclick="btnSend_Click" /> </td>
     </tr>
     </table>
    </div>
    </form>
</body>
</html>
