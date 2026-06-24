<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="BankCancelBooking" CodeFile="BankCancelBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "Cancel Booking";
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive" runat="server" id="div1">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                        Name</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                        Bank Name</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlBank" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                        Branch Name</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtBrnch" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                        IFSC Code</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtIFSC" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                 <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                       Account No.</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtAccnt" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                        Cancel Remarks</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
            </div>
            
        </div>
        <div class="form-group">
            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                <asp:Button ID="btnCancel" CssClass="btn btn-success btn-sm" runat="server" Text="Cancel Booking" onclick="btnCancel_Click"/>
                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" onclick="btnReset_Click"
                    TabIndex="14" />
                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                <asp:HiddenField ID="hdnType" runat="server" Value="0" />
            </div>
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
         Sys.Application.add_load(function () {
        $("#mainContent_btnCancel").click(function (e) {
            if (!BlankTextBox('mainContent_txtName', 'Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtName')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlBank', 'Bank')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtBrnch', 'Branch Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtBrnch')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtIFSC', 'IFSC Code')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtIFSC')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtAccnt', 'Account No')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtAccnt')) {
                return false;
            };
         });
    });
    </script>
</asp:Content>
