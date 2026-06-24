<%@ page title="" language="C#" autoeventwireup="true" inherits="Tender_uploadMandatoryDocu" CodeFile="uploadMandatoryDocu.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
            <%--  <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>--%>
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
                <div>
                    <asp:HyperLink ID="hypTend" runat="server" CssClass="btn-warning">Tender Document</asp:HyperLink>
                     <asp:HyperLink ID="hypBid" runat="server" CssClass="btn-warning">Bid Document</asp:HyperLink>
                      <asp:HyperLink ID="hypMand" runat="server" CssClass="btn-warning">Mandatory Document</asp:HyperLink>
                   <%-- <a href='viewTenderDocument.aspx?TId=<%=Request.QueryString["TId"]%>&TTName=<%=Request.QueryString["TTName"]%>'
                        class="btn-warning">Tender Document</a>&nbsp; <a href='BidTender.aspx?TId=<%=Request.QueryString["TId"]%>&TTName=<%=Request.QueryString["TTName"]%>'
                            class="btn-warning">Bid Document</a>&nbsp; <a href="#" class="btn-warning">Mandatory
                                Document</a>&nbsp;--%>
                </div>
                <div class="searchTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2 col-md-1 col-lg-1 control-label noside-padding">
                                Tender No.</label>
                            <div class="col-sm-3">
                                <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" TabIndex="5"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requirred">*</span>
                            </div>
                            <label class="col-sm-2 col-md-2 col-lg-1 control-label col-sm-offset-1 text-right">
                                Work No.</label>
                            <div class="col-sm-3">
                                <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control" TabIndex="5">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requirred">*</span>
                            </div>
                            <div class="col-sm-1 text-right">
                                <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                    OnClick="btnShow_Click" />
                            </div>
                        </div>
                    </div>
                </div>
                <%--<div class="text-right">
                    <a href="#">All</a> Results 1 - 7 Of 7</div>--%>
                <div id="viewTable">
                    <asp:GridView ID="grdDocuments" runat="server" AutoGenerateColumns="false" DataKeyNames="DocId,MandatoryDocId"
                        EmptyDataText="No Record(s) Found" CssClass="table table-striped table-bordered table-hover table-responsive"
                        OnRowDataBound="grdDocuments_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl #">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Title" HeaderText="Documents" />
                            <asp:BoundField DataField="DocName" HeaderText="File Name" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <%--<asp:LinkButton ID="lnkUpload" runat="server"  >Click here to Upload</asp:LinkButton>--%>
                                    <%--<asp:HyperLink ID="hypUpload" runat="server">Click here to Upload</asp:HyperLink>--%>
                                    <a id="Anc" class="viewDetail1" runat="server" data-profileid='<%#String.Format("{0}",Eval("DocId"))%>'
                                        href="#" title="Request">Click here to upload </a>
                                    <asp:LinkButton ID="lnkDownLoad" runat="server" ForeColor="Red" OnClick="lnkDownLoad_Click">| Download</asp:LinkButton>
                                    <%--<a id="ancDwld" runat="server" target="_blank" title="Download Document">
                                                <%# Eval("DocName")%></a>--%>
                                    <%--<asp:Label ID="lblFile" runat="server" Text='<%# Eval("DocName") %>'></asp:Label>--%>
                                    <asp:LinkButton ID="lnkDetach" runat="server" ForeColor="Red" OnClick="lnkDetach_Click">| Detach</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <%--<table class="table table-striped table-bordered table-hover table-responsive">
                        <thead>
                            <tr>
                                <th width="10%">
                                    SL #
                                </th>
                                <th width="20%">
                                    &nbsp;Documents
                                </th>
                                <th width="20%">
                                    File Name
                                </th>
                                <th width="70" class="noPrint">
                                    &nbsp;
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    1
                                </td>
                                <td>
                                    PAN
                                </td>
                                <td>
                                    &nbsp;
                                </td>
                                <td class="noPrint">
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Upload" data-toggle="modal"
                                        data-target="#myModalDocuLibrary">Upload from library </a>&nbsp;|&nbsp;<a class="btn btn-xs bigger btn-primary"
                                            href="#" title="Request" data-toggle="modal" data-target="#myModaltakeAction">Click
                                            here to upload </a>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    2
                                </td>
                                <td>
                                    Experience
                                </td>
                                <td>
                                    &nbsp;
                                </td>
                                <td class="noPrint">
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Upload" data-toggle="modal"
                                        data-target="#myModalDocuLibrary">Upload from library </a>&nbsp;|&nbsp;<a class="btn btn-xs bigger btn-primary"
                                            href="#" title="Request" data-toggle="modal" data-target="#myModaltakeAction">Click
                                            here to upload </a>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    3
                                </td>
                                <td>
                                    DL
                                </td>
                                <td>
                                    DL_DOC
                                </td>
                                <td class="noPrint">
                                    File Uploaded&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;
                                    |&nbsp;<a class="btn btn-xs bigger btn-primary" href="#" title="Edit" data-toggle="modal">Edit</a>
                                    |&nbsp;<a class="btn btn-xs bigger btn-primary" href="#" title="Download" data-toggle="modal"><i
                                        class="fa fa-download"></i></a>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;
                                </td>
                                <td>
                                    &nbsp;
                                </td>
                                <td>
                                    &nbsp;
                                </td>
                                <td class="noPrint">
                                    &nbsp;
                                </td>
                            </tr>
                        </tbody>
                    </table>--%>
                </div>
                <%--<div class="pull-right">
                    <ul class="pagination">
                        <li class="active"><a href="#">1</a> </li>
                        <li><a href="#">2</a> </li>
                        <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
                    </ul>
                </div>--%>
            </div>
            <%-- </ContentTemplate>
            </asp:UpdatePanel>--%>
        </div>
    </div>
    <ucfooter:footer ID="footer" runat="server" />
    <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        //        $('document').ready(function () {
        //           
        //            function openWindow() {
        //    window.open('UploadMandatoryDocs.aspx?TId=' + document.getElementById('<%= ddlWorkNo.ClientID %>').value + ', 'Title' ');
        //                                    }
        //        });

        $("#grdDocuments_lnkDetach").click(function (e) {
            if (!confirm('Are you sure you want to Detach?')) {
                return false;
            }
            else {
                return true;
            }
        });

    </script>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(pageLoad);
        function pageLoad() {
            var location_detl_hdr1 = 'Upload Mandatory Document';
            var location_detl_body_cnt1 = 'UploadMandatoryDocs.aspx';
            var frm_hit1 = 350;
            var location_detl_ftr1 = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail1').click(function () {
                var thisId = $(this).attr('data-ProfileID');
                openPageModal(location_detl_hdr1, location_detl_body_cnt1 + "?DId=" + thisId, location_detl_ftr1, frm_hit1);
            });
        }
        $(document).ready(function () {
            loadNavigation('uploadMandatoryDocu', 'glOther', 'Upload Mandatory Document', '', '');
            var location_detl_hdr1 = 'Upload Mandatory Document';
            var location_detl_body_cnt1 = 'UploadMandatoryDocs.aspx';
            var frm_hit1 = 350;
            var location_detl_ftr1 = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail1').click(function () {
                var thisId = $(this).attr('data-ProfileID');
                openPageModal(location_detl_hdr1, location_detl_body_cnt1 + "?DId=" + thisId, location_detl_ftr1, frm_hit1);
            });
        });
    </script>
</body>
</html>
