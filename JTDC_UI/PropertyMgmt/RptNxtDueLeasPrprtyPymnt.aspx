<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="RptNxtDueLeasPrprtyPymnt.aspx.cs" Inherits="PropertyMgmt_RptNxtDueLeasPrprtyPymnt" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    printMe = true;
    backMe = true;
    MasterTitle = "Next Payment Due Date Details"
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
<div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    Hotel Name</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlLeasePrpty" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="btnShow" runat="server" Text="Show" 
                        CssClass="btn btn-success btn-sm" onclick="btnShow_Click" />
                         
                </div>
            </div>
        </div>
    </div>
    <div class="clearfix">
    </div>
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="grdLesPrptyDtls" runat="server" AutoGenerateColumns="False" CellPadding="0" DataKeyNames="PropertyID"
            ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive table-striped"
             HeaderStyle-CssClass="GVHeader"> 
            <Columns>
                <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex + 1%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                <asp:BoundField HeaderText="Hotel Name" NullDisplayText="-" DataField="UnitName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Next Payment Due Date" NullDisplayText="-" DataField="FromDate">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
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
    <asp:UpdateProgress ID="updateProgress" runat="server">
                <ProgressTemplate>
                    <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0;
                        right: 0; left: 0; z-index: 9999999; -ms-filter: 'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';
                        filter: alpha(opacity=50); -moz-opacity: 0.5; opacity: 0.5; background-color: #000;">
                        <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/img/LoadingNew.gif"
                            AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed;
                            top: 10%; left: 40%;" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
     <script type="text/javascript" language="javascript">
         window.onload = function () {
             $('#mainContent_ddlLeasePrpty_chzn_anc').focus();
         }
         function pageLoad() {
             $(function () {
                 $('#<%=ddlLeasePrpty.ClientID%>').chosen({ allow_single_deselect: true });
                 $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
             });
         }
    </script>
</asp:Content>

