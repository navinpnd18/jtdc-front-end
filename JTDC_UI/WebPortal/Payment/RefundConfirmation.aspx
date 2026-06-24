<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="WebPortal_Payment_RefundConfirmation" CodeFile="RefundConfirmation.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Cancel Request"    
    </script>
    <style type="text/css">
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="table-responsive" id="viewTable">
        <table>
            <tr>
                <td colspan="3" align="center">
                  <h4 class="margint-35">
                   Refund Payment</h4>
                </td>
            </tr>
            <tr>
                <td>
                   <asp:GridView ID="grdCancelDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader">
                        <RowStyle CssClass="gridrow" />
                        <Columns>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkSelectAll" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                </ItemTemplate>
                                <ItemStyle Width="25px" />
                                <HeaderStyle Width="25px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sl.#">
                                <ItemTemplate>
                                    <span>
                                        <%#Container.DataItemIndex + 1%>
                                    </span>
                                    <asp:HiddenField ID="hdnCancelID" runat="server" Value='<%# Eval("CancelID") %>' />
                                    <asp:HiddenField ID="hdnBookingID" runat="server" Value='<%# Eval("BookingID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Hotel Name" DataField="PropertyName"></asp:BoundField>
                            <asp:BoundField HeaderText="Booking Amount" DataField="TotalAmount"></asp:BoundField>
                            <asp:BoundField HeaderText="Tax Amount" DataField="TaxAmount"></asp:BoundField>
                            <asp:BoundField HeaderText="Cancellation Charges" DataField="Discount"></asp:BoundField>
                            <asp:BoundField HeaderText="Refund Amount" DataField="Amount"></asp:BoundField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                No Records Found.
                            </div>
                        </EmptyDataTemplate>
                        <HeaderStyle Font-Bold="True" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <asp:UpdatePanel ID="udpFacility" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <h4 class="margint-35">
                    Refund Payment</h4>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2">
                                <b>Booking Ref.No.</b></label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                               <b><asp:Label ID="lblReferenceNo" runat="server"></asp:Label></b>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">
                                <b>Booking Amount</b></label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                               <b><asp:Label ID="lblBookingAmount" runat="server"></asp:Label></b>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">
                               <b> Refund Amount</b></label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                              <b> <asp:Label ID="lblRefundAmount" runat="server"></asp:Label></b>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-12 col-lg-offset-2 col-sm-offset-2" style="padding-top: 10px;">
                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" 
                                    Text="Refund" onclick="btnSubmit_Click"
                                    />
                                <%--   <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="4" OnClick="btnReset_Click" OnClientClick="return Reset();" />
                        <asp:HiddenField ID="hdnId" runat="server" Value="0" />--%>
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpFacility"
            runat="server">
            <ProgressTemplate>
                <div class="divWaiting">
                    <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                    <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
</asp:Content>
