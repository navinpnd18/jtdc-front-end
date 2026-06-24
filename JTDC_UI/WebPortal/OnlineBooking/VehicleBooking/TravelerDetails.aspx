<%@ page title="" language="C#" autoeventwireup="true" inherits="OnlineBooking_TravelerDetails, App_Web_travelerdetails.aspx.811016e3" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
<meta charset="utf-8">
<meta http-equiv="X-UA-Compatible" content="IE=edge">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
<link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
<link href="../../css/custom.css" rel="stylesheet" type="text/css" />
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../../css/contrast.css" />
</head>
<body class="contentpage page-cont">
<form id="form2" runat="server">
  <ucheader:header ID="header1" runat="server" />
  <!--/header end-->
  <div id="main-slider-in"> <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img"/> </div>
  <div class="clearfix"></div>
  <div class="inner-content pdnone">
    <div class="bg-ltgary pd-35">
      <div class="container tourpkg-container">
        <ucnavigation:navigation ID="navigation1" runat="server" />
        <!--/Navigation end-->
        <div class="text-center hdr-bg">
          <h2><span id="pageTitleid"></span></h2>
        </div>
        <div class="marginb-15"></div>
        <div class="row">
          <div class="col-sm-12">
            <div class="text-danger pd-10">
              <p class="text-center"><em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall be 100 % of the Amount of the period of Booking."</em></p>
            </div>
          </div>
        </div>
        <div class="row">
          <div class="col-sm-12">
            <div id="crumbs">
              <ul>
                <li><a href="#" class="active" title="Preview Details"> <i class="fa fa-list-alt"></i> <span>Preview Details</span></a></li>
                <li><a href="#" title="Payment"> <i class="fa fa-money"></i> <span>Payment</span></a></li>
                <li><a href="#" title="Confirmation"> <i class="fa fa-check-circle-o"></i> <span>Confirmation</span></a></li>
             </ul>
            </div>
          </div>
        </div>
        <div class="marginb-15"></div>

        <div class="row" >
            <div class="col-md-12">
                    
                    <h3>Tourist Details</h3>
                    <div id="viewTable">
                        <table class="table table-striped table-bordered table-hover table-responsive">
                            <thead>
                                <tr>
                                    <th width="50">
                                        SL #
                                    </th>
                                    <th>
                                    </th>
                                    <th>
                                        Title
                                    </th>
                                    <th>
                                        Name
                                    </th>
                                    <th>
                                        Age
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td>
                                        1
                                    </td>
                                    <td>
                                        Tourist 1
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="DropDownList1" runat="server">
                                            <asp:ListItem Text="Mr."></asp:ListItem>
                                            <asp:ListItem Text="Mrs."></asp:ListItem>
                                            <asp:ListItem Text="Miss"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TextBox32" CssClass="form-control" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TextBox3" CssClass="form-control" Width="50px" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        2
                                    </td>
                                    <td>
                                        Tourist 2
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="DropDownList2" runat="server">
                                            <asp:ListItem Text="Mr."></asp:ListItem>
                                            <asp:ListItem Text="Mrs."></asp:ListItem>
                                            <asp:ListItem Text="Miss"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TextBox5" CssClass="form-control" Width="50px" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        3
                                    </td>
                                    <td>
                                        Tourist 3
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="DropDownList3" runat="server">
                                            <asp:ListItem Text="Mr."></asp:ListItem>
                                            <asp:ListItem Text="Mrs."></asp:ListItem>
                                            <asp:ListItem Text="Miss"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TextBox6" CssClass="form-control" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TextBox7" CssClass="form-control" Width="50px" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
               <div class="text-center">
         
          <asp:Button ID="Button2" runat="server" Text="Make Payment &raquo;" PostBackUrl="~/OnlineBooking/printreceipt.aspx" CssClass="btn btn-info btn-sm"></asp:Button>
        </div>
            </div>
        </div>

      </div>
    </div>
  </div>
  <ucfooter:footer ID="footer1" runat="server" />
</form>
</body>
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
<script src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('HotelBook', 'glOther', 'Hotel Booking', '', '');
    });

</script>
</html>

