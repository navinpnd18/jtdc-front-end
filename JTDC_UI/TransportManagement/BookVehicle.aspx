<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="BookVehicle.aspx.cs" Inherits="JTDC_UI.TransportManagement.BookVehicle" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

 <script type="text/javascript" language="javascript">

     MasterTitle = "Book Vehicle";
     indicate = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

            <div class="srvc_hdr_nav pull-right">
            <a href="javascript:void(0);" class="btn btn-info btn-sm" style="margin-right: 1px;">Check Availability of Vehicle</a>
           <a href="BookVehicle.aspx" class="btn btn-info btn-sm active">Book Vehicle</a>
             <a href="CancelBooking.aspx" class="btn btn-info btn-sm">Cancel Booking</a>
             <a href="MakePayment.aspx" class="btn btn-info btn-sm">Make Payment</a>
			 <%--<a href="viewVehicleDetails.aspx" class="btn btn-info btn-sm">Vehicle Details</a>
             <a href="viewVehicleRateConfig.aspx" class="btn btn-info btn-sm">Vehicle Rate Config</a>--%>
			<%--<a href="viewItemSubCategory.aspx" class="btn btn-info btn-sm">Item Sub Category</a>
			<a href="viewItemMaster.aspx" class="btn btn-info btn-sm">Item Master</a>
            <a href="viewTypeTaxes.aspx" class="btn btn-info btn-sm">Type of Taxes</a>
            <a href="veiwCancellationCharge.aspx" class="btn btn-info btn-sm">Cancellation Charge</a>--%>
			</div>
            <div class="clearfix"></div>
            <!-- PAGE CONTENT BEGINS -->
            <div class="top_tab_container">
            <%-- <a href="addVehicleDetails.aspx" class="btn btn-info active">Add</a> <a href="viewVehicleDetails.aspx"
                    class="btn btn-info">View</a> --%>
                    </div>
                    <div id="loadComponents"></div>
            <div class="hr hrLine"> </div>
            <div class="table-responsive">
              <div class="addTable">
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td width="150">Place Name</td>
                    <td>:</td>
                    <td width="250">
                       <asp:DropDownList ID="ddlVecle" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Small Segment</asp:ListItem>
                      </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Transpoter Name</td>
                    <td>:</td>
                   <td width="250">
                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Car</asp:ListItem>
                      </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>
                   <tr>
                    <td width="150">Vehicle Category</td>
                    <td>:</td>
                   <td width="250">
                        <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Small Segment</asp:ListItem>
                      </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>
                   <tr>
                    <td width="150">Vehicle Sub-Category</td>
                    <td>:</td>
                   <td width="250">
                        <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Car</asp:ListItem>
                      </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Vehicle No</td>
                    <td>:</td>
                   <td width="250">
                        <asp:DropDownList ID="DropDownList5" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Car1234</asp:ListItem>
                      </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Visitor Name</td>
                    <td>:</td>
                   <td width="250">
                        <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server" ></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Visitor Address</td>
                    <td>:</td>
                   <td width="250">
                        <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server" Rows="3" TextMode="MultiLine"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                   <tr>
                    <td width="150">Visitor Mobile</td>
                    <td>:</td>
                   <td width="250">
                        <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server" ></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Pickup Date</td>
                    <td>:</td>
                   <td width="250">
                        <div class="input-group" style="width:100%;">
                          <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> </div> </td>
                  </tr>
                  <tr>
                    <td width="150">Pickup Time</td>
                    <td>:</td>
                  
                        <td width="140"><div class="input-group timepicker">
            <input type="text" class="form-control input-small timepicker1">
            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div> <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Pickup From</td>
                    <td>:</td>
                   <td width="250">
                        <asp:TextBox ID="TextBox5" CssClass="form-control" runat="server" ></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Pickup To</td>
                    <td>:</td>
                   <td width="250">
                        <asp:TextBox ID="TextBox6" CssClass="form-control" runat="server" ></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                 
                  <tr>
                    <td>Remarks</td>
                    <td>:</td>
                    <td><asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed"> *</span>
                      (Maximum&nbsp;
                      <asp:Label ID="lblchar" runat="server" Text="500" ForeColor="Red"></asp:Label>
                      &nbsp; characters allowed) </td>
                  </tr>
                 
                  <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td><asp:Button ID="Submit" cssClass="btn btn-success btn-sm" runat="server" Text="Book" PostBackUrl="BookingAknolegmnt.aspx"/>
                      <asp:Button ID="Reset" cssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />                    </td>
                  </tr>
                </table>
              </div>
            </div>
    
</asp:Content>
