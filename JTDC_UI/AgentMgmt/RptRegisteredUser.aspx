<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="RptRegisteredUser.aspx.cs" Inherits="JTDC_UI.AgentMgmt.RptRegisteredUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    printMe = true;
    backMe = true;
    MasterTitle = "Report on Registered Agents"  
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
            <div class="table-responsive">
              <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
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
                    <th>Registration No.</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                  <td>1</td>
                    <td>Mahavir Agent Pvt. Ltd.</td>
                    <td>Suresh</td>
                    <td>3213213</td>
                    <td>suresh@gmail.com</td>
                    <td>234234343</td>                                       
                  </tr>
                   <tr>
                  <td>2</td>
                    <td>Sunil Agent Pvt. Ltd.</td>
                    <td>Sunil</td>
                    <td>867867867</td>
                    <td>Sunil@gmail.com</td>
                    <td>9897979798789</td>                                       
                  </tr>
                    <tr>
                  <td>3</td>
                    <td>Rabindra Agent Pvt. Ltd.</td>
                    <td>Rabindra</td>
                    <td>867867867</td>
                    <td>rabindra@gmail.com</td>
                    <td>9897979798789</td>                                       
                  </tr>
                    <tr>
                  <td>4</td>
                    <td>Dinesh Agent Pvt. Ltd.</td>
                    <td>Dinesh</td>
                    <td>867867867</td>
                    <td>dinesh@gmail.com</td>
                    <td>9897979798789</td>                                       
                  </tr>
                </tbody>
              </table>
              </div>
            </div>
</asp:Content>
