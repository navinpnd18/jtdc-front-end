<%@ page language="C#" autoeventwireup="true" inherits="Tender_BidTender" CodeFile="BidTender.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
    <%--<script src="../../js/custom.js" type="text/javascript"></script>--%>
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
                <div class="text-centerhdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <asp:UpdatePanel ID="UpdatePanel1"   EnablePartialRendering="true" runat="server">
                    <ContentTemplate>
                        <div>
                            <asp:HyperLink ID="hypTend" runat="server" CssClass="btn-warning">Tender Document</asp:HyperLink>
                            <asp:HyperLink ID="hypBid" runat="server" CssClass="btn-warning">Bid Document</asp:HyperLink>
                            <asp:HyperLink ID="hypMand" runat="server" CssClass="btn-warning">Mandatory Document</asp:HyperLink>
                            <%-- <a href='viewTenderDocument.aspx?TId=<%=Request.QueryString["TId"]%>&TTName=<%=Request.QueryString["TTName"]%>'
                                class="btn-warning">Tender Document</a>&nbsp; <a href="#" class="btn-warning">Bid Document</a>&nbsp;
                            <a href='uploadMandatoryDocu.aspx?TId=<%=Request.QueryString["TId"]%>&TTName=<%=Request.QueryString["TTName"]%>'
                                class="btn-warning">Mandatory Document</a>&nbsp;--%>
                        </div>
                        <div class="searchTable">
                            <div class="form-horizontal">
                                <div class="form-group">
                                    <label class="col-sm-2">
                                        Tender No.</label>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddlTenderNo" runat="server" AutoPostBack="true" CssClass="form-control"
                                            TabIndex="5" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requirred">*</span>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1">
                                        Work No.</label>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddlWork" runat="server" CssClass="form-control" TabIndex="5">
                                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                                            <asp:ListItem Value="1">1</asp:ListItem>
                                            <asp:ListItem Value="2" Selected="True">2</asp:ListItem>
                                            <asp:ListItem Value="3">3</asp:ListItem>
                                            <asp:ListItem Value="4">4</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requirred">*</span>
                                    </div>
                                    <div class="col-sm-1">
                                        <%--<asp:Button ID="btnShow" runat="server" Text="Show"
            CssClass="btn btn-success btn-sm" OnClick="btnShow_Click" />--%>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="Div3" class="viewtable">
                            <h5 class="sml_hdng">
                                Bid Document</h5>
                            <asp:HiddenField ID="hdnBidId" runat="server" Value="0" />
                            <asp:GridView ID="grdDocs" class="table table-bordered table-responsive" runat="server"
                                AutoGenerateColumns="false" EmptyDataText="No Record Found!" DataKeyNames="UploadDocId,BidId"
                                OnRowDataBound="grdDocs_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl #" HeaderStyle-Width="40px" ItemStyle-Width="40px">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="FilesName" HeaderText="Document Name" />
                                    <asp:BoundField DataField="UploadFile" HeaderText="File Name" ControlStyle-CssClass="form-control" />
                                    <asp:TemplateField HeaderStyle-Width="70px" ItemStyle-Width="550px">
                                        <ItemTemplate>
                                            <%-- <asp:LinkButton ID="lnkUpload" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                                OnClick="lnkUpload_Click">Upload File</asp:LinkButton>--%>
                                            <a href="#" class="btn btn-xs bigger btn-primary viewDetail1" id="anchUpload" data-profileid='<%#String.Format("{0}",Eval("UploadFile"))%>'>
                                                Upload File</a> <a class="btn btn-xs bigger btn-primary" id="anchFillDownLoad" runat="server"
                                                    target="_blank" href="#" title="View Document">Filled Download</a>
                                            <%-- <asp:LinkButton ID="lnkFilledDownload" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                                OnClick="lnkFilledDownload_Click">Filled Download</asp:LinkButton>--%>
                                            <%--<asp:LinkButton ID="lnkDownloadBlank" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                                OnClick="lnkDownloadBlank_Click">Download Blank</asp:LinkButton>--%>
                                            <a class="btn btn-xs bigger btn-primary" runat="server" id="anchView" target="_blank"
                                                title="View Document">Download Blank</a>
                                            <asp:HiddenField ID="hiddnUploadDocId" Value='<%# Eval("UploadDocId") %>' runat="server" />
                                            <asp:HiddenField ID="hiddnUploadFile" Value='<%# Eval("UploadFile") %>' runat="server" />
                                            <asp:HiddenField ID="hiddnAttachMntNm" Value='<%# Eval("AttachMntNm") %>' runat="server" />
                                            <%--Bidder's Uploaded BOQ Document--%>
                                            <asp:HiddenField ID="hiddnBOQDocu" Value='<%# Eval("vchUploadFile") %>' runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                              <asp:HiddenField ID="hiddnBidId" Value="0" runat="server" />
                            <asp:HiddenField ID="hidnTenderId" Value="0" runat="server" />
                            <asp:HiddenField ID="hiddnintBidderId" Value="0" runat="server" />
                            <asp:HiddenField ID="hiddnintRequestId" Value="0" runat="server" />
                            <asp:HiddenField ID="hiddnEMD" Value="0" runat="server" />
                            <asp:HiddenField ID="hiddnBOQ" Value="0" runat="server" />
                            <asp:HiddenField ID="hiddnTenderNo" Value="0" runat="server" />
                             <asp:HiddenField ID="hiddnGenDocuSts" Value="0" runat="server" />
                        </div>
                        <div class="addTable">
                            <div class="form-horizontal">
                                <h5 class="sml_hdng">
                                    Payment Details</h5>
                                <div id="Div2">
                                    <table class="table table-striped table-bordered table-hover table-responsive">
                                        <thead>
                                            <tr>
                                                <th width="2%">
                                                    Sl#
                                                </th>
                                                <th width="20%">
                                                    &nbsp;
                                                </th>
                                                <th width="150" class="noPrint">
                                                    &nbsp;
                                                </th>
                                                <th class="noPrint">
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
                                                    EDM Amount
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEMDAMt" onchange="makeDecimal(this.id,2)" runat="server" CssClass="form-control"></asp:TextBox>
                                                </td>
                                                <td class="noPrint">
                                                    <%--<a href="paymentEMD.aspx" title="Request" style="color: #FF0000">Pay Now </a>--%>
                                                    <asp:Button ID="btnPayEMD" CssClass="btn btn-success btn-sm" runat="server" Text="Pay"
                                                        TabIndex="16" OnClick="btnPayEMD_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    2
                                                </td>
                                                <td>
                                                    BOQ Amount
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtBOQAmt" onchange="makeDecimal(this.id,2)" runat="server" CssClass="form-control"></asp:TextBox>
                                                </td>
                                                <td class="noPrint">
                                                    <asp:Button ID="btnPayBOQ" CssClass="btn btn-success btn-sm" runat="server" Text="Pay"
                                                        TabIndex="16" OnClick="btnPayBOQ_Click" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <%--<asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel"
                                            TabIndex="17" onclick="btnReset_Click" />--%>
                                <%--    <h5 class="sml_hdng">
                                    Generic Document
                                </h5>
                                --%>
                                <asp:GridView ID="grdGenDocu" class="table table-bordered table-responsive" runat="server"
                                    AutoGenerateColumns="false" EmptyDataText="" DataKeyNames="intGenDocuId" OnRowDataBound="grdGenDocu_RowDataBound"
                                    OnRowDeleting="grdGenDocu_RowDeleting">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl #" HeaderStyle-Width="40px" ItemStyle-Width="40px">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                            <HeaderStyle Width="40px" />
                                            <ItemStyle Width="40px" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="vchGenUploadFile" HeaderText="Document Name" ControlStyle-CssClass="form-control">
                                            <ControlStyle CssClass="form-control" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderStyle-Width="70px" ItemStyle-Width="550px">
                                            <ItemTemplate>
                                                <a class="btn btn-xs bigger btn-primary" id="anchGenDownLoad" runat="server" target="_blank"
                                                    href="#" title="View Document">Download</a>
                                                <asp:LinkButton ID="lnkGenDettach" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                                    OnClientClick="return confirm('Are you sure you want to dettach ?')" CommandArgument='<%#Eval("intGenDocuId") %>'
                                                    CommandName="Delete">Dettach</asp:LinkButton>
                                                <asp:HiddenField ID="hiddnintGenDocuId" Value='<%# Eval("intGenDocuId") %>' runat="server" />
                                                <asp:HiddenField ID="hidnGenFilenm" Value='<%# Eval("vchGenUploadFile") %>' runat="server" />
                                                <asp:HiddenField ID="hiddnvchGenTitle" Value='<%# Eval("vchGenTitle") %>' runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="70px" />
                                            <ItemStyle Width="550px" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <label class="col-sm-2" style="font-size: 14px; font-weight: bold;">
                                    Generic Document
                                </label>
                             
                                    <a class="btn btn-xs bigger btn-primary GenDocuu" href ="#" id="anchGenDocu" runat="server"
                                        title="Upload generic Document">Upload</a>
                                       
                            
                                <div class="form-group">
                                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" 
                                           OnClientClick="return confirm('Are you sure you want to Submit Form ?')" Text="Submit Tender Form" onclick="btnSubmit_Click" />
                                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                            OnClick="btnReset_Click" />
                                    </div>
                                </div>
                                </div>
                                </div>
                    </ContentTemplate>
                    <Triggers>
                    </Triggers>
                </asp:UpdatePanel>
                <%--<div class="addTable">
                            <div class="form-horizontal">
                              
                                <h4 class="sml_hdng">
                                    Upload Document</h4>
                                <div class="table-responsive">
                                    <table class="table table-striped table-bordered table-hover">
                                        <thead>
                                            <tr>
                                                <th width="30%">
                                                    Title
                                                </th>
                                                <th width="30%">
                                                    Upload Document
                                                </th>
                                                <th width="10%" class="noPrint">
                                                    &nbsp;
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="txtFileName" CssClass="form-control" runat="server"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:FileUpload ID="FupFile" CssClass="form-control" runat="server" />
                                                </td>
                                                <td class="noPrint">
                                                    <asp:LinkButton ID="lbtnAddMore" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                                        OnClick="lbtnAddMore_Click"><i class="fa fa-plus"></i></asp:LinkButton>
                                                    <%--<a class="btn btn-xs bigger btn-primary" href="#"><i class="fa fa-plus"></i></a>--%>
                <%--  </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <br />--%>
                <%--  <div class="form-group">
                                    <div class="col-sm-12 text-center" style="padding-top: 10px;">--%>
                <%-- <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Draft"
                                            TabIndex="16" OnClick="btnSubmit_Click" />
                                        <asp:Button ID="btnFinish" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                            TabIndex="16" OnClick="btnFinish_Click" />
                                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel"
                                            TabIndex="17" OnClick="btnReset_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>--%>
            </div>
        </div>
        <ucfooter:footer ID="footer" runat="server" />
        <!--/Footer end-->
    </div>
    </form>
    <script type="text/javascript" language="javascript">

        $('document').ready(function () {

            loadNavigation('UploadBOQDocument', 'glOther', 'Upload BOQ Document', '', '');
        });

        $("#btnFinish").click(function (e) {
            if (!BlankTextBox('ddlTenderNo', 'Tender No.')) {
                $("#ddlTenderNo").focus()
                return false;
            }
            if (!BlankTextBox('ddlWork', 'Work No.')) {
                $("#ddlWork").focus()
                return false;
            }
            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        });

        //----------------------Open Biddocument Upload Pop Up----------------------------

        var location_detl_hdr1 = 'Upload BOQ Document';
        var location_detl_body_cnt1 = 'BOQDocuUpload.aspx';
        var frm_hit1 = 150;
        var location_detl_ftr1 = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
        $('.viewDetail1').click(function () {
            var thisId = $(this).attr('data-ProfileID');
            openPageModal(location_detl_hdr1, location_detl_body_cnt1 + "?PId=" + thisId + "&TenderId=" + $("#hidnTenderId").val() + "&BidderId=" + $("#hiddnintBidderId").val() + "&RequestId=" + $("#hiddnintRequestId").val() + "&BOQDocuId=" + $(this).parent().find('input:hidden[name$="hiddnUploadDocId"]').val(), location_detl_ftr1, frm_hit1);
        });


        $("#btnPayEMD").click(function (e) {
            if (!BlankTextBox('txtEMDAMt', 'EMD')) {
                $("#txtEMDAMt").focus()
                return false;
            }
            if (!confirm('Are you sure you want to Pay?')) {
                return false;
            }
            else {
                return true;
            }
        });
        $("#btnPayBOQ").click(function (e) {
            if (!BlankTextBox('txtBOQAmt', 'BOQ Amount')) {
                $("#txtBOQAmt").focus()
                return false;
            }
            if (!confirm('Are you sure you want to Pay?')) {
                return false;
            }
            else {
                return true;
            }
        });

        //-------------------- Open Generic Document Upload Popup------------------------------------------

          Sys.Application.add_load(function () {
        
            var location_detl_hdr1 = 'Upload Generic Document';
            var location_detl_body_cnt1 = 'GenDocuUpload.aspx';
            var frm_hit1 = 150;
            var location_detl_ftr1 = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.GenDocuu').click(function () {

                openPageModal(location_detl_hdr1, location_detl_body_cnt1 + "?TenderId=" + $("#hidnTenderId").val() + "&RequestId=" + $("#hiddnintRequestId").val(), location_detl_ftr1, frm_hit1);
            });

       
    });
    </script>
</body>
</html>
