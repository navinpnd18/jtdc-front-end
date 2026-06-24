<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HtlRenew.aspx.cs" Inherits="HtlRenew" %>
<script type="text/javascript">
    $('#div1').hide();
    function show_div() {
    $('#div1').show();
}
</script>

<form id="form1" runat="server">
<h4>Renewal Application</h4>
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
                     <td><asp:Label ID="Label8" runat="server" Text="Expired" ForeColor="Red"></asp:Label></td>
                     <td>&nbsp;</td>
                     <td>Pick up Place</td>
                     <td align="center">:</td>
                    <td><asp:Label ID="Label9" runat="server" Text="Ranchi"></asp:Label></td>
                  </tr>
                </table>
                <div class="pd-10"></div>
                <a  href="#" target="_parent" title="Make Payment" class="btn btn-success btn-sm">Make Payment </a>
                <%--<a  href="makePaymentRenew.aspx" target="_parent" title="Make Payment" class="btn btn-success btn-sm">Make Payment </a>--%> 
              </div>
            </div>

        <%--<div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="myModalLabel">Make Payment</h4>
      </div>
      <div class="modal-body">
       <div class="table-responsive">
              <div class="addTable">
                <table border="0" cellspacing="0" cellpadding="0" >
                 
                  <tr>
                    <td width="150">Payment Amount</td>
                    <td>:</td>
                    <td width="250">
                        <asp:Label ID="TextBox3" CssClass="form-control" runat="server" Text="10000"></asp:Label>
                       </td>
                  </tr>
                   <tr>
                    </tr>
                   <tr>
                    <td width="150">Payment Date</td>
                    <td>:</td>
                    <td width="250">
                        <div class="input-group" style="width:100%;">
                          <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> </div> </td>
                  </tr>
                  
                  <tr>
                    </tr>
                  <tr>
                    <td>Remarks</td>
                    <td>:</td>
                    <td><asp:TextBox ID="TextBox10" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed"> *</span>
                      (Maximum&nbsp;
                      <asp:Label ID="Label1" runat="server" Text="500" ForeColor="Red"></asp:Label>
                      &nbsp; characters allowed) </td>
                  </tr>
                  <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td><asp:Button ID="Submit" cssClass="btn btn-success btn-sm" runat="server" Text="Pay" />
                    
                      <asp:Button ID="Cancel" cssClass="btn btn-danger btn-sm" runat="server" Text="Cancel" />                   </td>
                  </tr>
                </table>
              </div>
            </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>--%>

</form>














