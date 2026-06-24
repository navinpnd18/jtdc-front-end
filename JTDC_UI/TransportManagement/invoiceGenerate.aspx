
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="invoiceGenerate" CodeFile="invoiceGenerate.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Generation Bill";
        printMe = true;
    </script>
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div id="viewTable">
<h3 class="heading-text"> Visitor Details</h3>
<div class="addTable">
    <div class="table-responsive">
        <table class="table table-bordered">
            <tr>
    <td width="150">Name</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblVisitorNm" runat="server" ></asp:Label></td>
    <td width="40"></td>
    <td width="150">Address </td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblAddress" runat="server"></asp:Label></td>
  </tr>
  <tr>
    <td width="150">Mobile No.</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblMob" runat="server"></asp:Label></td>
    <td>&nbsp;</td>
    <td width="150">Pick up From-To</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblFrom" runat="server" ></asp:Label> - <asp:Label ID="lblTo" runat="server"></asp:Label></td>
  </tr>
  <tr>
    <td width="150">Pick up Date</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblPickUpDate" runat="server"></asp:Label></td>
    <td>&nbsp;</td>
    <td width="150">Pick up Time</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblTime" runat="server" ></asp:Label></td>
  </tr>
        </table>
    </div>
</div>
<h3 class="heading-text"> Booking Details</h3>
  
<div class="addTable">
    <div class="table-responsive">
        <table class="table table-bordered">
            <tr>
    <td width="150">Transporter Name</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblTransporterNm" runat="server"></asp:Label></td>
    <td width="40"></td>
    <td width="150">Contact Person</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblContact" runat="server" ></asp:Label></td>
  </tr>
  <tr>
    <td width="150">Transporter Address</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lbladds" runat="server" ></asp:Label></td>
    <td>&nbsp;</td>
    <td width="150">Contact No</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblContactNo" runat="server"></asp:Label></td>
  </tr>
        </table>
    </div>
</div>
<h3 class="heading-text"> Bill Details</h3>
<div class="addTable">
    <div class="table-responsive">
        <table class="table table-bordered">
            <tr>
    <td width="150">Ticket No</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblTicketNo" runat="server"></asp:Label></td>
    <td>&nbsp;</td>
    <td width="150">Invoice No.</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblInvoiceNo" runat="server"></asp:Label></td>
  </tr>
  <tr>
    <td width="150">Tot. Bill Amt. </td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lbltotBill" runat="server"></asp:Label></td>
    <td width="40"></td>
    <td width="150">Discounts</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblDiscounts" runat="server"></asp:Label></td>
  </tr>
  <tr>
    <td width="150">Service Tax</td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblServiceTax" runat="server"></asp:Label></td>
    <td width="40"></td>
    <td width="150">Tot. Paybale Amt. </td>
    <td width="10" align="center">:</td>
    <td width="250"><asp:Label ID="lblPaybleAmt" runat="server"></asp:Label>
        <asp:HiddenField ID="hdnVisitorEmailId" Value="" runat="server" />
    </td>
  </tr>
        </table>
    </div>
</div>
    </div>
   </asp:Content>
