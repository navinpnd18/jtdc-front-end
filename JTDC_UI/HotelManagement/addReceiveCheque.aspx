<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addReceiveCheque, App_Web_addreceivecheque.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
    <div class="table-responsive">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="50">
                        SL #
                    </th>
                    <th>
                        Select All CheckBox
                    </th>
                    <th>
                        Book No.
                    </th>
                    <th>
                        Consumer Name
                    </th>
                    <th>
                        Book Cancel Type
                    </th>
                    <th>
                        Bill Amount
                    </th>
                    <th>
                        Refund Amount
                    </th>
                    <th>
                        Cheque No.
                    </th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>
                        1
                    </td>
                    <td>
                        <asp:CheckBox ID="CheckBox1" runat="server" />
                    </td>
                    <td>
                        432234
                    </td>
                    <td>
                        Suresh Mishra
                    </td>
                    <td>
                        TIC
                    </td>
                    <td>
                        20000
                    </td>
                    <td>
                        460
                    </td>
                    <td>
                        234232
                    </td>
                </tr>
                <tr>
                    <td>
                        1
                    </td>
                    <td>
                        <asp:CheckBox ID="CheckBox2" runat="server" />
                    </td>
                    <td>
                        788843
                    </td>
                    <td>
                        Mahima Das
                    </td>
                    <td>
                        Travel Agent
                    </td>
                    <td>
                        40000
                    </td>
                    <td>
                        788
                    </td>
                    <td>
                        899877
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</asp:Content>
