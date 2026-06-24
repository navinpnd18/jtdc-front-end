<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="viewTenderDocument.aspx.cs"
    Inherits="Tender_viewTenderDocument" %>

<%@ Register Src="../includes/tenderheader.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<%--<%@ Register Src="../includes/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>--%>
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
              <%--  <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>--%>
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
                  <div>  <asp:HyperLink ID="hypTend" runat="server" CssClass="btn-warning">Tender Document</asp:HyperLink>
                     <asp:HyperLink ID="hypBid" runat="server" CssClass="btn-warning">Bid Document</asp:HyperLink>
                      <asp:HyperLink ID="hypMand" runat="server" CssClass="btn-warning">Mandatory Document</asp:HyperLink>
                       <%-- <a href="#" class="btn-warning" >Tender Document</a>&nbsp;
                         <a href="BidTender.aspx?Tid='+<%=Request.QueryString["TId"] %>+'&TName='+<%=Request.QueryString["TTName"] %>+'" class="btn-warning" >Bid Document</a>&nbsp;
                          <a href="uploadMandatoryDocu.aspx?Tid='+<%=Request.QueryString["TId"] %>+'&TName='+<%=Request.QueryString["TTName"] %>+'" class="btn-warning" >Mandatory Document</a>&nbsp;--%>
                    </div>
                <div class="searchTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2 col-md-1 col-lg-1 control-label noside-padding">Tender No.</label>
                            <div class="col-sm-3">
                                <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" TabIndex="5"
                                    Enabled="true" AutoPostBack="true" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                                    <%--<asp:ListItem Value="0">-Select-</asp:ListItem>
                           <asp:ListItem Value="1" Selected="True">JTDC2323432</asp:ListItem>
                              <asp:ListItem Value="2">JTDC34534534</asp:ListItem>
                              <asp:ListItem Value="3">JTDC23423424</asp:ListItem>
                               <asp:ListItem Value="4">JTDC4564564</asp:ListItem>    --%>
                                </asp:DropDownList>
                                <span class="requirred">*</span>
                            </div>
                        </div>
                        <div style="text-align: right" id="divPagingShow" runat="server" class="marginb-10">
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
                    </div>
                </div>
                <%--<div style="text-align: right" id="divPagingShow" runat="server">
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
                </div>--%>
                <div style="float: left"></div>
                <div id="viewTable" class="table-responsive">
                   <span class="h4"> Tender Notification</span>
                    <asp:GridView ID="grdTndrDoc" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        EmptyDataText="No Record(s) Found" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" Width="100%" DataKeyNames="UploadDocId" >
                        <Columns>
                           
                            <asp:TemplateField HeaderText="Sl #" ItemStyle-Width="40px">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Document Name" DataField="AttachMntNm" />
                            <asp:BoundField HeaderText="File Name" DataField="UploadFile" />
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                ItemStyle-CssClass="noprint">
                                <HeaderTemplate>
                                    Action
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDownload" runat="server" OnClick="lnkDownLoad_Click" CommandName="download" CommandArgument='<%# Eval("UploadFile") %>'>Download</asp:LinkButton>
                                </ItemTemplate>
                                <%--<ItemTemplate>
                                    <a class="btn btn-xs bigger btn-primary" href="../TenderProcess/AddTndrDoc.aspx?TNID=<%# DataBinder.Eval(Container.DataItem,"UploadDocId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=176"
                                        title="View Detail"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                        </i></a>
                                </ItemTemplate>--%>
                                <FooterStyle CssClass="noPrint"></FooterStyle>
                                <HeaderStyle CssClass="noPrint"></HeaderStyle>
                                <ItemStyle CssClass="noprint"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle Font-Bold="True" />
                        <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="4" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
                     <span class="h4">Tender Document</span>
                    <asp:GridView ID="grdTendDocs" runat="server" AutoGenerateColumns="False" CellPadding="0" EmptyDataText="No Record(s) Found"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" Width="100%" DataKeyNames="UploadDocId">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl #" ItemStyle-Width="40px">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Document Name" DataField="AttachMntNm" />
                            <asp:BoundField HeaderText="File Name" DataField="UploadFile" />
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                ItemStyle-CssClass="noprint">
                                <HeaderTemplate>
                                    Action
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDownload1" runat="server" OnClick="lnkDownLoad1_Click" CommandName="download" CommandArgument='<%# Eval("UploadFile") %>'>Download</asp:LinkButton>
                                </ItemTemplate>
                                <FooterStyle CssClass="noPrint"></FooterStyle>
                                <HeaderStyle CssClass="noPrint"></HeaderStyle>
                                <ItemStyle CssClass="noprint"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle Font-Bold="True" />
                        <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="4" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
                </div>
                <%--<div style="float: right;" class="noPrint" id="divPaging" runat="server">
                    <%--<uc1:Pagingnation ID="uclPager" runat="server" />
                    <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                </div>--%>
               <%-- </ContentTemplate>
                </asp:UpdatePanel>--%>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer" runat="server" />
    <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('ViewTenderDocument', 'glOther', 'Bidders Portal', 'View Tender Document', '');
        });

    </script>
</body>
</html>
