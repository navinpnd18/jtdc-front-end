<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.master" CodeFile="ExplrHotel.aspx.cs" Inherits="ExplrHotel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="col-sm-4">
  <div class="arrow_box">
  <ul>
    <li><a href="../Booking/ExplrHotel.aspx" class="active"><span class="explorevehicle-icon"></span> Explore Hotel
    <div class="clearfix"></div></a>
    </li>
    <li><a href="../OnlineApp/AfilsnHotel.aspx"><span class="registeredTransporter-icon"></span> Registered  Hotel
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



        <h2 style="text-decoration:underline">Book Hotel</h2>
       <div class="col-sm-8">
         <div class="sec-box searchbox">
   <div class="form-horizontal">
					<div class="form-group">
                        <label class="col-lg-2">Hotel Name</label>
                        <div class="col-sm-4">
                           <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control" TabIndex="5" Enabled="false">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>    
                                        <asp:ListItem Value="1">Mahavir Hotel Pvt. Ltd.</asp:ListItem>    
                                        <asp:ListItem Value="2">Hotel Venus Inn</asp:ListItem>    
                                        <asp:ListItem Value="3" Selected="True">Radission Blue Hotel</asp:ListItem>                                                               
                                    </asp:DropDownList>
                        </div>                                   
                   </div>
           </div>
            <div class="form-horizontal">
					<div class="form-group">
                        <label class="col-lg-2">Check In Date</label>
                        <div class="col-sm-4">
                            <div class="input-group" style="width:100%">
                          <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy" ></asp:TextBox>
                          <span class="input-group-addon"> <i class="fa fa-calendar bigger-110"></i> </span> </div>
                        </div>
                           <label class="col-lg-2">Check Out Date</label>
                        <div class="col-sm-4">
                            <div class="input-group" style="width:100%">
                          <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy" ></asp:TextBox>
                          <span class="input-group-addon"> <i class="fa fa-calendar bigger-110"></i> </span> </div>
                        </div>
                       
                   </div>
           </div>
            <div class="form-horizontal">
                        <div class="form-group">
                        <div class="col-sm-3">
                            <asp:Button ID="Button1" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                        </div>
                        </div>
                        </div>
            </div>			
            <div id="viewTable" class="table-responsive">
              <table class="table table-striped table-bordered table-hover">
                <thead>
                  <tr>
                    <th width="50">SL #</th>                 
                    <th>Hotel Name</th>
                     <th>Room Type</th>
                       <th>No. of Rooms</th>
                         <th>No. of Rooms Available</th>
                    <th>Book</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>                 
                    <td>Radission Blue Hotel</td>
                     <td>Deluxe AC</td>
                     <td>20</td>
                      <td>6</td>
                       <td>
                           <asp:LinkButton ID="LinkButton1" runat="server" PostBackUrl="HotelBokng.aspx" class="btn btn-info btn-sm">Book</asp:LinkButton></td>                    
                  </tr>
                    <tr>
                    <td>2</td>                   
                    <td>Radission Blue Hotel</td>
                     <td>Single AC</td>
                     <td>10</td>
                      <td>2</td>
                       <td>
                           <asp:LinkButton ID="LinkButton2" runat="server" PostBackUrl="HotelBokng.aspx" class="btn btn-info btn-sm">Book</asp:LinkButton></td>                    
                  </tr>
                   <tr>
                    <td>3</td>                   
                    <td>Radission Blue Hotel</td>
                     <td>Double AC</td>
                     <td>6</td>
                      <td>0</td>
                       <td>
                           Not Available</td>                    
                  </tr>
                </tbody>
              </table>
            </div>	
           </div>      

</asp:Content>












