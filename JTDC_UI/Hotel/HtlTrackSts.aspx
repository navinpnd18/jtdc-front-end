<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HtlTrackSts.aspx.cs" Inherits="HtlTrackSts" %>
<script type="text/javascript">
    $('#div1').hide();
    function show_div() {
        $('#div1').show();
    }
</script>
<form id="form1" runat="server">
<h4>Track your Status</h4>
        <div class="searchbox marginb-15">
              <table border="0" cellspacing="0" cellpadding="0">
                <tbody><tr>
                  <td>Enter Application No</td>
                  <td width="10" align="center">:</td>
                  <td width="200">
                      <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control"></asp:TextBox>
                  </td>
                 
                 
                  <td width="15">&nbsp;</td>
                  <td><asp:Button ID="Button1" cssClass="btn btn-success btn-sm" runat="server" 
                               Text="Show" OnClientClick="show_div(); return false" /></td>
                </tr>
              </tbody></table>
            </div>
			<div> &nbsp;</div>
            <div runat="server" id="div1">
              <div class="table-responsive addTable ">
                <table border="0" cellspacing="0" cellpadding="0" >
                
                 <h4>Application Details</h4>
                <table border="0" cellspacing="0" cellpadding="0" >
                  <tr>
                    <td width="150">Application No</td>
                    <td width="10" align="center">:</td>
                    <td width="250"><asp:Label ID="Label4" runat="server" Text="TG3443"></asp:Label> </td>
                    <td width="40"></td>
                    <td width="140">Hotel Details</td>
                    <td width="10" align="center">:</td>
                    <td width="250"><asp:Label ID="Label5" runat="server" Text="Ananya Jena,Hotel Ananya,Jharkhand"></asp:Label></td>
                  </tr>
                   <tr>
                     <td>Mobile No.</td>
                     <td align="center">:</td>
                     <td><asp:Label ID="Label6" runat="server" Text="83773477773"></asp:Label></td>
                     <td>&nbsp;</td>
                    <td>From-To</td>
                    <td align="center">:</td>
                    <td><asp:Label ID="Label7" runat="server" Text="1/1/2013-1/11/2015"></asp:Label></td>
                  </tr>
                  <tr>
                     <td>Status</td>
                     <td align="center">:</td>
                     <td><asp:Label ID="Label8" runat="server" Text="Approved" ForeColor="Red"></asp:Label></td>
                     <td>&nbsp;</td>
                     <td>Pick up Place</td>
                     <td align="center">:</td>
                    <td><asp:Label ID="Label9" runat="server" Text="Ranchi"></asp:Label></td>
                  </tr>
                </table>
                <div class="pd-10"></div>
                <%--<a  href="#" target="_parent" title="Make Payment" class="btn btn-success btn-sm">Make Payment </a>--%>
                <%--<a  href="makePayment.aspx" target="_parent" title="Make Payment" class="btn btn-success btn-sm">Make Payment </a>--%>
              </div>
            </div>

        

</form>













