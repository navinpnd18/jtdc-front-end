<%@ page title="" language="C#" autoeventwireup="true" inherits="Tender_disqualifyBidder" CodeFile="disqualifyBidder.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../includes/tenderheader.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC::Web Portal</title>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
    <link href="../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
    <form id="form1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <div id="main-slider-in">
        <img src="../images/inner-banner.jpg" alt="" width="100%" class="slider-img" />
    </div>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
    <ucnavigation:navigation ID="navigation1" runat="server" />
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container alter-colm">
                
                <!--/Navigation end-->
                <a href="javascript:void();" onclick="goBack();" class="knowmore-lnk morelnk-default screenReader"
                    title="Previous" tabindex="11"><i class="fa fa-angle-left"></i></a>
                <div class="clearfix">
                </div>
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <div class="searchTable">
                            <div class="form-horizontal">
                                <div class="form-group">
                                    <label class="col-sm-2">
                                        Tender No.</label>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" TabIndex="5"
                                            Enabled="true" AutoPostBack="true" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <span class="requirred">*</span>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1">
                                        Work No.</label>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddworkNo" runat="server" CssClass="form-control" TabIndex="5"
                                            Enabled="true">
                                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requirred">*</span>
                                    </div>
                                    <div class="col-sm-1">
                                        <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                            OnClick="btnShow_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div style="text-align: right" id="divPagingShow" runat="server">
                            <span class="text-muted">Results
                                <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                                -
                                <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                                of
                                <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
                                <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
                                    <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                                    <asp:ListItem Value="20">20</asp:ListItem>
                                    <asp:ListItem Value="50">50</asp:ListItem>
                                    <asp:ListItem Value="100">100</asp:ListItem>
                                    <asp:ListItem Value="500">500</asp:ListItem>
                                </asp:DropDownList>
                            </span>
                            <asp:HiddenField ID="hdnTotalCount" runat="server" />
                        </div>
                        <div id="viewTable">
                            <asp:GridView ID="grdDoc" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                HeaderStyle-CssClass="GVHeader" Width="100%" DataKeyNames="UploadDocId" EmptyDataText="No Record(s) Found!">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl #">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Tender No." DataField="TenderNo" />
                                    <asp:BoundField HeaderText="Tender Description" DataField="WorkDec" />
                                    <asp:BoundField HeaderText="Work No" DataField="WorkNo" />
                                    <asp:BoundField HeaderText="EMD" DataField="EMD" />
                                    <asp:BoundField HeaderText="Cost of BOQ" DataField="CostofBOQ" />
                                    <asp:BoundField HeaderText="COT" DataField="COTDesc" />
                                    <asp:BoundField HeaderText="Tender Authorized Date" DataField="AuthorizedDate" />
                                    <asp:BoundField HeaderText="Status" DataField="Remarks" />
                                </Columns>
                                <HeaderStyle Font-Bold="True" />
                                <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="4" />
                                <PagerStyle CssClass="paging" />
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer" runat="server" />
    <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('DisqualifyBidder', 'glOther', 'Disqualify Bidder', '', '');
        });
   
    </script>
</body>
</html>
