<%@ page language="C#" autoeventwireup="true" inherits="HotelManagement_RateBreakUp, App_Web_ratebreakup.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

    <div id="divRateBreakUp" style="color:Red">
    NB :- Tax = Tax (Price+Extra Person Price) * No of Days
    </div>
    <div id="viewTable">
                    <asp:GridView ID="grdBookingDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" 
                        >
                        <RowStyle CssClass="gridrow" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sl.#">
                                <ItemTemplate>
                                    <span>
                                        <%#Container.DataItemIndex + 1%>
                                        <asp:HiddenField ID="hdnRoomTypeid" runat="server" Value='<%# Eval("RoomType") %>' />
                                    <asp:HiddenField ID="hdnAdult" runat="server" Value='<%# Eval("NoOfAdult") %>' />
                                    <asp:HiddenField ID="hdnchild" runat="server" Value='<%# Eval("NoOfChild") %>' />
                                    <asp:HiddenField ID="hdnChildAge1" runat="server" Value='<%# Eval("ChildAge1") %>' />
                                    <asp:HiddenField ID="hdnChildAge2" runat="server" Value='<%# Eval("ChildAge2") %>' />
                                    <asp:HiddenField ID="hdnExtraPersonAllowed" runat="server" Value='<%# Eval("ExtraPersonAllowed") %>' />
                                    <asp:HiddenField ID="hdnRoomID" runat="server" Value='<%# Eval("RoomID") %>' />
                                    <asp:HiddenField ID="hdnAmount" runat="server" Value='<%# Eval("Amount") %>' />
                                    <asp:HiddenField ID="hdnNoOfExtraPerson" runat="server" Value='<%# Eval("TotalCount") %>' />
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName"></asp:BoundField>
                            <asp:BoundField HeaderText="Price Per Day" DataField="PricePerDay"></asp:BoundField>
                            <asp:BoundField HeaderText="Extra Person Rate" DataField="ExtraPersonRate"></asp:BoundField>
                            <asp:BoundField HeaderText="Adult" DataField="NoOfAdult"></asp:BoundField>
                            <asp:BoundField HeaderText="Child" DataField="NoOfChild"></asp:BoundField>
                            <%--<asp:BoundField HeaderText="Room No." DataField="RoomNo"></asp:BoundField>--%>
                            <asp:BoundField HeaderText="Extra Person Allowed" DataField="AllowedExtraPerson">
                            </asp:BoundField>
                            <asp:BoundField HeaderText="No. Of Extra Person" DataField="TotalCount"></asp:BoundField>
                            <asp:BoundField HeaderText="Price" DataField="Amount"></asp:BoundField>
                            
                           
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
    </form>
</body>
</html>
