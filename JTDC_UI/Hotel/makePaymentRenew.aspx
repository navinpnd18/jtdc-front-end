<%@ Page Language="C#" AutoEventWireup="true" CodeFile="makePaymentRenew.aspx.cs" Inherits="Hotel_makePaymentRenew" %>

<%@ Register Src="../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
<meta charset="utf-8">
<meta http-equiv="X-UA-Compatible" content="IE=edge">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
<link href="../css/datepicker.min.css"  type="text/css" rel="stylesheet"/>
<link href="../css/custom.css" rel="stylesheet" type="text/css" />
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
<form id="form1" runat="server">
  <ucheader:header ID="header" runat="server" />
  <!--/header end-->
  <div id="main-slider-in"> <img src="../images/hotelbooking-banner.jpg" alt="" width="100%" class="slider-img"/> </div>
  <div class="clearfix"></div>
  <div class="inner-content pdnone">
    <div class="pd-35">
      <div class="container">
        <ucnavigation:navigation ID="navigation" runat="server" />
        <!--/Navigation end--> 
        <a href="javascript:void();" onClick="goBack();" class="knowmore-lnk morelnk-default screenReader" title="Previous"><i class="fa fa-angle-left"></i></a>
        <div class="text-center hdr-bg marginb-25">
          <h2><span id="pageTitleid"></span></h2>
        </div>
        <div class="row">
          <div class="col-sm-12" >
          <div class="addTable bg-white pd-15">
              <table border="0" cellspacing="0" cellpadding="0" >
                 
                  <tr>
                    <td width="150">Payment Amount</td>
                    <td>:</td>
                    <td width="250">
                        <asp:Label ID="TextBox3" CssClass="form-control" runat="server" Text="10000"></asp:Label>
                       </td>
                  <td width="30"></td>
                    <td width="150">Payment Date</td>
                    <td>:</td>
                    <td width="250">
                        <div class="input-group" style="width:100%;">
                          <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> </div> </td>
                  </tr>
                  
                  <tr>
                    </tr>
                  <tr>
                    <td>Remarks</td>
                    <td>:</td>
                    <td><asp:TextBox ID="TextBox10" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed"> *</span>
                      (Maximum&nbsp;
                      <asp:Label ID="Label1" runat="server" Text="500" ForeColor="Red"></asp:Label>
                      &nbsp; characters allowed) </td>
                  </tr>
                  <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td><asp:Button ID="Submit" cssClass="btn btn-success btn-sm" runat="server" Text="Pay" />
                    
                      <asp:Button ID="Cancel" cssClass="btn btn-danger btn-sm" runat="server" Text="Cancel" />                   </td>
                  </tr>
                </table>
            </div>

          </div>
        </div>
      </div>
    </div>
  </div>
  <ucfooter:footer ID="footer" runat="server" />
</form>
</body>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('makePayment', 'glOther', ' Make Payment', '', '');
    });

</script>
</html>