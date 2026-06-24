<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="GenerateCommissionInvoice" CodeFile="GenerateCommissionInvoice.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Generate Invoice";
        printMe = true;
        indicate = true;
    </script>
    <style type="text/css">
        #mainContent_lblShowText
        {
            margin: 20px auto;
            text-align: center;
            display: block;
            color: #989898;
            font-family: Verdana;
            font-size: 20px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    Authority Type</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlAuthorityType" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlAuthorityType_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-lg-1 col-sm-2">
                    Authority</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlAuthority" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlAuthority_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    Year
                </label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlYear_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-lg-1 col-sm-2">
                    Upto Month</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <asp:ListItem Value="1">Jan</asp:ListItem>
                        <asp:ListItem Value="2">Feb</asp:ListItem>
                        <asp:ListItem Value="3">Mar</asp:ListItem>
                        <asp:ListItem Value="4">Apr</asp:ListItem>
                        <asp:ListItem Value="5">May</asp:ListItem>
                        <asp:ListItem Value="6">Jun</asp:ListItem>
                        <asp:ListItem Value="7">Jul</asp:ListItem>
                        <asp:ListItem Value="8">Aug</asp:ListItem>
                        <asp:ListItem Value="9">Sep</asp:ListItem>
                        <asp:ListItem Value="10">Oct</asp:ListItem>
                        <asp:ListItem Value="11">Nov</asp:ListItem>
                        <asp:ListItem Value="12">Dec</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
        </div>
    </div>
    <div>
        <asp:Label ID="lblShowText" runat="server" Text=""></asp:Label>
    </div>
    <div class="clearfix">
    </div>
    <div id="divViewInvoiceDtls" runat="server">
        <div id="viewTable" class="table-responsive">
             <asp:GridView ID="grdInvoiceDtls" runat="server" AutoGenerateColumns="False" CellPadding="0" DataKeyNames="ComisonInvocId,BookingAmount,ComisonInvocSts"
                ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader">
                <Columns>
                    <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                        <ItemTemplate>
                            <%#Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Due Date" NullDisplayText="-" DataField="EffectTo">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                     <%--<asp:BoundField HeaderText="Total Booking Amount" ItemStyle-Width="5%">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>--%>
                    <asp:BoundField HeaderText="Total Commission Amount" NullDisplayText="-" DataField="CommissionAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Previous Due Amount" NullDisplayText="-" DataField="PreviousDueAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="Total Amount" NullDisplayText="-" DataField="TotalAmount">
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
        <div class="form-group" id="divGnrtCntrl" runat="server">
                            <div class="col-sm-8 col-lg-offset-2 col-sm-offset-2" style="padding-top: 10px;">
                                <asp:Button ID="btnGenerate" runat="server" Text="Generate Invoice" CssClass="btn btn-success btn-sm" OnClick="btnGenerate_Click" />
                            </div>
                        </div>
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
        //        $(document).ready(function () {
        window.onload = function () {
            $('#mainContent_ddlAuthorityType_chzn_anc').focus();
        }
        function pageLoad() {
            $(function () {
                $('#<%=ddlAuthorityType.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlAuthority.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlYear.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlMonth.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
        }
    </script>
</asp:Content>
