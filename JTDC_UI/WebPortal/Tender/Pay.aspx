<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_Tender_Pay" CodeFile="Pay.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../includes/tenderheader.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <title>JTDC::Web Portal</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
    <link href="../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../css/contrast.css" />
    <script src="../js/custom.js" type="text/javascript"></script>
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
                <div class="text-center
            hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <asp:UpdatePanel ID="Up1" runat="server">
                   
                    <ContentTemplate>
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
                        <div class="addTable">
                            <div class="form-horizontal">
                                <h4 class="sml_hdng">
                                    Payment Details</h4>
                                <div id="Div2">
                                    <table class="table table-striped table-bordered table-hover table-responsive">
                                        <thead>
                                            <tr>
                                                <th width="10%">
                                                    Sl#
                                                </th>
                                                <th width="20%">&nbsp;
                                                    
                                                </th>
                                                <th width="150" class="noPrint">&nbsp;
                                                    
                                                </th>
                                                <th class="noPrint">&nbsp;
                                                    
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
                                                    <asp:TextBox ID="txtEMDAMt" onchange="makeDecimal(this.id,2)"  runat="server" CssClass="form-control"></asp:TextBox>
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
                                                    <asp:TextBox ID="txtBOQAmt" onchange="makeDecimal(this.id,2)"  runat="server" CssClass="form-control"></asp:TextBox>
                                                </td>
                                                <td class="noPrint">
                                                    <asp:Button ID="btnPayBOQ" CssClass="btn btn-success btn-sm" runat="server" Text="Pay"
                                                        TabIndex="16" OnClick="btnPayBOQ_Click" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <div class="form-group">
                                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel"
                                            TabIndex="17" onclick="btnReset_Click" />
                                    </div>
                                </div>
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
            loadNavigation('UploadBidDocument', 'glOther', 'Make Payment', '', '');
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
    </script>
</body>
</html>
