<%@ page language="C#" autoeventwireup="true" inherits="PaymentHistoryDetails" CodeFile="PaymentHistoryDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" language="javascript">
        PrintMe = "yes";
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="table-responsive">
        <div id="viewTable">
        <asp:GridView ID="grdPaymentHistory" runat="server" AutoGenerateColumns="False"
            CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
            class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
            OnRowDataBound="grdPaymentHistory_RowDataBound">
            <Columns>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Money Receipt No." DataField="BookingRefNo"></asp:BoundField>
                <asp:BoundField HeaderText="Paid Amount" DataField="Amount"></asp:BoundField>
                <asp:BoundField HeaderText="Bill Date" DataField="BillDate"></asp:BoundField>
                <asp:BoundField HeaderText="Mode Of Payment" DataField="PaymentMode"></asp:BoundField>
                <asp:BoundField HeaderText="Cheque/DD No." DataField="ChequeDDNo"></asp:BoundField>
                <asp:BoundField HeaderText="Remarks" DataField="Remarks"></asp:BoundField>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <HeaderStyle Font-Bold="True" />
            <PagerStyle CssClass="paging" />
        </asp:GridView>
    </div>
    </div>
    </form>
</body>
</html>
