<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="RptAgentwiseComminsion.aspx.cs" Inherits="JTDC_UI.AgentMgmt.RptAgentWiseCommision" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    printMe = true;
    backMe = true;
    MasterTitle = "Reports on Agentwise Commission"
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
            <div class="table-responsive">
              <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                        <div class="form-group">
                                            <label class="col-sm-1 control-label no-padding-right">
                                                Agent Name
                                            </label>
                                            <div class="col-sm-3">
                                                <span class="colon">:</span>
                                                <asp:DropDownList ID="ddlAgentName" runat="server" CssClass="form-control input-sm">
                                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                     <asp:ListItem Value="1">Mahavir Agent Pvt. Ltd.</asp:ListItem>
                                                       <asp:ListItem Value="2">Sunil Agent Pvt. Ltd.</asp:ListItem>
                                                </asp:DropDownList>
                                                <span class="requireed">*</span>
                                            </div>
                                            <div class="col-sm-1">
                                                <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                                                    ValidationGroup="Search" TabIndex="1" OnClientClick="return validateshow();" />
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
                    <th>Agent Commission (in Rs.)</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                  <td>1</td>
                    <td>Mahavir Agent Pvt. Ltd.</td>
                    <td>Suresh</td>
                    <td>3213213</td>
                    <td>suresh@gmail.com</td>
                    <td><a href="#" data-toggle="modal" data-target="#myModal1">10000</a></td>                                       
                  </tr>
                   <tr>
                  <td>2</td>
                    <td>Sunil Agent Pvt. Ltd.</td>
                    <td>Sunil</td>
                    <td>867867867</td>
                    <td>Sunil@gmail.com</td>
                    <td><a href="#" data-toggle="modal" data-target="#myModal1">10000</a></td>                                       
                  </tr>
                   <tr>
                  <td>3</td>
                    <td>Sandeep Agent Pvt. Ltd.</td>
                    <td>Sandeep</td>
                    <td>3213213</td>
                    <td>sandeep@gmail.com</td>
                    <td><a href="#" data-toggle="modal" data-target="#myModal1">10000</a></td>                                       
                  </tr>
                   <tr>
                  <td>4</td>
                    <td>Jeetendra Agent Pvt. Ltd.</td>
                    <td>Jeetendra</td>
                    <td>867867867</td>
                    <td>jitendra@gmail.com</td>
                    <td><a href="#" data-toggle="modal" data-target="#myModal1">10000</a></td>                                       
                  </tr>
                </tbody>
              </table>
              </div>
            </div>

            <!-- Modal -->
<div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="myModalLabel">Commission Details</h4>
      </div>
      <div class="modal-body">
        <div class="addTable">
       <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>                 
                    <th width="50">SL #</th> 
                    <th>Booking No.</th>
                     <th>Commission (in Rs.)</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                  <td>1</td>
                    <td>235461</td>
                    <td>1000</td>
                  </tr>
                   <tr>
                  <td>2</td>
                    <td>235462</td>
                    <td>2000</td>
                  </tr>
                   <tr>
                  <td>3</td>
                   <td>235463</td>
                    <td>2000</td>
                  </tr>
                   <tr>
                  <td>4</td>
                    <td>235464</td>
                    <td>2000</td>
                  </tr>
                   <tr>
                  <td>5</td>
                   <td>235465</td>
                    <td>2000</td>
                  </tr>
                   <tr>
                  <td>6</td>
                    <td>235466</td>
                    <td>1000</td>
                  </tr>
                </tbody>
              </table>
        </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
</asp:Content>
