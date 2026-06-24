<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="reportForPendingComplain.aspx.cs" Inherits="JTDC_UI.CustomerCare.reportForPendingComplain" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "Pending Complain Report";
    
     printMe = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="clearfix"></div>
  <div class="clearfix"></div>
   <div class="clearfix"></div>
    <div class="clearfix"></div>
    <h4 id="H1" class="modal-title">
        &nbsp;Complain</h4>
    <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>
    <div id="Div1">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th class="noPrint" width="3%">
                        &nbsp;</th>
                    <th width="50">
                        SL #</th>
                    <th>
                        Complain No</th>
                    <th>
                        Complain Name</th>
                    <th>
                        Details</th>
                    <th>
                        Date</th>
                    <th>
                        Location</th>
                    <th>
                        Status</th>
                    <th>
                        Take Action</th>
                    <th>
                        Escalation</th>
                </tr>
            </thead>
            <tr>
                <th class="noPrint">
                    &nbsp;</th>
                <td>
                    1</td>
                <td>
                    20151000001</td>
                <td>
                    Bhagya</td>
                <td>
                    Violation</td>
                <td>
                    10-11-2015</td>
                <td>
                    Bhubaneswar</td>
                <td>
                    InProgress</td>
                <td>
                    <asp:Button ID="Button9" runat="server"  class="btn btn-success btn-sm"  Text="Open" />
                </td>
                <td>
                    <asp:Button ID="Button10" runat="server" class="btn btn-danger btn-sm" Text="Escalate" />
                </td>
            </tr>
            <tr>
                <th class="noPrint">
                    &nbsp;</th>
                <td>
                    2</td>
                <td>
                    20151000002</td>
                <td>
                    Subhashree</td>
                <td>
                    Falsifying data</td>
                <td>
                    10-11-2015</td>
                <td>
                    Cuttack</td>
                <td>
                    InProgress</td>
                <td>
                    <asp:Button ID="Button11" runat="server"  class="btn btn-success btn-sm"  Text="Open" />
                </td>
                <td>
                    <asp:Button ID="Button12" runat="server" class="btn btn-danger btn-sm" Text="Escalate" />
                </td>
            </tr>
            <tr>
                <th class="noPrint">
                    &nbsp;</th>
                <td>
                    3</td>
                <td>
                    20151000003</td>
                <td>
                    Rahul</td>
                <td>
                    Research misconduct</td>
                <td>
                    11-11-2015</td>
                <td>
                    Balasore</td>
                <td>
                    InProgess</td>
                <td>
                    <asp:Button ID="Button13"  class="btn btn-success btn-sm"  runat="server" Text="Open" />
                </td>
                <td>
                    <asp:Button ID="Button14" runat="server" Text="Escalate" class="btn btn-danger btn-sm" />
                </td>
            </tr>
            <tr>
                <th class="noPrint">
                    &nbsp;</th>
                <td>
                    4</td>
                <td>
                    20151000004</td>
                <td>
                    Raghab</td>
                <td>
                    Provision of falsified records</td>
                <td>
                    12-11-2015</td>
                <td>
                    Cuttack</td>
                <td>
                    InProgress</td>
                <td>
                    <asp:Button ID="Button15"  class="btn btn-success btn-sm"  runat="server" Text="Open" />
                </td>
                <td>
                    <asp:Button ID="Button16" runat="server" Text="Escalate" class="btn btn-danger btn-sm" />
                </td>
            </tr>
        </table>
    </div>
    &nbsp;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>
</asp:Content>
