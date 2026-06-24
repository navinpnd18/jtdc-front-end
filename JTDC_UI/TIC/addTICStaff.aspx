<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addTICStaff, App_Web_addticstaff.aspx.856ebdcb" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

 <script type="text/javascript">
     indicate = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

            <div class="srvc_hdr_nav pull-right">
            <a href="javascript:void(0);" class="btn btn-info btn-sm active" style="margin-right: 1px;">Add TIC</a>
             <a href="viewTICStaff.aspx" class="btn btn-info btn-sm">TIC Staff</a>
			 <%--<a href="viewVehicleDetails.aspx" class="btn btn-info btn-sm">Vehicle Details</a>
             <a href="viewVehicleRateConfig.aspx" class="btn btn-info btn-sm">Vehicle Rate Config</a>--%>
			<%--<a href="viewItemSubCategory.aspx" class="btn btn-info btn-sm">Item Sub Category</a>
			<a href="viewItemMaster.aspx" class="btn btn-info btn-sm">Item Master</a>
            <a href="viewTypeTaxes.aspx" class="btn btn-info btn-sm">Type of Taxes</a>
            <a href="veiwCancellationCharge.aspx" class="btn btn-info btn-sm">Cancellation Charge</a>--%>
			</div>
            <div class="clearfix"></div>
            <!-- PAGE CONTENT BEGINS -->
            <div class="top_tab_container"> <a href="addTICStaff.aspx" class="btn btn-info active">Add</a> <a href="viewTICStaff.aspx"
                    class="btn btn-info">View</a> </div>
                    <div id="loadComponents"></div>
            <div class="hr hrLine"> </div>
            <div class="table-responsive">
              <div class="addTable">
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td width="150">TIC Center</td>
                    <td>:</td>
                    <td width="250">
                        <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                         <asp:ListItem>Jharkhand Office</asp:ListItem>
                         <asp:ListItem>Odisha Office</asp:ListItem>
                        </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Designation</td>
                    <td>:</td>
                    <td width="250">
                        <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                         <asp:ListItem>Manager</asp:ListItem>
                         <asp:ListItem>It Officer</asp:ListItem>
                        </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>
                   <tr>
                    <td width="150">Name</td>
                    <td>:</td>
                    <td width="250">
                        <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                   <tr>
                    <td width="150">Date of Birth</td>
                    <td>:</td>
                    <td width="250">
                        <div class="input-group" style="width:100%;">
                          <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> </div> </td>
                  </tr>
                  <tr>
                    <td>Address</td>
                    <td>:</td>
                    <td><asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed"> *</span>
                      (Maximum&nbsp;
                      <asp:Label ID="lblchar" runat="server" Text="500" ForeColor="Red"></asp:Label>
                      &nbsp; characters allowed) </td>
                  </tr>
                  <tr>
                    <td width="150">Mobile</td>
                    <td>:</td>
                    <td width="250">
                        <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Date of Joining</td>
                    <td>:</td>
                    <td width="250">
                       <div class="input-group" style="width:100%;">
                          <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> </div> </td>
                  </tr>
                  
                  <tr>
                    <td width="150">Email-Id</td>
                    <td>:</td>
                    <td width="250">
                        <asp:TextBox ID="TextBox6" CssClass="form-control" runat="server"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Upload Photo</td>
                    <td>:</td>
                    <td width="250">
                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td>Descrption</td>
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
                    <td><asp:Button ID="Submit" cssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                      <asp:Button ID="Reset" cssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />                    </td>
                  </tr>
                </table>
              </div>
            </div>
    
</asp:Content>
