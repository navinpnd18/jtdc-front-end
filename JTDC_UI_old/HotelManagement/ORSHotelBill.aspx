<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="ORSHotelBill.aspx.cs" Inherits="HotelManagement_ORSHotelBill" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Booking Ref No.
                </label>
                <div class="col-md-3 col-sm-4">
                    <asp:TextBox runat="server" Text="" ID="txtBookingrefNo" CssClass="form-control" />
                </div>
                <div class="col-sm-2">
                    <asp:Button  ID="btnShow" OnClick="btnShow_Click" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                </div>
            </div>
        </div>
    </div>
    <div class="clearfix">
    </div>
    <table class="table table-bordered table-responsive">
        <tr>
            <td>Hotel Name</td>
            <td>:</td>
            <td colspan="4">
                    <asp:Label runat="server" ID="lblHotelName" ReadOnly="true" />
            </td>
        </tr>
        <tr>
            <td>Customer Name  
            </td>
            <td>:
            </td>
            <td>
                <asp:Label runat="server" ID="lblName" ReadOnly="true" />
            </td>
            <td>Room No
            </td>
            <td>:
            </td>
            <td>
                <asp:TextBox runat="server" ID="txtRoomNo" ReadOnly="false"  />
            </td>
            </tr>
        <tr>
            <td>Mobile No
            </td>
            <td>:
            </td>
            <td>

                <asp:Label runat="server" ID="lblMobileNo" ReadOnly="true"  />
            </td>
             <td>Email Id
            </td>
            <td>:
            </td>
            <td>
                <asp:Label runat="server" ID="lblEmailId" ReadOnly="true"  />
            </td>
            </tr>
            <tr>
                <td>Address
                </td>
                <td>:
                </td>
                <td colspan="4">
                    <asp:Label runat="server" ID="lblAdd" ReadOnly="true"  />
                </td>
            </tr>
       <%-- <tr>
            <td>Check-in Date
            </td>
            <td>:
            </td>
            <td>
                <div class="input-group">
                    <asp:Label ID="lblCheckInDate" runat="server" ReadOnly="true" CssClass="form-control"></asp:Label>
                </div>
            </td>
            <td>Check-out Date
            </td>
            <td>:
            </td>
            <td>
                <div class="input-group">
                    <asp:Label ID="lblCheckOutDate" runat="server" ReadOnly="true" CssClass="form-control"></asp:Label>
                </div>
            </td>
        </tr>--%>
        <tr>
            <td>Check in-Time 
            </td>
            <td>:
            </td>
            <td>
                <div class="input-group">
                    <asp:TextBox CssClass="form-control timePick" ID="txtCheckinTime" runat="server" TabIndex="18"></asp:TextBox>
                    <div class="input-group-addon">
                        <span class="glyphicon glyphicon-time"></span>
                    </div>
                </div>
                <span class="requireed">*</span>
            </td>
            <td>Check-out Time
            </td>
            <td>:
            </td>
            <td>
                <div class="input-group">
                    <asp:TextBox CssClass="form-control timePick" ID="txtCheckOutTime" runat="server" TabIndex="18"></asp:TextBox>
                    <div class="input-group-addon">
                        <span class="glyphicon glyphicon-time"></span>
                    </div>
                </div>
                <span class="requireed">*</span>
            </td>
        </tr>
        <tr>
            <td>MR No
            </td>
            <td>:
            </td>
            <td>
                <asp:Label runat="server" ID="lblMrNo" ReadOnly="true" CssClass="form-control" />
            </td>
            <td>Reg .ORS No
            </td>
            <td>:
            </td>
            <td>
                <asp:TextBox runat="server" ID="txtORSNo" ReadOnly="false" CssClass="form-control" />
            </td>
        </tr>
    </table>
    <div class="form-group">
        <div class="col-sm-12 col-lg-offset-3 col-md-offset-4 col-sm-offset-4" style="padding-top: 10px;">
            <asp:Button ID="btnGetInvoice" OnClientClick="return Validation();"   CssClass="btn btn-success btn-sm" runat="server" Text="Get Invoice" OnClick="btnGetInvoice_Click" />
            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
        </div>
        <asp:HiddenField runat="server" ID="hfPropertyId" Value="0" />
    </div>
    <script>
        $(document).ready(function () {
            $('.timePick').timepicker({
                minuteStep: 1,
                showSeconds: false,
                showMeridian: true
            }).next().on(ace.click_event, function () {
                $(this).prev().focus();
            });
        });
            <%--$('#<%=btnShow.ClientID%>').click(function () {
                if ($('#<%=txtBookingrefNo.ClientID%>').val() != '') {
                    GetORSBillDetails();
                }
                else {
                    alert('Enter Booknig Ref No');
                    $('#<%=txtBookingrefNo.ClientID%>').focus();
                }
            });--%>
            function Validation()
            {
                if ('<%=miInvoice%>' == '0') {
                    if ($('#<%=txtRoomNo.ClientID%>').val() == '') {
                        alert('Enter Room no');
                        $(this).focus();
                        return false;
                    }
                    else if ($('#<%=txtORSNo.ClientID%>').val() == '') {
                        alert('Enter Reg ORS No.');
                        $(this).focus();
                        return false;
                    }
                    return true;
                }
            }

        function GetORSBillDetails() {
            let loPostedData = '';
            let lsBookingRefNo = $('#<%=txtBookingrefNo.ClientID%>').val().trim();
            loPostedData = JSON.stringify({ 'fsBookingRefNo': lsBookingRefNo });
            $.ajax({
                type: "POST",
                url: '<%=ResolveUrl("ORSHotelBill.aspx/GetORSBillDetails")%>',
                dataType: "JSON",
                data: loPostedData,
                cache: false,
                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    if (response.d != null && response.d != 'undefined') {
                        let r = response.d["HotelBookInfo"];
                        $('#<%=lblName.ClientID%>').text(r.stBookingRefNo);
                        $('#<%=lblAdd.ClientID%>').text(r.stAddress);
                        $('#<%=lblMobileNo.ClientID%>').text(r.stMobileNo);
                        <%-- $('<%=lblName.ClientID%>').text(r.stBookingRefNo);
                        $('<%=lblName.ClientID%>').text(r.stBookingRefNo);
                        $('<%=lblName.ClientID%>').text(r.stBookingRefNo);
                        $('<%=lblName.ClientID%>').text(r.stBookingRefNo);
                        $('<%=lblName.ClientID%>').text(r.stBookingRefNo);
                        $('<%=lblName.ClientID%>').text(r.stBookingRefNo);
                        $('<%=lblName.ClientID%>').text(r.stBookingRefNo);--%>
                    }
                    else {
                    }
                },
                beforeSend: function (response) {
                    setLoading(true);
                },
                complete: function (response) {
                    setLoading(false);
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    setLoading(false);
                }
            });
        }
    </script>
</asp:Content>


