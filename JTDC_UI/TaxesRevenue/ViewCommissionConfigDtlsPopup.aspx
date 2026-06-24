<%@ page language="C#" autoeventwireup="true" inherits="ViewCommissionConfigDtlsPopup" CodeFile="ViewCommissionConfigDtlsPopup.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div class="table-responsive">
        <div class="form-horizontal">
            <div class="well well-sm custom_color">
                <div class="addTable">
                    <h5>
                        <asp:Label ID="lblheading" runat="server" Text=""></asp:Label></h5>
                </div>
                <div id="viewTable" class="table-responsive">
                    <asp:GridView ID="grdConfigDtls" runat="server" AutoGenerateColumns="False"
                        CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                        class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader">
                        <Columns>
                            <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Effect From" NullDisplayText="-" DataField="EffectOn">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Effect To" NullDisplayText="-" DataField="EffectTo">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Commission/Sharing (in %)" NullDisplayText="-" DataField="SharingPercentage">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                            </asp:BoundField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                No Records Found.
                            </div>
                        </EmptyDataTemplate>
                        <HeaderStyle Font-Bold="True" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
