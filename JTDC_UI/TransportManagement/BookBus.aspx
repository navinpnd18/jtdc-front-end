<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="BookBus" CodeFile="BookBus.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
    MasterTitle = "Check Availabilty";
    

</script>
    
    <style type="text/css">
        /*Bus Seat CSS*/
        .seatbook-sec td
        {
            padding: 0 !important;
            border: none !important;
        }
        .viewseat-div
        {
            padding: 5px;
            display: none;
        }
        #mask
        {
            position: fixed;
            left: 0px;
            top: 0px;
            z-index: 4;
            opacity: 0.4;
            -ms-filter: "progid:DXImageTransform.Microsoft.Alpha(Opacity=40)"; /* first!*/
            filter: alpha(opacity=40); /* second!*/
            background-color: gray;
            display: none;
            width: 100%;
            height: 100%;
        }
        #holder
        {
            height: 220px;
            background-color: #F5F5F5;
        }
        .place
        {
            display: block;
            width: 73%;
            float: left;
            border-right: solid 1px #ECECEC;
            height: 220px;
            padding: 0;
            position: relative;
        }
        .place a
        {
            font-size: 0.6em;
        }
        .place li
        {
            list-style: none outside none;
            position: absolute;
            cursor: pointer;
            margin-left: -30px;
            margin-top: 20px;
        }
        
        .place .seat
        {
            background: url("../img/available_seat_img.png") no-repeat scroll 10px 14px transparent;
            height: 33px;
            width: 33px;
            display: block;
        }
        .place .selectedSeat
        {
            background-image: url("../img/booked_seat_img.png");
        }
        .place .selectingSeat
        {
            background-image: url("../img/selected_seat_img.png");
        }
        .place .row-3, .place .row-4
        {
            margin-top: 10px;
        }
        #seatDescription
        {
            padding: 10px 10px 10px 10px;
            margin-bottom: 0;
            background-color: #FFF;
            height: 60px;
        }
        #seatDescription li
        {
            list-style: none outside none;
            padding-left: 35px;
            height: 35px;
            margin-top: 5px;
            float: left;
        }
        .popUp label
        {
            width: 4em;
            float: left;
            text-align: right;
            margin-right: 0em;
            display: block;
        }
        .show-seatdtl
        {
            padding: 10px;
            float: right;
            width: 25%;
            background-color: #F5F5F5;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <%--<div class="col-sm-9">--%>
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2 control-label">
                    From</label>
                <div class="col-lg-2 col-sm-3">
                    <div class="input-group" style="width: 100%">
                        <asp:DropDownList ID="ddlFrom" runat="server" CssClass="form-control" TabIndex="13">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <%--<asp:ListItem Value="1">Jharkhand</asp:ListItem>--%>
                        </asp:DropDownList>
                    </div>
                </div>
                <label class="col-lg-1 col-sm-2 control-label">
                    To</label>
                <div class="col-lg-2 col-sm-3">
                    
                            <asp:DropDownList ID="ddlTo" runat="server" CssClass="form-control" TabIndex="13">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <%-- <asp:ListItem Value="1">Jharkhand</asp:ListItem>--%>
                            </asp:DropDownList>
                       
                </div>
            </div>
            <div class="form-group">
                <label class="col-lg-1 col-sm-2 control-label">
                    No of Seat</label>
                <div class="col-lg-2 col-sm-3">
                    
                        <asp:DropDownList ID="ddlNoOfSeat" runat="server" CssClass="form-control" TabIndex="13">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                            <asp:ListItem Value="6">6</asp:ListItem>
                            <asp:ListItem Value="7">7</asp:ListItem>
                            <asp:ListItem Value="8">8</asp:ListItem>
                            <asp:ListItem Value="9">9</asp:ListItem>
                            <asp:ListItem Value="10">10</asp:ListItem>
                        </asp:DropDownList>
                    
                </div>
                <label class="col-lg-1 col-sm-2 control-label">
                    Booking date</label>
                <div class="col-lg-2 col-sm-3">
                    <div class="input-group">
                        <asp:TextBox ID="txtBooking" Style="cursor: pointer" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </div>
                <div class="col-lg-1 col-sm-2">
                    <%--<a href="javascript:void();" class="btn btn-success check-btn">Check Availability</a>--%>
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Check Availability"
                        OnClick="btnSubmit_Click" />
                    <asp:HiddenField ID="hdnStreamStatus" runat="server" Value=0/>
                </div>
            </div>
            <div class="form-group">
                
            </div>
        </div>
    </div>
    <!--View Seat-->
    <div class="marginb-15">
    </div>
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="grdBus" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive table-striped white-bg"
            DataKeyNames="BusDtailsId,RouteNameId,RouteMapId" HeaderStyle-CssClass="GVHeader"
            OnRowDataBound="grdBus_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Bus Name" DataField="BusName"></asp:BoundField>
                <asp:TemplateField HeaderText="Depart - Arrive">
                    <ItemTemplate>
                        <asp:Label ID="lblDep" runat="server" Text='<%# Eval("StartDeparture") %>'></asp:Label>
                        -
                        <asp:Label ID="lblArv" runat="server" Text='<%# Eval("EndingArival") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Duration" DataField="TimeDuration"></asp:BoundField>
                <asp:BoundField HeaderText="Seats Available" DataField="SeatAvaible"></asp:BoundField>
                <asp:BoundField HeaderText="Fare" DataField="BusFare"></asp:BoundField>
                <asp:TemplateField HeaderText="Book Seat">
                    <ItemTemplate>
                        <table>
                            <tr>
                                <td>
                                    <asp:HiddenField ID="HiddenField1" runat="server" Value='<%# Eval("NoOfSeats") %>' />
                                    <asp:CheckBoxList ID="CheckBoxList1" runat="server" RepeatColumns="5" RepeatDirection="Horizontal">
                                    </asp:CheckBoxList>
                                    <asp:HiddenField ID="hdnBlockSeats" runat="server" Value='<%# Eval("BlockSeats") %>' />
                                    <asp:HiddenField ID="hdnDescp" runat="server" Value='<%# Eval("Descp") %>' />
                                    <asp:HiddenField ID="hdnBusFare" runat="server" Value='<%# Eval("BusFare") %>' />
                                    <asp:HiddenField ID="hdnBusNm" runat="server" Value='<%# Eval("BusName") %>' />
                                    <asp:HiddenField ID="hdnBusDtlId" runat="server" Value='<%# Eval("BusDtailsId") %>' />
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <%--<a id="Edit"class="btn btn-xs bigger btn-primary" href="BusBookSeat.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"BusDtailsId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>">
                                               <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                                    <asp:Button ID="btnBook" runat="server" CssClass="btn btn-success btn-xs" Text="Book Now" ToolTip="Book Now" OnClick="btnBook_Click" />
                                </td>
                            </tr>
                        </table>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div class="norecords-found">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <HeaderStyle Font-Bold="True" />
            <PagerStyle CssClass="paging" />
        </asp:GridView>
    </div>
    <%-- <div class="show-div">           
            <div class=" table-responsive" id="accordion" role="tablist" aria-multiselectable="true">
              <table class="table table-bordered table-striped bg-white ">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Bus Name</th>
                    <th>Depart - Arrive</th>
                    <th>Duration</th>
                    <th>Seats</th>
                    <th>Fare(Including All Taxes)</th>
                    <th width="70" class="noPrint">View Seats</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>Dolphin Bus Service</td>
                    <td>09:25 PM - 06:00 AM</td>
                    <td>08:35 Hrs</td>
                    <td>5 seats (Window 2)</td>
                    <td>Rs 455 </td>
                    <td class="noPrint"><a href="javascript:void();" class="btn btn-success btn-sm viewseat">View Seats</a></td>
                  </tr>
                  <tr class="seatbook-sec">
                    <td colspan="7" align="left"><div class="viewseat-div"> 
                        
                        <!-- ======================================================================-->
                        <div id="holder">
                          <ul class="place">
                          </ul>
                          <div class="show-seatdtl" >
                            <p>Seat(s) :<span class="text-danger"> <strong>2</strong></span></p>
                            <p>Base Fare : <span class="text-danger"> <strong>Rs. 800</strong></span></p>
                            <p>Total Fare : <span class="text-danger"> <strong>Rs. 800.00</strong></span></p>
                            <br>
                            <p><a href="../TransportManagement/BusBookSeat.aspx" class="btn btn-info btn-sm">Book Now</a></p>
                          </div>
                        </div>
                        <ul id="seatDescription">
                          <li style="background: url('../img/available_seat_img.png') no-repeat scroll 6px 0 transparent;"> Available Seat</li>
                          <li style="background: url('../img/booked_seat_img.png') no-repeat scroll 6px 0 transparent;"> Booked Seat</li>
                          <li style="background: url('../img/selected_seat_img.png') no-repeat scroll 6px 0 transparent;"> Selected Seat</li>
                        </ul>
                        <div class="clearfix"></div>
                      </div>
                      
                      <!-- ======================================================================--></td>
                  </tr>
                  <tr>
                    <td>2</td>
                    <td>Nilamadhaba Travels</td>
                    <td>09:50 PM - 07:00 AM</td>
                    <td>08:35 Hrs</td>
                    <td>7 seats (Window 2)</td>
                    <td>Rs 500</td>
                    <td class="noPrint"><a href="javascript:void();" class="btn btn-success btn-sm viewseat">View Seats</a></td>
                  </tr>
                  <tr class="seatbook-sec">
                    <td colspan="7" align="left"><div class="viewseat-div"> 
                        
                        <!-- ======================================================================-->
                        <div id="holder">
                          <ul class="place">
                          </ul>
                          <div class="show-seatdtl" >
                            <p>Seat(s) :<span class="text-danger"> <strong>2</strong></span></p>
                            <p>Base Fare : <span class="text-danger"> <strong>Rs. 800</strong></span></p>
                            <p>Total Fare : <span class="text-danger"> <strong>Rs. 800.00</strong></span></p>
                            <br>
                            <p><a href="../TransportManagement/BusBookSeat.aspx" class="btn btn-info btn-sm">Book Now</a></p>
                          </div>
                        </div>
                        <ul id="seatDescription">
                      <li style="background: url('../img/available_seat_img.png') no-repeat scroll 6px 0 transparent;"> Available Seat</li>
                          <li style="background: url('../img/booked_seat_img.png') no-repeat scroll 6px 0 transparent;"> Booked Seat</li>
                          <li style="background: url('../img/selected_seat_img.png') no-repeat scroll 6px 0 transparent;"> Selected Seat</li>
                        </ul>
                        <div class="clearfix"></div>
                      </div>
                      
                      <!-- ======================================================================--></td>
                  </tr>
                  <tr>
                    <td>3</td>
                    <td>Reliance Travels</td>
                    <td>10:50 PM - 07:00 AM</td>
                    <td>08:35 Hrs</td>
                    <td>2 seats (Window 2)</td>
                    <td>Rs 100</td>
                    <td class="noPrint"><a href="javascript:void();" class="btn btn-success btn-sm viewseat">View Seats</a></td>
                  </tr>
                  <tr class="seatbook-sec">
                    <td colspan="7" align="left"><div class="viewseat-div"> 
                        
                        <!-- ======================================================================-->
                        <div id="holder">
                          <ul class="place">
                          </ul>
                          <div class="show-seatdtl" >
                            <p>Seat(s) :<span class="text-danger"> <strong>2</strong></span></p>
                            <p>Base Fare : <span class="text-danger"> <strong>Rs. 800</strong></span></p>
                            <p>Total Fare : <span class="text-danger"> <strong>Rs. 800.00</strong></span></p>
                            <br>
                            <p><a href="../TransportManagement/BusBookSeat.aspx" class="btn btn-info btn-sm">Book Now</a></p>
                          </div>
                        </div>
                        <ul id="seatDescription">
                           <li style="background: url('../img/available_seat_img.png') no-repeat scroll 6px 0 transparent;"> Available Seat</li>
                          <li style="background: url('../img/booked_seat_img.png') no-repeat scroll 6px 0 transparent;"> Booked Seat</li>
                          <li style="background: url('../img/selected_seat_img.png') no-repeat scroll 6px 0 transparent;"> Selected Seat</li>
                        </ul>
                        <div class="clearfix"></div>
                      </div>
                      
                      <!-- ======================================================================--></td>
                  </tr>
                </tbody>
              </table>
            </div>
            </div>--%>
    <%--</div>--%>
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="myModalLabel">
                        Book Bus</h4>
                </div>
                <div class="modal-body">
                    <%--<a href="#" id="hrefPrint" class="btn btn-warning btn-sm pull-right"><span class="glyphicon glyphicon-print"></span></a>--%>
                    <div class="bg-white table-responsive">
                        <table border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td width="150" class="col-sm-2">
                                    Vehicle No
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <asp:DropDownList ID="DropDownList8" runat="server" CssClass="form-control">
                                        <asp:ListItem>--Select--</asp:ListItem>
                                        <asp:ListItem>Car1234</asp:ListItem>
                                    </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </td>
                                <td width="150" class="col-sm-2">
                                    No. of Persons
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control">
                                        <asp:ListItem>--Select--</asp:ListItem>
                                        <asp:ListItem>1</asp:ListItem>
                                        <asp:ListItem>2</asp:ListItem>
                                        <asp:ListItem>3</asp:ListItem>
                                    </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                            <tr>
                                <td width="150" class="col-sm-2">
                                    Location From
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </td>
                                <td width="150" class="col-sm-2">
                                    Location To
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <asp:TextBox ID="TextBox7" CssClass="form-control" runat="server"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </td>
                                <td width="250">
                                    <input type="submit" name="ctl02" value="Go" class="btn btn-success btn-sm">
                                </td>
                            </tr>
                            <tr>
                                <td width="150" class="col-sm-2">
                                    Estimated Time
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <asp:Label ID="Label1" runat="server" Text="31Min"></asp:Label>
                                </td>
                                <td width="150" class="col-sm-2">
                                    Distance
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <asp:Label ID="Label2" runat="server" Text="20Km"></asp:Label>
                                </td>
                                <td width="150" class="col-sm-2">
                                    Cost
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <asp:Label ID="Label3" runat="server" Text="40"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="150" class="col-sm-2">
                                    Pickup Date
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <div class="input-group" style="width: 100%;">
                                        <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                            Text="31-March-2015" Enabled="false"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </td>
                                <td width="150" class="col-sm-2">
                                    Pickup Time
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="140" class="col-sm-4">
                                    <div class="input-group timepicker">
                                        <input type="text" class="form-control input-small timepicker1">
                                        <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                                    </div>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                            <tr>
                                <td width="150" class="col-sm-2">
                                    Visitor Name
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <asp:TextBox ID="TextBox100" CssClass="form-control" runat="server"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </td>
                                <td width="150" class="col-sm-2">
                                    Visitor Mobile
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                            <tr>
                                <td width="150" class="col-sm-2">
                                    Visitor Address
                                </td>
                                <td>
                                    :
                                </td>
                                <td width="250" class="col-sm-4">
                                    <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server" Rows="3" TextMode="MultiLine"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </td>
                                <td class="col-sm-2">
                                    Remarks
                                </td>
                                <td>
                                    :
                                </td>
                                <td class="col-sm-4">
                                    <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                                        Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;
                                </td>
                                <td>
                                    &nbsp;
                                </td>
                                <td>
                                    <asp:Button ID="Submit" CssClass="btn btn-success btn-sm" runat="server" 
                                        Text="Book"  />
                                    <asp:Button ID="Reset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript" language="javascript">
        $(function () {
            $("#hrefPrint").click(function () {
                // Print the DIV.
                $("#printdiv").print();
                return (false);
            });
        });

        $('document').ready(function () {


            init([15]);

            $('.viewseat').click(function () {
                $(this).closest('tr').next('tr').find('.viewseat-div').slideToggle();
            });
        });

        var settings = {
            rows: 5,
            cols: 10,
            rowCssPrefix: 'row-',
            colCssPrefix: 'col-',
            seatWidth: 50,
            seatHeight: 35,
            seatCss: 'seat',
            selectedSeatCss: 'selectedSeat',
            selectingSeatCss: 'selectingSeat'
        };
        var Sseatno = 0;
        var chargePerSheet;
        var init = function (reservedSeat) {
            var str = [], seatNo, className;
            for (i = 0; i < settings.rows; i++) {
                if (i != 2) {
                    if (i > 2) { Sseatno = i - 1; } else { Sseatno = i; }
                    for (j = 0; j < settings.cols; j++) {
                        seatNo = (Sseatno + j * settings.rows + 1);
                        className = settings.seatCss + ' ' + settings.rowCssPrefix + i.toString() + ' ' + settings.colCssPrefix + j.toString();
                        if ($.isArray(reservedSeat) && $.inArray(seatNo, reservedSeat) != -1) {
                            className += ' ' + settings.selectedSeatCss;
                        }
                        str.push('<li class="' + className + '"' +
                                  'style="top:' + (i * settings.seatHeight).toString() + 'px;left:' + (j * settings.seatWidth + 50).toString() + 'px">' +
                                  '<a title="' + seatNo + '">' + seatNo + '</a>' +
                                  '</li>');
                    }
                }
            }
            $('.place').html(str.join(''));
            chargePerSheet = '10';
        };

        $(document).on("click", "." + settings.seatCss, function () {
            if ($(this).hasClass(settings.selectedSeatCss)) {
                alert('This seat is already reserved');
            }
            else {
                $(this).toggleClass(settings.selectingSeatCss);
            }
        });

        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        });

   

       Sys.Application.add_load(function () {
            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlFrom', 'From')) {
                    return false;
                };
               if (!ValidateDropdown('mainContent_ddlTo', 'To')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlNoOfSeat', 'No of Seat')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtBooking', 'Booking date')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtBooking', 'Booking date')) {
                    return false;
                };
            });
        });
    </script>
</asp:Content>
