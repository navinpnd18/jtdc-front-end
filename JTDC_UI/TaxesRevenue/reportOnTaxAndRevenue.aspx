<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reportOnTaxAndRevenue.aspx.cs" Inherits="JTDC_UI.TaxesRevenue.reportOnTaxAndRevenue" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
   
        <br />
   
        <asp:LinkButton ID="LinkButton4" PostBackUrl="~/TaxesRevenue/reportOnAllTaxDetails.aspx" runat="server">Report On Tax</asp:LinkButton><br />
         <asp:LinkButton ID="LinkButton1" PostBackUrl="~/TaxesRevenue/reportOnCatagoryWiseTax.aspx" runat="server">Report On Cat Wise Tax</asp:LinkButton><br />
        <asp:LinkButton ID="LinkButton2" PostBackUrl="~/TaxesRevenue/reportOnCategoryWiseTaxCollected.aspx" runat="server">Report On Cat Wise Tax Collected</asp:LinkButton>
        <br />
        <asp:LinkButton ID="LinkButton3" PostBackUrl="~/TaxesRevenue/reportOnDateWiseTaxCollected.aspx" runat="server">Report On Date Wise Tax Collected</asp:LinkButton>



    </div>
    </form>
</body>
</html>
