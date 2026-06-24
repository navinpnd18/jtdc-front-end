<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="cancellationRequest.aspx.cs" Inherits="JTDC_UI.AgentMgmt.cancellationRequest" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    printMe = true;
    backMe = true;
    MasterTitle = "Cancellation Report"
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
                                                     <asp:ListItem Value="1">Bus</asp:ListItem>
                                                       <asp:ListItem Value="2">Hotel</asp:ListItem>
                                                        <asp:ListItem Value="2">Vehicle</asp:ListItem>
                                                         <asp:ListItem Value="2">Tour Package</asp:ListItem>
                                                </asp:DropDownList>
                                               
                                            </div>
                                            <div class="col-sm-2">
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
                    <th>Email Id</th>
                    <th>Booking Type</th>
                    <th>Cancelled on&nbsp; </th>
                    <th>Status</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                  <td>1</td>
                    <td>Mahavir Agent Pvt. Ltd.</td>
                    <td>Suresh</td>
                    <td>3213213</td>
                    <td>suresh@gmail.com</td>
                    <td>Bus</td>
                    <td>&nbsp;</td>                                       
                    <td>Open</td>                                       
                  </tr>
                   <tr>
                  <td>2</td>
                    <td>Sunil Agent Pvt. Ltd.</td>
                    <td>Sunil</td>
                    <td>867867867</td>
                    <td>Sunil@gmail.com</td>
                    <td>Vehicle</td>
                    <td>12/12/2015</td>                                       
                    <td>Cancelled</td>                                       
                  </tr>
                   <tr>
                  <td>3</td>
                    <td>Sandeep Agent Pvt. Ltd.</td>
                    <td>Sandeep</td>
                    <td>3213213</td>
                    <td>sandeep@gmail.com</td>
                    <td>Hotel</td>
                    <td>&nbsp;</td>                                       
                    <td>Open</td>                                       
                  </tr>
                   <tr>
                  <td>4</td>
                    <td>Jeetendra Agent Pvt. Ltd.</td>
                    <td>Jeetendra</td>
                    <td>867867867</td>
                    <td>jitendra@gmail.com</td>
                    <td>Tour Package</td>
                    <td>16/12/2015</td>                                       
                    <td>Cancelled</td>                                       
                  </tr>
                </tbody>
              </table>
              </div>
            </div>
</asp:Content>
