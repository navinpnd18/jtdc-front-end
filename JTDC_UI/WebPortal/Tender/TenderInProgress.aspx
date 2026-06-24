<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Tender_TenderInProgress" CodeFile="TenderInProgress.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    <script src="../js/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="../js/custom.js" type="text/javascript"></script>
    <script src="../js/bootstrap-datepicker.min.js" type="text/javascript"></script>

    <style type="text/css">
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
    </style>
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
                <%--<asp:UpdatePanel ID="up1" runat="server"><ContentTemplate>--%>
                <script type="text/javascript" language="javascript">
                    function validate() {
                        if (!BlankTextBox('txtDate', 'Date')) {
                            $("#txtDate").focus()
                            return false;
                        }
                        if (!BlankTextBox('txtdesc', 'Description')) {
                            $("#txtdesc").focus()
                            return false;
                        }
                    }
                </script>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="text-right">
                            <div style="float: right" id="divPagingShow" runat="server" class="noPrint">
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
                        </div>
                        <div id="viewTable">
                            <asp:GridView ID="grdTender" runat="server" CssClass="table table-striped table-bordered table-hover table-responsive"
                                AutoGenerateColumns="false" HeaderStyle-CssClass="GVHeader" DataKeyNames="TenderId"
                                OnRowDataBound="grdTender_RowDataBound">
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
                                    <asp:TemplateField HeaderText="Action" HeaderStyle-Width="7%" ItemStyle-Width="7%">
                                        <ItemTemplate>
                                            <asp:UpdatePanel runat="server" ID="Upd1">
                                                <ContentTemplate>
                                                    <%--<asp:HiddenField ID="hdnBidId" runat="server" Value='<%# Eval("BidId") %>' />--%>
                                                    <%--<asp:LinkButton ID="lbtnRequest" runat="server" OnClick="lbtnRequest_Click" ToolTip="Edit">Request</asp:LinkButton>--%>
                                                    <%--<asp:Label ID="lblRequest" runat="server" Text="Requested"></asp:Label>--%>
                                                      <asp:HiddenField ID="hdnBidStatus" runat="server" Value='<%# Eval("Status") %>' />
                                                      <asp:HiddenField ID="hdnPayStatus" runat="server" Value='<%# Eval("ConfirmStatus") %>' />
                                                     <asp:HyperLink ID="hypBid" runat="server">Bid Document</asp:HyperLink>
                                                       
                                            <asp:HiddenField ID="hiddnintBidderId" Value='<%# Eval("BidId") %>' runat="server" />
                                            <asp:HiddenField ID="hiddnintRequestId" Value='<%# Eval("RequestId") %>' runat="server" />
                                                     <%--<asp:HyperLink ID="hypPay" runat="server">Pay</asp:HyperLink>--%>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblBid" runat="server" Text="Document Submitted"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <%--<asp:TemplateField>
                                        <ItemTemplate>
                                           
                                             <asp:Label ID="lblPay" runat="server" Text="Paid"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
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
                <asp:Panel ID="pnlPopup" runat="server" CssClass="modalPopup" Style="display: none"
                    Width="850px" ScrollBars="Vertical">
                    <div class="modal-content">
                        <div class="modal-header">
                            <asp:LinkButton ID="LinkButton1" runat="server" class="close" OnClientClick="Javascript: window.opener.location.reload();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                            <h4 class="modal-title" id="H5">
                                Request Details</h4>
                        </div>
                        <div class="modal-body">
                            <div class="addTable">
                                <table border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td width="10%">
                                            Date
                                        </td>
                                        <td width="1%">
                                            :
                                        </td>
                                        <td>
                                            <div class="input-group" style="width: 100%">
                                                <asp:HiddenField ID="hdnTenderId" runat="server" />
                                                <asp:TextBox ID="txtDate" onkeypress="return false;" runat="server" CssClass="form-control date-picker"
                                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="10%" valign="top">
                                            Description
                                        </td>
                                        <td valign="top">
                                            :
                                        </td>
                                        <td width="20%">
                                            <asp:TextBox class="form-control" ID="txtdesc" runat="server" TextMode="MultiLine"
                                                Height="60px" TabIndex="12"></asp:TextBox>
                                            <span class="requireed">*</span>
                                            <div class="chrtr_lmt">
                                                <small>Maximum Characters
                                                    <asp:Label ID="lblDescription" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label></small></div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="20%" valign="top" colspan="3">
                                            <div class="form-group">
                                                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                                        OnClientClick="return validate();" TabIndex="16" OnClick="btnSubmit_Click" />
                                                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                                        OnClick="btnReset_Click" OnClientClick="return confirm('Are you sure want to Reset?');"
                                                        TabIndex="17" />
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnclose" runat="server" Text="Close" class="btn btn-danger btn-sm"
                                OnClientClick="Javascript:window.close(); window.opener.location.reload();" />
                        </div>
                    </div>
                </asp:Panel>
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
            loadNavigation('RequestBidder', 'glOther', 'Request Bidder', '', '');

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            var elem = $("#lblDescription");
            $("#txtdesc").limiter(400, elem);


        });
        function validate() {
            if (!BlankTextBox('txtDate', 'Date')) {
                $("#txtDate").focus()
                return false;
            }
            if (!BlankTextBox('txtdesc', 'Description')) {
                $("#txtdesc").focus()
                return false;
            }
        }
    </script>
    <style>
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
