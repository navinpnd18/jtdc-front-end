<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AfilsnHotel.aspx.cs" Inherits="Hotel_AfilsnHotel" %>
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
<link href="../css/navigation.css" rel="stylesheet" type="text/css" />
<link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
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
    <div class="bg-ltgary pd-35">
      <div class="container alter-colm">
        <ucnavigation:navigation ID="navigation" runat="server" />
        <!--/Navigation end--> 
        <a href="javascript:void();" onclick="goBack();" class="knowmore-lnk morelnk-default screenReader" title="Previous"><i class="fa fa-angle-left"></i></a>
        <div class="text-center hdr-bg">
          <h2><span id="pageTitleid"></span></h2>
        </div>
        <a class="btn btn-success btn-sm pull-right trackStatus" href="#" title="Track your Status">Track your Status</a>  
        <a class="btn btn-success btn-sm pull-right renewalApplication" href="#" title="Renewal Application" style="margin-right:10px;">Renewal Application</a>
        <div class="clearfix marginb-10"></div>
<div class="accordion-box">
  <div class="panel-group" id="accordion">
  <div class="panel panel-default">
    <div class="panel-heading">
      <h4 class="panel-title">
        <a class="accordion-toggle" data-toggle="collapse" data-parent="#accordion" href="#collapseOne">
          <span class="glyphicon glyphicon-minus"></span>
          Note
        </a>
      </h4>
    </div>
    <div id="collapseOne" class="panel-collapse collapse in">
      <div class="panel-body">
        JTDC Tourism is one stop destination for Holiday. Wide range of Holiday Packages. Special efforts will be made to develop and upgrade tourism accommodation at important tourist centers in the State keeping in view the requirements and income levels of different categories of visiting tourist. Apart from the accommodation provided by the State Government agencies and organized private sector, a Home Stay Scheme on the pattern of Bed and Breakfast Scheme of Ministry of Tourism, Government of India would be launched in the State to encourage the local inhabitants to come forward and offer their additional accommodation having basic minimum standards, which would be categorized in Silver, Gold and Platinum categories as per the facilities offered.
      </div>
    </div>
  </div>
</div>
</div>


      <div class="clearfix"></div>
        <div class="bg-white pd-15">
          <div class="form-horizontal">
            <div class="form-group">
              <label class="col-sm-2"> Unit Name</label>
              <div class="col-sm-3">
                <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server" TabIndex="1"
                                                MaxLength="100"></asp:TextBox>
                <span class="requirred">*</span> </div>
                <label class="col-sm-2 col-sm-offset-1"> Contact Person</label>
              <div class="col-sm-3">
                <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server" TabIndex="2"
                                                MaxLength="100"></asp:TextBox>
                <span class="requirred">*</span> </div>
            </div>
            <div class="form-group">
              
              <label class="col-sm-2"> Mobile No</label>
              <div class="col-sm-3">
                <asp:TextBox ID="txtMobileNo" CssClass="form-control" runat="server" TabIndex="6"
                                                MaxLength="10"></asp:TextBox>
                <span class="requirred">*</span> </div>
                <label class="col-sm-2 col-sm-offset-1"> Landline Number</label>
              <div class="col-sm-1">
                <asp:TextBox ID="txtLandlineSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                                        TabIndex="7" MaxLength="6"> </asp:TextBox>
              </div>
              <div class="col-sm-2">
                <asp:TextBox class="form-control" ID="txtContactNo" runat="server" Placeholder="Number" TabIndex="8" MaxLength="20"> </asp:TextBox>
              </div>
            </div>
            <div class="form-group">
              <label class="col-sm-2"> Fax</label>
              <div class="col-sm-1">
                <asp:TextBox ID="txtFaxSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                                        TabIndex="9" MaxLength="6"> </asp:TextBox>
              </div>
              <div class="col-sm-2">
                <asp:TextBox ID="txtFaxNo" CssClass="form-control" runat="server" Placeholder="Number" TabIndex="10" MaxLength="20"></asp:TextBox>
              </div>
              <label class="col-sm-2 col-sm-offset-1"> Email Id</label>
              <div class="col-sm-3">
                <asp:TextBox ID="txtEmailId" CssClass="form-control" runat="server" TabIndex="11"
                                                MaxLength="50"></asp:TextBox>
                <span class="requirred">*</span> </div>
            </div>
            
            <div class="form-group">
              <label class="col-sm-2"> State</label>
              <div class="col-sm-3">
                <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" 
                                        TabIndex="13">
                  <asp:ListItem Value="0">--Select--</asp:ListItem>
                  <asp:ListItem Value="1">Jharkhand</asp:ListItem>
                </asp:DropDownList>
                <span class="requirred">*</span> </div>
              <label class="col-sm-2 col-sm-offset-1"> City</label>
              <div class="col-sm-3">
                <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control" TabIndex="14">
                  <asp:ListItem Value="0">--Select--</asp:ListItem>
                  <asp:ListItem Value="1">Ranchi</asp:ListItem>
                </asp:DropDownList>
                <span class="requirred">*</span> </div>
            </div>
            
            <div class="form-group">
              <label class="col-sm-2"> PIN</label>
              <div class="col-sm-3">
                <asp:TextBox class="form-control" ID="txtPIN" runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox>
                <span class="requirred">*</span> </div>

              <label class="col-sm-2 col-sm-offset-1"> Address</label>
              <div class="col-sm-3">
                <asp:TextBox class="form-control" ID="TextBox2" runat="server" TextMode="MultiLine" 
                                                TabIndex="12"></asp:TextBox>
                <span class="requirred">*</span>
                <div class="chrtr_lmt"> <small>Maximum <span class="text-danger">400</span> Characters</small></div>
                <asp:HiddenField ID="hdnRemainChar" runat="server" />
              </div>
            </div>
            <div class="form-group">
            <label class="col-sm-2">Upload Photo</label>
            </div>
            <div class="form-group">
             
              <div class="col-sm-5">
              <table class="table table-bordered">
                    <thead >
                      <tr>
                        <th  >Title</th>
                        <th >Upload File</th>
                        <th width="30"></th>
                        </tr>
                      </thead>
                    <tbody>
                      <tr>
                        <td><asp:TextBox ID="txtNomineeNm" runat="server"  class="form-control"></asp:TextBox></td>
                        <td><asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" /> 
                        <asp:Label ID="Label1" runat="server" Text="( Upload Only jpg, jpeg or png files )" ForeColor="Red"></asp:Label></td>
                        <td ><a class="btn btn-xs btn-success" href="#" title="Add More" id="ancAddMore" runat="server" 
                                                            onclick="document.getElementById('btnAddmore').click();"><i class="glyphicon glyphicon-plus"> </i></a>
                          <asp:Button ID="btnAddmore"  cssClass="btn btn-primary btn-sm" runat="server" Text="Add More" Style="display: none;"/></td>
                        </tr>
                      </tbody>
                  </table>
              </div>
             </div>
          </div>
        </div>
        <div class="form-horizontal">
          <div class="col-sm-12">
          <div class="pd-10"></div>
            <h4 class="sml_hdng"> Room Details</h4>
            <table class="table table-striped table-bordered table-hover">
              <thead>
                <tr>
                  <th>Room Type</th>
                  <th>No. of Rooms Available</th>
                  <th>Price Per Day</th>
                  <th>Extra Person Rate</th>
                  <th> Description </th>
                  <th class="noPrint"></th>
                </tr>
              </thead>
              <tbody>
                <tr>
                  <td><asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control" TabIndex="5">
                      <asp:ListItem Value="0">--Select--</asp:ListItem>
                      <asp:ListItem Value="1">AC Delux</asp:ListItem>
                    </asp:DropDownList></td>
                  <td><asp:TextBox ID="TextBox4" CssClass="form-control" runat="server" TabIndex="6"
                                                MaxLength="10"></asp:TextBox></td>
                  <td><asp:TextBox ID="TextBox8" CssClass="form-control" runat="server" ></asp:TextBox></td>
                  <td><asp:TextBox ID="TextBox5" CssClass="form-control" runat="server" ></asp:TextBox></td>
                 <%-- <td><asp:FileUpload ID="FileUpload3" runat="server" CssClass="form-control" />
                    <asp:Label ID="Label1" runat="server" Text="( Upload Only jpg, jpeg or png files )" ForeColor="Red"></asp:Label></td>--%>
                  <td><asp:TextBox ID="TextBox9" CssClass="form-control" runat="server" ></asp:TextBox></td>
                  <td class="noPrint"><a class="btn btn-xs bigger btn-primary" title="Add More"> <i class="fa fa-plus"></i> </a></td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
        <div class="form-group">
          <div class="col-sm-12" style="padding-top: 10px;">
            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                        TabIndex="16" />
            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server"
                                        Text="Reset" TabIndex="17"  />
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
        loadNavigation('AfilsnHotel', 'glOther', 'Apply for Hotel Affilation', '', '');
    });

    $('.collapse').on('shown.bs.collapse', function () {
        $(this).parent().find(".glyphicon-plus").removeClass("glyphicon-plus").addClass("glyphicon-minus");
    }).on('hidden.bs.collapse', function () {
        $(this).parent().find(".glyphicon-minus").removeClass("glyphicon-minus").addClass("glyphicon-plus");
    });

    $('.trackStatus').click(function () {
        var location_detl_hdr = 'Track your Status';
        var location_detl_body_cnt = 'HtlTrackSts.aspx';
        var frm_hit = 250;
        var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Cancel</button>';
        openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
    });

    $('.renewalApplication').click(function () {
        var location_detl_hdr = 'Renewal Application';
        var location_detl_body_cnt = 'HtlRenew.aspx';
        var frm_hit = 250;
        var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Cancel</button>';
        openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
    });
</script>
</html>
