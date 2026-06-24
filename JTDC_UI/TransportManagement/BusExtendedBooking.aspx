<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="BusExtendedBooking" CodeFile="BusExtendedBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

<script type="text/javascript" language="javascript">

    MasterTitle = "Extended Booking";
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<h4 class="margint-35">Booking Details</h4>
  <div class="addTable marginb-25">
    <div class="form-horizontal">
    <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="txtEmailId"> Ticket No/Acknowledgement No</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="txtTickt" runat="server" Font-Bold="true"></asp:Label>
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
        <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Total Fare</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblFare" runat="server" Text=" "></asp:Label>
        </div>
      </div>
       <div class="form-group">
        <label class="col-lg-1 col-sm-2" for="ddlAgentName"> Extended Date</label>
        <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>
          <div class="input-group">
                                <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
        </div> 
         <div id="divMsg" runat="server" class="col-lg-2 col-sm-3" style="font-weight:bold">
           <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label></div>
           <div class="col-lg-2 col-sm-3">
           <asp:Button ID="btnCheck" CssClass="btn btn-success btn-sm" runat="server" 
                                    Text="Check Availabilities" onclick="btnCheck_Click"/>
                                    </div>
      </div>
    </div>
  </div>
              <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnCancel" CssClass="btn btn-success btn-sm" runat="server" Text="Extend Booking" onclick="btnCancel_Click"/>
                            
                       <%-- <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" 
                            Text="Reset" TabIndex="14" />--%>
                        <asp:HiddenField ID="hdnId" runat="server" Value="0"/>
                        <asp:HiddenField ID="hdnType" runat="server" Value="0"/>
                        <asp:HiddenField ID="hdnBusId" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnSeatAvl" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnSS" runat="server" Value="0"/>
                        <asp:HiddenField ID="hdnVisitorMailId" runat="server" />
                        <asp:HiddenField ID="hdnVisitorMob" runat="server" />
                    </div>
                </div>
          
    


<script type="text/javascript" language="javascript">
    function OpenPopupNew1(SId) {
        try {
            $('.close').removeAttr("disabled");
            try { MaintainScroll(); } catch (e) { }
            var location_detl_hdr = 'Money Receipt';
            var location_detl_body_cnt = 'cancelinvoiceGenerate.aspx?SId=' + SId + '';
            var frm_hit = 250;
            var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
            openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
        } catch (e) {

        }
    }
    $("#mainContent_btnCheck").click(function (e) {
        if (!BlankTextBox('mainContent_txtIssueDate', 'Pickup Date')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('mainContent_txtIssueDate')) {
            return false;
        };
        if (!CheckLessDate('mainContent_txtIssueDate', 'Pickup Date')) {
            return false;
        };
   });
    $("#mainContent_btnCancel").click(function (e) {
        if (!BlankTextBox('mainContent_txtIssueDate', 'Pickup Date')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('mainContent_txtIssueDate')) {
            return false;
        };
        if (!CheckLessDate('mainContent_txtIssueDate', 'Pickup Date')) {
            return false;
        };
        
        if (!confirm('Are you sure you want to Extend the booking?')) {
            return false;
        }
        else {
            return true;
        }
    });
 </script>
</asp:Content>
