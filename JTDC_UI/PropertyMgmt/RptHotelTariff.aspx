<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="RptHotelTariff.aspx.cs" Inherits="JTDC_UI.AgentMgmt.RptHotelTariff" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    printMe = true;
    backMe = true;
    MasterTitle = "Report on Hotel Tariff"  
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
            <div class="table-responsive">
              <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                            <div class="form-horizontal">
					<div class="form-group">
                        <label class="col-lg-1 col-sm-2">Property Type</label>
                        <div class="col-md-3 col-sm-4">
                            <asp:DropDownList ID="ddlPropertyType" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                             <asp:ListItem Value="1">Self Run Hotel</asp:ListItem>
                              <asp:ListItem Value="2">Out Source Hotel</asp:ListItem>
                              <asp:ListItem Value="3">Sound and Light</asp:ListItem>
                               <asp:ListItem Value="4">Rope Way</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                           <label class="col-lg-1 col-sm-2">Property Name</label>
                        <div class="col-md-3 col-sm-4">
                            <asp:DropDownList ID="ddlPropertyName" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                             <asp:ListItem Value="1">Radission Blue Hotel</asp:ListItem>
                              <asp:ListItem Value="2">The Sonnet</asp:ListItem>
                              <asp:ListItem Value="3">Rahim Sounds Ltd.</asp:ListItem>
                               <asp:ListItem Value="4">Manish Developer Pvt. Ltd.</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="Button1" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                        </div>
                   </div>
           </div>
                                    </div>
             <div id="viewTable">
           <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Room Type</th>
                    <th>Rate Per Day (in Rs.)</th>
                    <th>Extra Person Rate (in Rs.)</th>                   
                  </tr>
                </thead>
                <tbody>
                  <tr>
                  <td>1</td>
                    <td>AC Delux</td>
                    <td>1000</td>
                    <td>400</td>                                          
                  </tr>
                   <tr>
                  <td>2</td>
                    <td>AC Single</td>
                    <td>800</td>
                    <td>300</td>                                        
                  </tr>
                   <tr>
                  <td>3</td>
                    <td>Double AC</td>
                    <td>800</td>
                    <td>300</td>                                        
                  </tr>
                   <tr>
                  <td>4</td>
                    <td>General</td>
                    <td>200</td>
                    <td>100</td>                                        
                  </tr>
                </tbody>
              </table>
              </div>
            </div>
</asp:Content>
