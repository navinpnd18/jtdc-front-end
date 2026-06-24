<%@ page title="" language="C#" autoeventwireup="true" inherits="Tender_uploadBidDocument" CodeFile="uploadBidDocument.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
                <asp:UpdatePanel ID="Up1" runat="server">
                    <ContentTemplate>
                        <div class="searchTable">
                            <div class="form-horizontal">
                                <div class="form-group">
                                    <label class="col-sm-2 col-md-1 col-lg-1 control-label noside-padding">
                                        Tender No.</label>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddlTenderNo" runat="server" AutoPostBack="true" CssClass="form-control"
                                            TabIndex="5" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requirred">*</span>
                                    </div>
                                    <label class="col-sm-2 col-md-2 col-lg-1 control-label col-sm-offset-1 text-right">
                                        Work No.</label>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddlWork" runat="server" CssClass="form-control" TabIndex="5">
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
                        <div class="addTable">
                            <div class="form-horizontal">
                                <h4 class="sml_hdng">
                                    Bid/BOQ Documents</h4>
                                <div id="viewTable">
                                    <asp:GridView ID="grdDocs" class="table table-bordered table-responsive" runat="server" 
                                        AutoGenerateColumns="false" EmptyDataText="No Record Found!" DataKeyNames="UploadDocId">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="40px" ItemStyle-Width="40px">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                                <HeaderStyle Width="40px"></HeaderStyle>
                                                <ItemStyle Width="40px"></ItemStyle>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="AttachMntNm" HeaderText="Document" />
                                            <asp:BoundField DataField="UploadFile" HeaderText="BOQ File" />
                                            <asp:TemplateField HeaderText="Download" HeaderStyle-Width="40px" ItemStyle-Width="40px">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbtnDownload" runat="server" OnClick="lbtnDownload_Click">Download</asp:LinkButton>
                                                </ItemTemplate>
                                                <HeaderStyle Width="40px"></HeaderStyle>
                                                <ItemStyle Width="40px"></ItemStyle>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <%--<table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="40">SL #</th>
                    <th >&nbsp;Documents</th>                     
                    <th>File Name</th>                     
                    <th width="100" class="noPrint">Download</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>BOQ Financial</td>
                    <td>BOQdocu.xls</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request"><i class="fa fa-download"></i> </a> </td>
                  </tr>
                  <tr>
                    <td>2</td>
                    <td>BOQ Technical</td>
                    <td>BOQdocu1.xls</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request"><i class="fa fa-download"></i> </a></td>
                  </tr>
                   <tr>
                    <td>3</td>
                    <td>Bid Document</td>
                    <td>Costbid.xls</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request"><i class="fa fa-download"></i>  </a></td>
                  </tr>
                </tbody>
              </table>--%>
                                </div>
                              <%--  <h4 class="sml_hdng">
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
                                                    <asp:TextBox ID="TextBox11" CssClass="form-control" runat="server"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:FileUpload ID="FileUpload5" CssClass="form-control" runat="server" />
                                                </td>
                                                <td class="noPrint">
                                                    <a class="btn btn-xs bigger btn-primary" href="#"><i class="fa fa-plus"></i></a>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <br />
                                <div id="Div3">
                                    <table class="table table-striped table-bordered table-hover table-responsive">
                                        <thead>
                                            <tr>
                                                <th width="10%">
                                                    SL #
                                                </th>
                                                <th width="20%">
                                                    &nbsp;Uploaded Documents
                                                </th>
                                                <th width="20%">
                                                    File Name
                                                </th>
                                                <th width="20%">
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
                                                    Docu1
                                                </td>
                                                <td>
                                                    docu1.pdf
                                                </td>
                                                <td>
                                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Request"><i class="fa fa-download">
                                                    </i></a>&nbsp;|&nbsp; <a class="btn btn-xs bigger btn-primary" href="#" title="Request">
                                                        Detach</a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    2
                                                </td>
                                                <td>
                                                    Docu2
                                                </td>
                                                <td>
                                                    docu2.pdf
                                                </td>
                                                <td>
                                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Request"><i class="fa fa-download">
                                                    </i></a>&nbsp;|&nbsp; <a class="btn btn-xs bigger btn-primary" href="#" title="Request">
                                                        Detach</a>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <h4 class="sml_hdng">
                                    Payment Details</h4>
                                <div id="Div2">
                                    <table class="table table-striped table-bordered table-hover table-responsive">
                                        <thead>
                                            <tr>
                                                <th width="10%">
                                                    SL #
                                                </th>
                                                <th width="20%">
                                                    &nbsp;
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
                                                    EDM Details
                                                </td>
                                                <td class="noPrint">
                                                    <a href="paymentEMD.aspx" title="Request" style="color: #FF0000">Pay Now </a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    2
                                                </td>
                                                <td>
                                                    BOQ Details
                                                </td>
                                                <td class="noPrint">
                                                    <a href="#" style="color: #FF0000" title="Request">Pay Now </a>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <div class="form-group">
                                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit Tender Form"
                                            TabIndex="16" />
                                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                            TabIndex="17" />
                                    </div>
                                </div>--%>
                            </div>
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
            loadNavigation('UploadBidDocument', 'glOther', 'Upload Bid Document', '', '');
        });
    </script>
</body>
</html>
