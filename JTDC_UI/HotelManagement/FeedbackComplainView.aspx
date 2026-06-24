<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="FeedbackComplainView, App_Web_feedbackcomplainview.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Feedback & Complain" 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-2 col-sm-2">
                    Hotel Name</label>
                <div class="col-md-3 col-sm-4">
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" TabIndex="5">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                        <asp:ListItem Value="1">Hotel Ratan Vihar, Dhanbad</asp:ListItem>
                        <asp:ListItem Value="2">Hotel Basuki Vihar, Dumka</asp:ListItem>
                        <asp:ListItem Value="3">Tourist Complex, Urwan</asp:ListItem>
                        <asp:ListItem Value="4">Hotel Prabhat Vihar, Netrahat</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="Button1" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                </div>
            </div>
        </div>
    </div>
    <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="50">
                        SL #
                    </th>
                    <th>
                        Tourist Name
                    </th>
                    <th>
                        Address
                    </th>
                    <th>
                        Phone No.
                    </th>
                    <th>
                        Comments
                    </th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>
                        1
                    </td>
                    <td>
                        Suresh
                    </td>
                    <td>
                        Ranchi
                    </td>
                    <td>
                        435783458
                    </td>
                    <td>
                        ok
                    </td>
                </tr>
                <tr>
                    <td>
                        2
                    </td>
                    <td>
                        Manish
                    </td>
                    <td>
                        Ranchi
                    </td>
                    <td>
                        65567567567
                    </td>
                    <td>
                        ok
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
            </li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>
</asp:Content>
