<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="GenerateBill, App_Web_generatebill.aspx.77f6ee84" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript" language="javascript">

     MasterTitle = "Generate Bill";
     printMe = true;
        </script>
 

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">


            <div class="table-responsive">
              <div class="addTable">
              <h3 style="text-align:center">Money Recipt</h3>
                <table border="0" cellspacing="0" cellpadding="0" >
                
                 <h4>Visitor Details</h4>
                <table border="0" cellspacing="0" cellpadding="0" >
                  <tr>
                    <td width="150">Visitor Name</td>
                    <td width="10" align="center">:</td>
                    <td width="250"><asp:Label ID="Label1" runat="server" Text="Suresh Malhotra"></asp:Label> </td>
                    <td width="40"></td>
                    <td width="140">Visitor Address </td>
                    <td width="10" align="center">:</td>
                    <td width="250"><asp:Label ID="Label2" runat="server" Text="BBSR"></asp:Label></td>
                  </tr>
                   <tr>
                     <td>Mobile No.</td>
                     <td align="center">:</td>
                     <td><asp:Label ID="Label3" runat="server" Text="83773477773"></asp:Label></td>
                     <td>&nbsp;</td>
                    <td>No. of Person</td>
                    <td align="center">:</td>
                    <td><asp:Label ID="Label4" runat="server" Text="4"></asp:Label></td>
                  </tr>
                  <tr>
                     <td>Pick up Date</td>
                     <td align="center">:</td>
                     <td><asp:Label ID="Label5" runat="server" Text="10-Jan-2016"></asp:Label></td>
                     <td>&nbsp;</td>
                     <td>Pick up Place</td>
                     <td align="center">:</td>
                    <td><asp:Label ID="Label6" runat="server" Text="Ranchi"></asp:Label></td>
                  </tr>
                </table>
                <h4>Booking Details</h4>
                  <table border="0" cellspacing="0" cellpadding="0" >
                  <tr>
                     <td width="150">Transpoter Name</td>
                     <td width="10" align="center">:</td>
                     <td width="250"><asp:Label ID="Label8" runat="server" Text="Swasti Transport"></asp:Label></td>
                     <td width="40"></td>
                     <td width="140">Contact Person</td>
                     <td width="10" align="center">:</td>
                     <td><asp:Label ID="Label11" runat="server" Text="Shubhu Jena"></asp:Label></td>
                  </tr>
                  <tr>
                     <td>Vehicle No</td>
                     <td align="center">:</td>
                     <td><asp:Label ID="Label14" runat="server" Text="OD84573"></asp:Label></td>
                     <td>&nbsp;</td>
                     <td>Contact No</td>
                     <td align="center">:</td>
                     <td><asp:Label ID="Label15" runat="server" Text="9886566566"></asp:Label></td>
                  </tr>
                 
                </table>
                <h4>Bill Details</h4>
                  <table border="0" cellspacing="0" cellpadding="0" >
                  <tr>

                     <td width="150">Bill Amount </td>
                     <td width="10" align="center">:</td>
                     <td width="250"><asp:Label ID="Label7" runat="server" Text="20,0000"></asp:Label></td>
                     <td width="40"></td>
                     <td width="150">Paid </td>
                     <td width="10" align="center">:</td>
                     <td width="250"><asp:Label ID="Label12" runat="server" Text="20,0000"></asp:Label></td>
                     <td width="40"></td>
                     
                  </tr>
                  <tr>
                     <td>Bill No.</td>
                     <td align="center">:</td>
                     <td><asp:Label ID="Label9" runat="server" Text="455646"></asp:Label></td>
                     <td>&nbsp;</td>
                     <td>MR No.</td>
                     <td align="center">:</td>
                     <td><asp:Label ID="Label10" runat="server" Text="KKHJ66777"></asp:Label></td>
                  </tr>
                 
                  <tr>
                     <td>Biill Date</td>
                     <td align="center">:</td>
                     <td><asp:Label ID="Label13" runat="server" Text="30/Dec/2015"></asp:Label>
                          </td>
                     <td>&nbsp;</td>
                    
                  </tr>
                 
                </table>
                </table>
              </div>
            </div>
    
</asp:Content>
