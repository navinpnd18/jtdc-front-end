<%@ page title="" language="C#" autoeventwireup="true" inherits="Tender_viewRequestedBidderView" CodeFile="viewRequestedBidderView.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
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
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
<form id="form1" runat="server">
  <ucheader:header ID="header1" runat="server" />
  <!--/header end-->
  <div id="main-slider-in"> <img src="../images/inner-banner.jpg" alt="" width="100%" class="slider-img"/> </div>
  <div class="clearfix"></div>
  <div class="inner-content pdnone">
  <ucnavigation:navigation ID="navigation1" runat="server" />
    <div class="bg-ltgary pd-35">
      <div class="container tourpkg-container alter-colm">
        
        <!--/Navigation end-->
        <div class="text-center hdr-bg">
          <h2><span id="pageTitleid"></span></h2>
        </div>
       <div class="addTable">
        <div class="form-horizontal">
           
            <div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Tender Name</th>                     
                    <th>Work No</th>
                    <th>Estimated Cost</th>
                    <th>EMD</th>
                    <th>Cost of BOQ</th>
                     <th>Status</th>
                     <th>Requested Date</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>JTDC</td>
                    <td>0251111101/1</td>
                    <td>23000</td>
                    <td>2300</td>
                    <td>3000</td>
                    <td>Received</td>
                    <td>05/12/2015</td>
                  </tr>
                   <tr>
                    <td>2</td>
                    <td>JTDC</td>
                    <td>0251111101/2</td>
                    <td>17000</td>
                    <td>1800</td>
                    <td>3050</td>
                    <td>Received</td>
                    <td>05/12/2015</td>
                  </tr>
                   <tr>
                    <td>3</td>
                    <td>JTDC</td>
                    <td>0251111101/4</td>
                    <td>23000</td>
                    <td>2500</td>
                    <td>3500</td>
                    <td>Received</td>
                    <td>06/12/2015</td>
                  </tr>
                </tbody>
              </table>
            </div>
			

            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>
            


        <div class="modal fade" id="myModaltakeAction" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" >
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H5">Request Details</h4>
      </div>
      <div class="modal-body">
        <div class="addTable">    
                <table border="0" cellspacing="0" cellpadding="0" >               
                  <tr>
                    <td width="10%">Date</td>
                    <td width="1%">:</td>
                    <td><div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div></td>                    
                    </tr>
                   <tr>
                    <td width="10%" valign="top">Description</td>
                    <td valign="top">:</td>
                    <td width="20%"><asp:TextBox class="form-control" ID="TextBox12"  runat="server" TextMode="MultiLine" Height="30px"
                                                TabIndex="12"></asp:TextBox>
                                                <span class="requireed">*</span>
                                              <div class="chrtr_lmt">
                                        <small>Maximum Characters
                                            <input size="3" value="400" name="text_num" readonly class="remaining" /></small></div></td>                   
                  </tr>                                      
                     <tr>
                    <td width="20%" valign="top" colspan="3">
                        <div class="form-group">
                                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                        TabIndex="16" />
                                       
                                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server"
                                        Text="Reset" TabIndex="17"  />
                                </div>
                            </div>
                         </td>
                  </tr>                             
                      </table>        
        </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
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
        loadNavigation('RequestBidder', 'glOther', 'Request Bidder', '', '');
    });
    </script>
</body>
</html>
