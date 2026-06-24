<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeBehind="RptAgentwiseRevenueCollection.aspx.cs" Inherits="JTDC_UI.AgentMgmt.RptAgentwiseRevenue" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        backMe = true;
        MasterTitle = "Reports on Agentwise Revenue Collection"  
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
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 control-label no-padding-right">
                    To date
                </label>
                <div class="col-sm-2">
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
                <div class="col-sm-2">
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
        </div>
        <div id="viewTable">
            <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                    <tr>
                        <th width="50">
                            SL #
                        </th>
                        <th>
                            Agent Name
                        </th>
                        <th>
                            Contact Person
                        </th>
                        <th>
                            Mobile No.
                        </th>
                        <th>
                            Email Id
                        </th>
                        <th>
                            Revenue Source
                        </th>
                        <th>
                            Collection Amount (in Rs.)
                        </th>
                        <th>
                            Revenue Amount (in Rs.)
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                            1
                        </td>
                        <td>
                            Mahavir Agent Pvt. Ltd.
                        </td>
                        <td>
                            Suresh
                        </td>
                        <td>
                            3213213
                        </td>
                        <td>
                            suresh@gmail.com
                        </td>
                        <td>
                            Hotel</td>
                        <td>
                            250000
                        </td>
                        <td>
                            50000
                        </td>
                    </tr>
                    <tr>
                        <td>
                            2
                        </td>
                        <td>
                            Sunil Agent Pvt. Ltd.
                        </td>
                        <td>
                            Sunil
                        </td>
                        <td>
                            867867867
                        </td>
                        <td>
                            Sunil@gmail.com
                        </td>
                        <td>
                            Hotel</td>
                        <td>
                            300000
                        </td>
                        <td>
                            70000
                        </td>
                    </tr>
                    <td>
                        3
                    </td>
                    <td>
                        Ratnesh Agent Pvt. Ltd.
                    </td>
                    <td>
                        Ratnesh
                    </td>
                    <td>
                        3213213
                    </td>
                    <td>
                        Ratnesh@gmail.com
                    </td>
                    <td>
                        Vehicle</td>
                    <td>
                        250000
                    </td>
                    <td>
                        50000
                    </td>
                    </tr>
                    <tr>
                        <td>
                            4
                        </td>
                        <td>
                            Ratan Agent Pvt. Ltd.
                        </td>
                        <td>
                            Ratan
                        </td>
                        <td>
                            867867867
                        </td>
                        <td>
                            ratan@gmail.com
                        </td>
                        <td>
                            Your Package</td>
                        <td>
                            300000
                        </td>
                        <td>
                            70000
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
