<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="ReportonAgentwiseBooking.aspx.cs" Inherits="JTDC_UI.AgentMgmt.RptAgentWiseBooking" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    printMe = true;
    backMe = true;
    MasterTitle = "Reports on Agentwise Booking & Revenue"
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
            <div class="table-responsive">
            <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
              <div class="form-horizontal">
            <div class="form-group">
                                            <label class="col-sm-2 control-label no-padding-right">
                                               From date
                                            </label>
                                            <div class="col-sm-3">
                                                <span class="colon">:</span>
                                                <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
              
                                              
                                            </div>
                                             <label class="col-sm-2 control-label no-padding-right">
                                               To date
                                            </label>
                                            <div class="col-sm-3">
                                              <span class="colon">:</span>
                                               <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <label class="col-sm-2 control-label no-padding-right">
                                                Agent Name
                                            </label>
                                            <div class="col-sm-3">
                                                <span class="colon">:</span>
                                                <asp:DropDownList ID="ddlAgentName" runat="server" CssClass="form-control input-sm">
                                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                     <asp:ListItem Value="1">Mahavir Agent Pvt. Ltd.</asp:ListItem>
                                                       <asp:ListItem Value="2">Sunil Agent Pvt. Ltd.</asp:ListItem>
                                                </asp:DropDownList>
                                               
                                            </div>
                                            <label class="col-sm-2 control-label no-padding-right">
                                                Booking Type
                                            </label>
                                              <div class="col-sm-2">
                                              <span class="colon">:</span>
                                             <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control input-sm">
                                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                     <asp:ListItem Value="1">Hotel</asp:ListItem>
                                                       <asp:ListItem Value="2">Bus</asp:ListItem>
                                                       <asp:ListItem Value="2">Vehicle</asp:ListItem>
                                                        <asp:ListItem Value="2">Tour Package</asp:ListItem>
                                                </asp:DropDownList>
                                                </div>
                                            <div class="col-sm-1">
                                                <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                                                    ValidationGroup="Search" TabIndex="1" OnClientClick="return validateshow();" />
                                            </div>
                                        </div>
                                        </div>
                                    </div>
             <div id="viewTable">
           <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Agent Name</th>
                    <th>Contact Person</th>
                    <th>Mobile No.</th>                   
                    <th>Booked No.</th>
                    <th>Booking Type</th>
                    <th>Revenue Amount(in Rs.)</th>
                    <th>Booking Date</th>
                    <th>Details</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                  <td>1</td>
                    <td>Mahavir Agent Pvt. Ltd.</td>
                    <td>Suresh</td> 
                    <td>8772888233</td>                  
                    <td>1120</td>
                    <td>Bus</td>
                    <td>10000</td>   
                    <td>11-Jan-2016</td>           
                    <td> <a href="#" data-toggle="modal" data-target="#myModaltakeAction" class="btn btn-success btn-xs"><i class="fa fa-eye"></i></a></td>                                     
                  </tr>
                   <tr>
                  <td>2</td>
                    <td>Sunil Agent Pvt. Ltd.</td>
                    <td>Sunil</td>
                     <td>8772788677</td>  
                    <td>1121</td>
                    <td>Vehicle</td>
                     <td>12000</td>       
                    <td>15-Jan-2016</td>           
                    <td><a href="#" data-toggle="modal" data-target="#myModaltakeAction" class="btn btn-success btn-xs"><i class="fa fa-eye"></i></a></td>                                           
                  </tr>
                    <tr>
                  <td>3</td>
                    <td>Dinesh Agent Pvt. Ltd.</td>
                    <td>Dinesh</td> 
                    <td>8772888233</td>                  
                    <td>1120</td>
                    <td>Hotel</td>
                    <td>10000</td>   
                    <td>11-Jan-2016</td>           
                    <td><a href="#" data-toggle="modal" data-target="#myModaltakeAction" class="btn btn-success btn-xs"><i class="fa fa-eye"></i></a></td>                                     
                  </tr>
                   <tr>
                  <td>4</td>
                    <td>Manjit Agent Pvt. Ltd.</td>
                    <td>Manjit</td>
                     <td>8772788677</td>  
                    <td>1121</td>
                    <td>Hotel</td>
                     <td>12000</td>       
                    <td>15-Jan-2016</td>           
                    <td><a href="#" data-toggle="modal" data-target="#myModaltakeAction" class="btn btn-success btn-xs"><i class="fa fa-eye"></i></a></td>                                           
                  </tr>
                </tbody>
              </table>
              </div>
            </div>

             <div class="modal fade" id="myModaltakeAction" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" >
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <a href="#" id="A1" class="btn btn-warning btn-sm pull-right"><span class="glyphicon glyphicon-print"></span></a>
        <h4 class="modal-title" id="H1">Booking &amp; Revenue Details</h4>
         
        </div>
        <div class="modal-body">
          <div class="table-responsive">
              <div class="form-horizontal">
   
    <div id="div1" runat="server">
  
    <div class="form-horizontal">
      <div class="form-group">
        <div class="col-sm-2 " for="ddlAgentName"> Agent Name</div>
        <div class="col-sm-4">
          <asp:Label ID="Label1" runat="server" CssClass="" Text="Mahavir Agent Pvt. Ltd."></asp:Label>
        </div>
       
      </div>
      <div class="form-group">
        <div class="col-sm-2 "> Contact Person</div>
        <div class="col-sm-4">
          <div class="input-group" style="width: 100%">
            <asp:Label ID="Label8" runat="server" CssClass="" Text="Raghab Sahoo"></asp:Label>
          </div>
        </div>
        <div class="col-sm-2 "> Mobile No.</div>
        <div class="col-sm-4">
          <div class="input-group" style="width: 100%">
            <asp:Label ID="Label9" runat="server" CssClass="" Text="8976543455"></asp:Label>
          </div>
        </div>
      </div>
      <div class="form-group">
        <div class="col-sm-2 ">O.R.S No.</div>
        <div class="col-sm-4">
          <div class="input-group" style="width: 100%">
            <asp:Label ID="Label10" runat="server" CssClass="" Text="78906666"></asp:Label>
          </div>
        </div>
        <div class="col-sm-2 ">Booking Date</div>
        <div class="col-sm-4">
            10/11/2015</div>
      </div>
        <div class="form-group">
        <div class="col-sm-2 ">Booking Type</div>
        <div class="col-sm-4">
          <div class="input-group" style="width: 100%">
            <asp:Label ID="Label101" runat="server" CssClass="" Text="Bus"></asp:Label>
          </div>
        </div>
        <div class="col-sm-2 ">Paid Amount</div>
        <div class="col-sm-4">
          <asp:Label ID="Label71" runat="server" CssClass="" Text="1000"></asp:Label>
        </div>
      </div>
    <div class="form-group">
        <div class="col-sm-2 ">Total Revenue</div>
        <div class="col-sm-4">
          <div class="input-group" style="width: 100%">
            <asp:Label ID="Label2" runat="server" CssClass="" Text="20002"></asp:Label>
          </div>
        </div>
       
      </div>
    </div>
    </div>
  </div>
          </div></div>
      
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
</asp:Content>
