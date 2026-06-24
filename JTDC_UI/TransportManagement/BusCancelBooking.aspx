<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="BusCancelBooking" CodeFile="BusCancelBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
  <script type="text/javascript" language="javascript">
    MasterTitle = "Cancel Booking";
  </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="searchTable">
              <table border="0" cellspacing="0" cellpadding="0">
                <tbody>
                 
                <tr>
                    <td width="150">Ticket No/Acknowledgement No</td>
                    <td>:</td>
                    <td width="250">
                          <asp:TextBox ID="txtTickt" runat="server" CssClass="form-control" />
                      <span class="requireed"> *</span>
         
                       </td>
                       
                  </tr>
                  
              </tbody></table>
            </div>
            <h4 class="margint-35">Booking Details</h4>
  <div class="addTable marginb-25">
    <div class="form-horizontal">
    <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="txtEmailId"> Ticket No/Acknowledgement No</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblTicketNo" runat="server" Font-Bold="true"></asp:Label>
        </div>
        <label class="col-lg-1 col-sm-2 col-sm-offset-1" for="ddlAgentName"> Cancellation Policy</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <h5><a class="viewDetail" href="#" title="View Policy">View Policy</a></h5>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="txtEmailId"> Location From</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-1 col-sm-2 col-sm-offset-1" for="ddlAgentName"> Location To</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblTo" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="txtEmailId"> Bus Name</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblBusNm" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="txtEmailId"> Date Of Journey</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblDateJourny" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="txtEmailId"> Departure Time</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="txtDeparture" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Arrival Time</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="txtArrival" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="ddlAgentName"> Seat Nos</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblNoOfPerson" runat="server" Text=" "></asp:Label>
        </div>
        
      </div>
      
    </div>
  </div>

  <h4>Bill Details</h4>
  <div class="addTable marginb-25">
    <div class="form-horizontal">
  <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="ddlAgentName"> Tot.Bill Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblTotBillAmt" runat="server" Text=" "></asp:Label>
        </div>
      </div>

               <div class="form-group">
                    <label class="col-lg-1 col-sm-2" for="ddlAgentName">VAT (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>) </label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                       <asp:Label ID="lblServiceTax" runat="server"></asp:Label>
                    </div>
                   
               </div>
               <div class="form-group">
                    <label class="col-lg-1 col-sm-2" for="ddlAgentName">Deducted Amt. (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>) </label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:Label ID="lblDeductedAmt" runat="server"></asp:Label>
                    </div>
                   
               </div>
               <div class="form-group">
                    <label class="col-lg-1 col-sm-2" for="ddlAgentName">Refund Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>) </label>
                    <div class="col-lg-2 col-sm-3">
                        <span class="colon">:</span>
                        <asp:Label ID="lblRefundAmt" runat="server" ></asp:Label>
                    </div>
                   
               </div>

 </div> </div>
    <div class="form-group">
      <div class="col-sm-12 text-center" style="padding-top: 10px;">
        <asp:Button ID="btnCancel" CssClass="btn btn-success btn-sm" runat="server" Text="Cancel Booking" onclick="btnCancel_Click"/>
        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" TabIndex="14" />
        <asp:HiddenField ID="hdnId" runat="server" Value="0"/>
        <asp:HiddenField ID="hdnType" runat="server" Value="0"/>
        <asp:HiddenField ID="hdnVisitorMob" runat="server" Value="0"/>
        <asp:HiddenField ID="hdnVisitorEmail" runat="server" Value="0"/>
      </div>
    </div>
 
  <script type="text/javascript" language="javascript">

      function OpenPopupNew1(SId) {
          try {
              $('.close').removeAttr("disabled");
              try { MaintainScroll(); } catch (e) { }
              var location_detl_hdr = 'Money Receipt';
              var location_detl_body_cnt = 'BusCancelInvoice.aspx?SId=' + SId + '';
              var frm_hit = 250;
              var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
              openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
          } catch (e) {

          }
      }
   
    Sys.Application.add_load(function () {
        $('.viewDetail').click(function () {
            var location_detl_hdr = 'View Cancelation Policy';
            var location_detl_body_cnt = 'CancelationPolicy.aspx';
            var frm_hit = 250;
            var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
            openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
        });
        $('#mainContent_btnCancel').click(function () {
            if (!confirm('Are you sure you want to Cancel the booking?')) {
                return false;
            }
            else {
                return true;
            }
        });
    });
   
 </script>
</asp:Content>
