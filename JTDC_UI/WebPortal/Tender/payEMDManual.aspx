<%@ page language="C#" autoeventwireup="true" inherits="Tender_Default, App_Web_payemdmanual.aspx.c92b18c4" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="table-responsive">
                  <div class="bg-white pd-10">
                        <div class="form-horizontal">
                            <h4>
                                EDM Manual Payment</h4>
                            <div class="addTable">
                                <div class="form-group">
                                    <label class="col-sm-2 " for="txtMobileNo">
                                        Enter New EMD</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server" TabIndex="2" MaxLength="100"></asp:TextBox>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="ddlHeadOffice">
                                        Paid Amount</label>
                                    <div class="col-sm-3">
                                       
                                        <asp:TextBox ID="TextBox6" CssClass="form-control" runat="server" TabIndex="2" MaxLength="100"></asp:TextBox>
                                        <span class="requirred">*</span>
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-2" for="ddlHeadOffice">
                                        Mode of Pay</label>
                                    <div class="col-sm-3">
                                       
                                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" TabIndex="14">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">Manual</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requirred">*</span>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="ddlHeadOffice">
                                        Receipt No.</label>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="TextBox7" CssClass="form-control" runat="server" TabIndex="2" MaxLength="100"></asp:TextBox>
                                        <span class="requirred">*</span>
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-2" for="txtEmailId">
                                        Receipt Date</label>
                                    <div class="col-sm-3">
                                  
                                        <div class="input-group" style="width: 100%">
                                            <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        </div>
                                        <span class="requirred">*</span>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="txtAddress">
                                        Bank Name</label>
                                    <div class="col-sm-3">
                                       
                                        <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control" TabIndex="14">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">SBI</asp:ListItem>
                                            <asp:ListItem Value="1">PNB</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requirred">*</span>
                                        <%--  <asp:TextBox class="form-control" ID="TextBox2" Text="Ranchi" runat="server" TextMode="MultiLine" Height="30px"
                                                TabIndex="12"></asp:TextBox>
                                                <span class="requireed">*</span>
                                              <div class="chrtr_lmt">
                                        <small>Maximum Characters
                                            <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                                              <asp:HiddenField ID="hdnRemainChar" runat="server" />--%>
                                    </div>
                                </div>
                                <div class="form-group">
                                    <label class="col-sm-2" for="dropDownDistrict">
                                        Remarks</label>
                                    <div class="col-sm-3">
                                      
                                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control" MaxLength="500"
                                            onkeyup="return textedit(txtAddress);" Rows="3" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                         <div class="chrtr_lmt"> <small> (Maximum&nbsp;
                  <asp:Label ID="lblchar" runat="server" Text="500" ForeColor="Red"></asp:Label>
                  &nbsp; characters allowed) </small> </div>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="dropDownDistrict">
                                    </label>
                                    <div class="col-sm-3">
                                    </div>
                                </div>
                                <div class="form-group">
                                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                        <asp:Button ID="Button1" runat="server" CssClass="btn btn-success btn-sm" TabIndex="16"
                                            Text="Submit" />
                                        <asp:Button ID="btnReset" runat="server" CssClass="btn btn-danger btn-sm" TabIndex="17"
                                            Text="Reset" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer" runat="server" />
    <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('RegistrationBidder', 'glOther', 'EDM Manual Payment', '', '');
        });
        $('.date-picker').datepicker({
            autoclose: true,
            todayHighlight: true
        });
    </script>
</body>
</html>
