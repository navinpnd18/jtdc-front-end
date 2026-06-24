<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Tender_TenderAdvertisement" CodeFile="TenderAdvertisement.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../includes/headerNew.ascx" TagName="header" TagPrefix="ucheader" %>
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
    <script src="../js/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="../js/custom.js" type="text/javascript"></script>
    <script src="../js/bootstrap-datepicker.min.js" type="text/javascript"></script>
</head>
<body class="contentpage page-cont">
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <div id="main-slider-in">
        <img src="../images/inner-banner.jpg" alt="Jharkhand Tourism Development Corporation"
            width="100%" class="slider-img" />
    </div>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
        <ucnavigation:navigation ID="navigation1" runat="server" />
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container alter-colm">
                <!--/Navigation end-->
                <%--<a href="javascript:void();" onclick="goBack();" class="knowmore-lnk morelnk-default screenReader"
                    title="Previous" tabindex="11"><i class="fa fa-angle-left"></i></a>--%>
                <div class="clearfix">
                </div>
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="searchTable">
                    <div class="form-horizontal">
                        <div class="paging-area text-right">
                            <a href="BidderLogin.aspx" class="btn btn-info btn-sm pull-right">Bidders login</a>
                            <div class="noPrint pull-right margin-5" id="divPagingShow" runat="server" style="display: none;">
                                <span class="text-muted">Result
                                    <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                                    -
                                    <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                                    of
                                    <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal></span>
                                <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
                                    <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                                    <asp:ListItem Value="20">20</asp:ListItem>
                                    <asp:ListItem Value="50">50</asp:ListItem>
                                    <asp:ListItem Value="100">100</asp:ListItem>
                                    <asp:ListItem Value="500">500</asp:ListItem>
                                </asp:DropDownList>
                                <asp:HiddenField ID="hdnTotalCount" runat="server" />
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <div id="viewTable">
                            <asp:GridView ID="grdTender" runat="server" CssClass="table table-striped table-bordered table-hover table-responsive"
                                AutoGenerateColumns="false" HeaderStyle-CssClass="GVHeader" DataKeyNames="TenderId"
                                EmptyDataText="No Record(s) Found...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="2%" ItemStyle-Width="2%">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex + 1%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="TenderNo" HeaderText="Tender No." />
                                    <asp:BoundField DataField="WorkDec" HeaderText="Tender Description" />
                                    <asp:BoundField DataField="WorkNo" HeaderText="Work No." />
                                    <asp:BoundField DataField="EstimatedCost" HeaderText="Estimated Cost" />
                                    <asp:BoundField DataField="EMD" HeaderText="EMD" />
                                    <asp:BoundField DataField="CostofBOQ" HeaderText="Cost of BOQ" />
                                </Columns>
                                <HeaderStyle Font-Bold="True" />
                                <PagerStyle CssClass="paging" />
                            </asp:GridView>
                            <asp:LinkButton ID="lnkFake" runat="server"></asp:LinkButton>
                            <cc1:ModalPopupExtender ID="popup" runat="server" DropShadow="false" PopupControlID="pnlPopup"
                                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
                            </cc1:ModalPopupExtender>
                        </div>
                        <div class="pull-right">
                            <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                                <%--<uc1:pagingnation id="uclPager" runat="server" />--%>
                                <%--<uc1:WebPagingnation ID="WebPagingnation1" runat="server" />--%>
                                <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                            </div>
                        </div>
                    </div>
                </div>
                <%-- </ContentTemplate>
                <Triggers><asp:PostBackTrigger ControlID="btnSubmit" /></Triggers>
                </asp:UpdatePanel>--%>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer" runat="server" />
    <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('TenderAdvertisement', 'glOther', 'Tender Advertisement', '', '');

        });
       
    </script>
    <style>
        .page-numbers
        {
            border: 1px solid #d4dfe3;
            color: #2283c5;
            display: block;
            float: left;
            font-size: 9pt;
            margin-right: 3px;
            padding: 4px;
            text-decoration: none;
            background-color: #fafafa;
        }
        
        .page-numbers.current
        {
            background-color: #2283c5;
            border: 1px solid #d4dfe3;
            color: white;
            font-weight: bold;
        }
        
        .page-numbers.next, .page-numbers.prev
        {
            border: 1px solid #d4dfe3;
            font-size: 10pt;
        }
        body
        {
            margin: 0px;
        }
        #modalPage
        {
            display: none;
            position: absolute;
            width: 100%;
            height: 100%;
            top: 0px;
            left: 0px;
        }
        .modalBackground
        {
            filter: Alpha(Opacity=40);
            -moz-opacity: 0.4;
            opacity: 0.4;
            width: 100%;
            height: 100%;
            background-color: #999999;
            position: absolute;
            z-index: 500;
            top: 0px;
            left: 0px;
        }
        .modalContainer
        {
            position: absolute;
            width: 300px;
            left: 50%;
            top: 50%;
            z-index: 750;
        }
        .modal
        {
            background-color: white;
            border: solid 4px black;
            position: relative;
            top: -150px;
            left: -150px;
            z-index: 1000;
            width: 300px;
            height: 300px;
            padding: 0px;
        }
        .modalTop
        {
            width: 292px;
            background-color: #000099;
            padding: 4px;
            color: #ffffff;
            text-align: right;
        }
        .modalTop a, .modalTop a:visited
        {
            color: #ffffff;
        }
        .modalBody
        {
            padding: 10px;
        }
    </style>
</body>
</html>
