<%@ Page Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="CheckAvailability.aspx.cs" Inherits="CheckAvailability" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Check Availability"
    </script>
     <style type="text/css">
        
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Hotel Name</label>
                        <div class="col-md-3 col-sm-4">
                            <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control" TabIndex="5"
                                AutoPostBack="True" OnSelectedIndexChanged="ddlHotelName_SelectedIndexChanged">
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <div class="col-md-3 col-sm-4">
                            <div id="divTaxCongfig" runat="server">
                                <asp:LinkButton ID="lnkbtnConfigTax" runat="server" PostBackUrl="~/TaxesRevenue/entryConfigTaxValue.aspx?linkm=G5&linkn=36&btn=52&tab=70"
                                    Text="Config Tax for the hotel"></asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Check In Date</label>
                        <div class="col-md-3 col-sm-4">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtChkIn" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <label class="col-lg-2 col-sm-2">
                            Check Out Date</label>
                        <div class="col-md-3 col-sm-4">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtChkOut" runat="server" CssClass="form-control date-picker-1" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                OnClick="btnShow_Click" OnClientClick="return validate();" />
                        </div>
                    </div>
                </div>
            </div>
            <div id="viewTable">
                <asp:GridView ID="grdCheckAvailability" runat="server" AutoGenerateColumns="False"
                    CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                    class="table table-bordered table-responsive" DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader"
                    OnRowDataBound="grdCheckAvailability_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="55px" />
                            <ItemStyle Width="55px" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText=" Room Type" DataField="RoomConfig"></asp:BoundField>
                        <asp:BoundField HeaderText="No. of Rooms" DataField="TotalRooms"></asp:BoundField>
                        <asp:BoundField HeaderText="No. of Rooms Available" DataField="AvailableRooms"></asp:BoundField>
                        <asp:BoundField HeaderText="Price Per Day" DataField="PricePerDay"></asp:BoundField>
                        <asp:BoundField HeaderText="Extra Person Rate" DataField="ExtraPersonRate"></asp:BoundField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Book</HeaderTemplate>
                            <ItemTemplate>
                                <div id="divBook" runat="server">
                                    <a class="viewDetail" href="addHotelBooking.aspx?PId=<%# DataBinder.Eval(Container.DataItem,"PropertyID") %>&RId=<%# DataBinder.Eval(Container.DataItem,"RoomConfigID") %>&CheckInDate=<%=txtChkIn.Text%>&CheckOutDate=<%=txtChkOut.Text%>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>">
                                        Book Now</a>
                                </div>
                                <asp:Label ID="lblRooms" runat="server"></asp:Label>
                                <asp:HiddenField ID="hdnAvailableRooms" runat="server" Value='<%#Eval("AvailableRooms")%>' />
                            </ItemTemplate>
                            <HeaderStyle Width="75px" />
                            <ItemStyle Width="75px" />
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                            No Records Found.
                        </div>
                    </EmptyDataTemplate>
                    <HeaderStyle Font-Bold="True" />
                    <PagerStyle CssClass="paging" />
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpProperty"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
        var date = new Date();
        var todate = new Date();
        var todate1 = new Date();
        var date2 = new Date();
        todate.setDate(date.getDate() + 180);
        todate1.setDate(date.getDate() + 181);
        date2.setDate(date.getDate() + 1);
        $(document).ready(function () {
            $('.date-picker').datepicker({
                startDate: date,
                endDate: todate,
                autoclose: true,
                todayHighlight: true
            });
            $('.date-picker-1').datepicker({
                startDate: date2,
                endDate: todate1,
                autoclose: true
            });
        });
        Sys.Application.add_load(function () {
            $('.date-picker').datepicker({
                startDate: date,
                endDate: todate,
                autoclose: true,
                todayHighlight: true
            });
            $('.date-picker-1').datepicker({
                startDate: date2,
                endDate: todate1,
                autoclose: true
            });
            //            $("#mainContent_txtChkIn").datepicker({
            //                dateFormat: "dd-M-yy",
            //                startDate: date,
            //                endDate: todate,
            //                autoclose: true,
            //                todayHighlight: true
            //            });
            //            $('#mainContent_txtChkOut').datepicker({
            //                dateFormat: "dd-M-yy",
            //                startDate: date2,
            //                endDate: todate,
            //                autoclose: true,
            //                todayHighlight: true
            //            });
            //            $("#mainContent_txtChkIn").change(function () {
            //                date2 = $('#mainContent_txtChkIn').datepicker('getDate');
            //                date2.setDate(date2.getDate() + 1);
            //                $('#mainContent_txtChkOut').focus();
            //            });
        });
        function validate() {
            if (!ValidateDropdown('mainContent_ddlHotelName', 'Hotel Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkIn', 'Check In Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkOut', 'Check Out Date')) {
                return false;
            };
            if (!CompareDateRange('mainContent_txtChkIn', 'mainContent_txtChkOut', 'Check In Date', 'Check Out Date')) {
                return false;
            };
            if ($('#mainContent_txtChkIn').val() == $('#mainContent_txtChkOut').val()) {
                alert('Check In Date & Check Out Date should not be same.');
                return false;
            };
        }
    </script>
</asp:Content>
