<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Payment_TestPay, App_Web_testpay.aspx.e79ac6ec" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../js/jquery.js" type="text/javascript"></script>
    <script src="../js/amountinwords.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        function ConvertToWords() {

            var lblRupees = $("#txtamount").attr('id');
            
            $("#lbl").text(convert_amount_into_rupees_paisa(lblRupees))
        };


    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <asp:TextBox ID="txtamount" runat="server"></asp:TextBox>
    <asp:Button ID="btnConvert" runat="server" Text="Convert" OnClientClick="ConvertToWords();" />
    <asp:Label ID="lbl" runat="server"></asp:Label>
    <asp:Image ID="img" runat="server" ImageUrl="~/img/jtdc-logo.png" />
    </div>
    </form>
</body>
</html>
