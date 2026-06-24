<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="viewOnlineComplaint.aspx.cs" Inherits="JTDC_UI.CustomerCare.viewOnlineComplaint" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "Complaint Details";
   
     printMe = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <br />
    <br />
    <br />
<div class="searchTable">
       
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
            <td>
                Complaint Catagory</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" >
                        <asp:ListItem>--Select--</asp:ListItem>
                       <asp:ListItem>Inter District related Permit</asp:ListItem>
                       <asp:ListItem>Room Service</asp:ListItem>
                    </asp:DropDownList>
              
                </td>
                <td>
                Enter 
                    Token No</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                    <asp:TextBox ID="TextBox1" PlaceHolder="Token No" runat="server" CssClass="form-control"></asp:TextBox>
              
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
        </table>
    </div>
    <div class="text-right">
        Results 1 - 7 Of 7</div>
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="50">
                        SL #</th>
                    <th>
                        Token No</th>
                    <th>
                        Complaint Name</th>
                    <th>
                        Complaint Details</th>
                    <th>
                        Complaint Status</th>
                    <th>
                        Complaint Date</th>
                    <th>
                        Location</th>
                    <th>
                        Action Taken BY</th>
                    <th class="noPrint">
                        Details</th>
                </tr>
            </thead>
            <tr>
                <td>
                    1</td>
                <td>
                    20151000001</td>
                <td>
                    Bhagya</td>
                <td>
                    Violation</td>
                <td>
                    InProgress</td>
                <td>
                    10-11-2015</td>
                <td>
                    Bhubaneswar</td>
                <td>
                    Sri PC.Behera</td>
                <td class="noPrint">
                    <input class="btn btn-success btn-sm" type="submit" value="View" /></td>
            </tr>
            <tr>
                <td>
                    2</td>
                <td>
                    20151000002</td>
                <td>
                    Subhashree</td>
                <td>
                    Falsifying data</td>
                <td>
                    InProgress</td>
                <td>
                    10-11-2015</td>
                <td>
                    Cuttack</td>
                <td>
                    Sri Imami Panda</td>
                <td class="noPrint">
                    <input class="btn btn-success btn-sm" type="submit" value="View" />&nbsp;</td>
            </tr>
            <tr>
                <td>
                    3</td>
                <td>
                    20151000003</td>
                <td>
                    Rahul</td>
                <td>
                    Research misconduct</td>
                <td>
                    Resolved</td>
                <td>
                    11-11-2015</td>
                <td>
                    Balasore</td>
                <td>
                    Sri PC.Behera</td>
                <td class="noPrint">
                    <input class="btn btn-success btn-sm" type="submit" value="View" /></td>
            </tr>
            <tr>
                <td>
                    4</td>
                <td>
                    20151000004</td>
                <td>
                    Raghab</td>
                <td>
                    Provision of falsified records</td>
                <td>
                    Resolved</td>
                <td>
                    12-11-2015</td>
                <td>
                    Cuttack</td>
                <td>
                    Sri Imami Panda</td>
                <td class="noPrint">
                    <input class="btn btn-success btn-sm" type="submit" value="View" /></td>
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
