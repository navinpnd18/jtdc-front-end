<%@ page title="" language="C#" autoeventwireup="true" inherits="Tender_BidderPages, App_Web_bidderpages.aspx.c92b18c4" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
                <div class="row"> 
                <div class="pull-right postion-btn">
                <div class="dropdown pull-left">
                <a href="javascript:void();" class="btn btn-info btn-sm dropdown-toggle big-font" id="dropdownMenu1" data-toggle="dropdown" aria-haspopup="true" aria-expanded="true"> Setting <span class="caret"></span></a>
                <ul class="dropdown-menu" aria-labelledby="dropdownMenu1">
                	<li><a href="BidderProfile.aspx" title="View Profile">View Profile</a></li>
    				<li><a href="ChangePassword.aspx" title="Change Password">Change Password</a></li>
                </ul>
                </div>
                <a href="javascript:void();" class="btn btn-danger btn-sm pull-left mrgn-lft-5 marginb-10 big-font"><i class="fa fa-power-off"></i></a>
                <div class="clearfix"></div>
                      </div>
                    <div class="clearfix"></div>  
                    <div class="col-sm-6">
                   
                        <div class="tender-box">
                            <h4 class="bg-gray pd-5 margnbot0 text-center">
                                Tenders</h4>
                            <table class="table table-striped ">
                                <tr>
                                    <th>
                                        <a href="RequestBidderView.aspx">New/Unapplied Tenders</a>
                                    </th>
                                    <th style="border-left: solid #ddd 1px;">
                                        In progress/Applied Tenders
                                    </th>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DataList ID="dtlTender" runat="server" DataKeyField="TenderId">
                                            <ItemTemplate>
                                                <div style="width: 100%; overflow-y: scroll">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <a href="BidTender.aspx?Tid=<%# Eval("TenderId")%>&TName=<%#Eval("TenderNo") %>">
                                                                    <%# Eval("WorkNo")%></a>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </ItemTemplate>
                                        </asp:DataList>
                                    </td>
                                    <td style="padding: 0; border-left: solid #ddd 1px;">
                                        <ul class="list-group inner-list">
                                            <li class="list-group-item"><a href="viewTenderDocument.aspx">Tender Document</a></li>
                                            <li class="list-group-item"><a href="uploadBidDocument.aspx">Bid Document</a></li>
                                            <li class="list-group-item" style="border-bottom: 0;"><a href="uploadMandatoryDocu.aspx">
                                                Mandatory Document</a></li>
                                        </ul>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div class="col-sm-6">
                        <div class="tender-box" style="min-height: 210px;">
                            <h4 class="bg-gray pd-5 margnbot0 bordr-ltgray text-center">
                                Tender Status</h4>
                            <ul class="list-group inner-list">
                                <li class="list-group-item"><a href="openBidder.aspx">Opened</a> </li>
                                <li class="list-group-item"><a href="awardBidder.aspx">Awarded</a></li>
                                <li class="list-group-item"><a href="disqualifyBidder.aspx">Disqualified</a></li>
                            </ul>
                        </div>
                    </div>
                    <div class="clearfix"></div>
                </div>
                <div class="row">
                    <div class="col-sm-6">
                        <div class="tender-box">
                            <h4 class="bg-gray pd-5 margnbot0 bordr-ltgray text-center">
                                Document Library</h4>
                            <ul class="list-group inner-list">
                                <li class="list-group-item"><a href="DocumentLibrary.aspx">Add</a></li>
                                <li class="list-group-item"><a href="ViewDocumentLibrary.aspx">View</a></li>
                            </ul>
                        </div>
                        <!--<table class="table table-striped table-bordered table-hover table-responsive">
              <tr>
                <td>&nbsp;</td>
                <td><a href="RequestBidderView.aspx">1. Unapplied Request</a></td>
              </tr>
              <tr>
                <td>&nbsp;</td>
                <td><a href="viewRequestedBidderView.aspx">2. Unapplied View</a></td>
              </tr>
              <tr>
                <td>&nbsp;</td>
                <td><a href="viewTenderDocument.aspx">3. Inprogress Tender Document</a></td>
              </tr>
              <tr>
                <td>&nbsp;</td>
                <td><a href="uploadBidDocument.aspx">4. Inprogress Bid Document</a></td>
              </tr>
              <tr>
                <td>&nbsp;</td>
                <td><a href="uploadMandatoryDocu.aspx">5. Inprogress Mandatory Document</a></td>
              </tr>
              <tr>
                <td>&nbsp;</td>
                <td><a href="openBidder.aspx">6. Opened Bidder</a></td>
              </tr>
              <tr>
                <td>&nbsp;</td>
                <td><a href="awardBidder.aspx">7. Award Bidder</a></td>
              </tr>
              <tr>
                <td>&nbsp;</td>
                <td><a href="disqualifyBidder.aspx">8. Disqualified Bidder</a></td>
              </tr>
              <tr>
                <td>&nbsp;</td>
                <td><a href="BOQCreate.aspx">9. Upload BOQ</a></td>
              </tr>
              <tr>
                <td>&nbsp;</td>
                <td><a href="ViewBOQCreate.aspx">10. Upload BOQ View</a></td>
              </tr>
            </table>-->
                    </div>
                    <div class="col-sm-6">
                        <div class="tender-box">
                            <h4 class="bg-gray pd-5 margnbot0 bordr-ltgray text-center">
                                Upload BoQ</h4>
                            <ul class="list-group inner-list">
                                <li class="list-group-item"><a href="BOQCreate.aspx">Add</a></li>
                                <li class="list-group-item"><a href="ViewBOQCreate.aspx">View</a></li>
                            </ul>
                        </div>
                        <!--<table class="table table-striped table-bordered table-hover table-responsive">
              <tr>
                <td><a href="RequestBidderView.aspx">1. Unapplied Request</a></td>
              </tr>
              <tr>
                <td><a href="viewRequestedBidderView.aspx">2. Unapplied View</a></td>
              </tr>
              <tr>
                <td><a href="viewTenderDocument.aspx">3. Inprogress Tender Document</a></td>
              </tr>
              <tr>
                <td><a href="uploadBidDocument.aspx">4. Inprogress Bid Document</a></td>
              </tr>
              <tr>
                <td><a href="uploadMandatoryDocu.aspx">5. Inprogress Mandatory Document</a></td>
              </tr>
              <tr>
                <td><a href="openBidder.aspx">6. Opened Bidder</a></td>
              </tr>
              <tr>
                <td><a href="awardBidder.aspx">7. Award Bidder</a></td>
              </tr>
              <tr>
                <td><a href="disqualifyBidder.aspx">8. Disqualified Bidder</a></td>
              </tr>
              <tr>
                <td><a href="BOQCreate.aspx">9. Upload BOQ</a></td>
              </tr>
              <tr>
                <td><a href="ViewBOQCreate.aspx">10. Upload BOQ View</a></td>
              </tr>
            </table>-->
                    </div>
                </div>
                <!--<div id="viewTable">
            <table class="table table-striped table-bordered table-hover table-responsive">
              <tr>
                <td><a href="RequestBidderView.aspx">1. Unapplied Request</a></td>
              </tr>
              <tr>
                <td><a href="viewRequestedBidderView.aspx">2. Unapplied View</a></td>
              </tr>
              <tr>
                <td><a href="viewTenderDocument.aspx">3. Inprogress Tender Document</a></td>
              </tr>
              <tr>
                <td><a href="uploadBidDocument.aspx">4. Inprogress Bid Document</a></td>
              </tr>
              <tr>
                <td><a href="uploadMandatoryDocu.aspx">5. Inprogress Mandatory Document</a></td>
              </tr>
              <tr>
                <td><a href="openBidder.aspx">6. Opened Bidder</a></td>
              </tr>
              <tr>
                <td><a href="awardBidder.aspx">7. Award Bidder</a></td>
              </tr>
              <tr>
                <td><a href="disqualifyBidder.aspx">8. Disqualified Bidder</a></td>
              </tr>
              <tr>
                <td><a href="BOQCreate.aspx">9. Upload BOQ</a></td>
              </tr>
              <tr>
                <td><a href="ViewBOQCreate.aspx">10. Upload BOQ View</a></td>
              </tr>
            </table>
          </div>-->
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer" runat="server" />
    <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('BidderPages', 'glOther', 'Bidder Profile', '', '');
        });
   
    </script>
</body>
</html>
