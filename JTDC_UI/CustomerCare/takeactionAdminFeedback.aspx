<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="takeactionAdminFeedback.aspx.cs" Inherits="JTDC_UI.CustomerCare.takeactionAdminFeedback" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <p>
        <br />
        <br />
        <br />
    </p>
    <div class="top_tab_container">
        <a class="btn btn-info " href="../CustomerCare/viewAdminFeedBack.aspx">View</a> <a class="btn btn-info active" 
            href="#">Take Action</a>
        <br />
    </div>
    <p>
        &nbsp;</p>
    <p>
        <br />
    </p>
    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Enter 
                    Token No</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                    <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control" 
                        PlaceHolder="Complain No"></asp:TextBox>
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
        </table>
    </div>
    <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th class="noPrint" width="3%">
                        &nbsp;</th>
                    <th width="50">
                        SL #</th>
                    <th>
                        Token &nbsp; No</th>
                    <th>
                        Feedback Description</th>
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
                    AC temp should be normal</td>
                <td>
                    10-11-2015</td>
                <td>
                    Bhubaneswar</td>
                <td>
                    Open</td>
                <td>
                    <asp:Button ID="Button1" runat="server"   class="btn btn-success btn-sm" Text="TakeAction" />
                </td>
                <td>
                    <asp:Button ID="Button5"  class="btn btn-danger btn-sm" runat="server" Text="Escalate" />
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
                    Fan is required</td>
                <td>
                    10-11-2015</td>
                <td>
                    Cuttack</td>
                <td>
                    Closed</td>
                <td>
                    <asp:Button ID="Button2" runat="server"  class="btn btn-success btn-sm" Text="TakeAction" />
                </td>
                <td>
                    <asp:Button ID="Button6"  class="btn btn-danger btn-sm" runat="server" Text="Escalate" />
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
                    Wifi should be there</td>
                <td>
                    11-11-2015</td>
                <td>
                    Balasore</td>
                <td>
                    Closed</td>
                <td>
                    <asp:Button ID="Button3" runat="server"   class="btn btn-success btn-sm" Text="TakeAction" />
                </td>
                <td>
                    <asp:Button ID="Button7" runat="server"  class="btn btn-danger btn-sm" Text="Escalate" />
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
                    Small library
                </td>
                <td>
                    12-11-2015</td>
                <td>
                    Cuttack</td>
                <td>
                    Open</td>
                <td>
                    <asp:Button ID="Button4" runat="server"   class="btn btn-success btn-sm" Text="TakeAction" />
                </td>
                <td>
                    <asp:Button ID="Button8" runat="server"  class="btn btn-danger btn-sm" Text="Escalate" />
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
