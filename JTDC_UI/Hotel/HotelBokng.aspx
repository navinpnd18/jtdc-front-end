<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.master" CodeFile="HotelBokng.aspx.cs" Inherits="HotelBokng" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="col-sm-4">
  <div class="arrow_box">
  <ul>
    <li><a href="../Booking/ExplrHotel.aspx" class="active"><span class="explorevehicle-icon"></span> Explore Hotel
    <div class="clearfix"></div></a>
    </li>
    <li><a href="../OnlineApp/AfilsnHotel.aspx"><span class="registeredTransporter-icon"></span> Registered  Transporter
    <div class="clearfix"></div></a>
    </li>
    <li><a href="../OnlineApp/AfilsnHotel.aspx"><span class="applyAffiliation-icon"></span> Apply for Affiliation 
    <div class="clearfix"></div></a>
    </li>
   <%-- <li><a href="#"><span class="vehiclePackage-icon"></span> Vehicle  Package
    <div class="clearfix"></div></a>
    </li>
    <li><a href="../Booking/Bookbus.aspx"><span class="bookBus-icon"></span> Book  Bus
    <div class="clearfix"></div></a>
    </li>--%>
  </ul></div>
  </div>
        <h2 style="text-decoration:underline">Book Your Hotel</h2>
        <div class="bg-white table-responsive">
                <table border="0" cellspacing="0" cellpadding="0" >
                 <tr>
                    <td class="col-sm-2">Hotel Name</td>
                    <td>:</td>
                    <td class="col-sm-4" colspan="3">
                           <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control" TabIndex="5" Enabled="false">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>    
                                        <asp:ListItem Value="1">Mahavir Hotel Pvt. Ltd.</asp:ListItem>    
                                        <asp:ListItem Value="2">Hotel Venus Inn</asp:ListItem>    
                                        <asp:ListItem Value="3" Selected="True">Radission Blue Hotel</asp:ListItem>                                                               
                                    </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>               
                  <tr>
                    <td class="col-sm-2">Customer Name</td>
                    <td>:</td>
                    <td class="col-sm-4" colspan="3">
                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                    <td width="70"></td>
                    <td class="col-sm-2">Address</td>
                    <td >:</td>
                    <td colspan="3" class="col-sm-4">
                        <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed"> *</span>
                      (Maximum&nbsp;
                      <asp:Label ID="lblchar" runat="server" Text="500" ForeColor="Red"></asp:Label>
                      &nbsp; characters allowed)
                      </td>
                      
                  </tr>
                  <tr>
                    <td class="col-sm-2">Mob No</td>
                    <td>:</td>
                    <td colspan="3" class="col-sm-4"><asp:TextBox ID="TextBox2" runat="server"  CssClass="form-control"></asp:TextBox>
                      <span class="requireed"> *</span></td>
                    <td></td>
                  </tr>
                  <tr>
                    <td class="col-sm-2">Identification</td>
                    <td>:</td>
                    <td colspan="3" class="col-sm-4"><asp:TextBox ID="TextBox4" runat="server" CssClass="form-control"></asp:TextBox>
                      <span class="requireed"> *</span></td>
                    <td></td>
                    <td class="col-sm-2">Nationallity</td>
                    <td>:</td>
                    <td  colspan="3" class="col-sm-4">
                        <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td class="col-sm-2">Comming from</td>
                    <td>:</td>
                    <td colspan="3" class="col-sm-4"><asp:TextBox ID="TextBox5" runat="server" CssClass="form-control"></asp:TextBox>
                      <span class="requireed"> *</span></td>
                    <td></td>
                    <td class="col-sm-2">Identity Upload</td>
                    <td>:</td>
                    <td  colspan="3" class="col-sm-4">
                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
                      <span class="requireed"> *</span> </td>
                  </tr>
                  
                   <tr>
                    <td class="col-sm-2">Check In Date/Time</td>
                    <td>:</td>
                    <td class="col-sm-4" colspan="3">
                        <div class="input-group" style="width:100%">
                          <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy" ></asp:TextBox>
                          <span class="input-group-addon"> <i class="fa fa-calendar bigger-110"></i> </span> </div>
                      </td>
                    <td  ><div class="input-group timepicker">
            <input type="text" class="form-control input-small timepicker1">
            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div> <span class="requireed"> *</span> </td>
                <td></td>
                      <td class="col-sm-2">Check Out Date/Time</td>
                    <td>:</td>
                    <td class="col-sm-4" colspan="3">
                        <div class="input-group" style="width:100%">
                          <asp:TextBox ID="TextBox10" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy" ></asp:TextBox>
                          <span class="input-group-addon"> <i class="fa fa-calendar bigger-110"></i> </span> </div>
                       </td>
                      <td ><div class="input-group timepicker">
            <input type="text" class="form-control input-small timepicker1">
            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div> <span class="requireed"> *</span> </td>
                      <td></td>
                  </tr>
                  <tr>
                    <td class="col-sm-2">No. of Male</td>
                    <td>:</td>
                    <td  colspan="3" class="col-sm-4">
                        <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                    <td></td>
                    <td class="col-sm-2">No. of Female</td>
                    <td>:</td>
                    <td  colspan="3" class="col-sm-4">
                        <asp:TextBox ID="TextBox11" runat="server" CssClass="form-control"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td class="col-sm-2">No. of Person</td>
                    <td>:</td>
                    <td colspan="2" class="col-sm-4">
                        <asp:TextBox ID="TextBox12" runat="server" CssClass="form-control"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                    <td></td>
                    <td class="col-sm-2">Remarks</td>
                    <td>:</td>
                    <td colspan="3" class="col-sm-4">
                         <asp:TextBox ID="TextBox20" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed"> *</span>
                      (Maximum&nbsp;
                      <asp:Label ID="Label1" runat="server" Text="500" ForeColor="Red"></asp:Label>
                      &nbsp; characters allowed)
                      <span class="requireed"> *</span> </td>
                  </tr>                                            
                </table>
                  <h4 class="sml_hdng">
                    Extra Person Information</h4>
                <div class="well well-sm custom_color">
                   <div class="table-responsive">
              <table class="table table-striped table-bordered table-hover">
                <thead>
                  <tr>                 
                    <th>Type</th>
                    <th>Name</th>
                    <th>Age</th>
                    <th>Relation</th>                   
                    <th width="80" class="noPrint">Add More</th>                   
                  </tr>
                </thead>
                <tbody>
                  <tr>                    
                    <td>
                        <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                        <asp:ListItem Value="1">Adult</asp:ListItem>
                        <asp:ListItem Value="2">Child AC</asp:ListItem>
                        </asp:DropDownList>
                        </td>
                    <td>
                        <asp:TextBox ID="TextBox8" CssClass="form-control" runat="server"></asp:TextBox>
                    </td>
                     <td>
                        <asp:TextBox ID="TextBox13" CssClass="form-control" runat="server"></asp:TextBox>
                    </td>  
                     <td>
                        <asp:TextBox ID="TextBox9" CssClass="form-control" runat="server"></asp:TextBox>
                    </td>                                   
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" title="Add More"> <i class="fa fa-plus"></i> </a> </td>
                  </tr>
                </tbody>
              </table>
            </div>
            </div>
                <table align="center">
                <tr>
                  <td align="center">
                   <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="16"  />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                  </td>
                  </tr>   
                </table>
                
              </div>

</asp:Content>







