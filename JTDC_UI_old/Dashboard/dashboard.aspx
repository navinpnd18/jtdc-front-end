<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="dashboard.aspx.cs" Inherits="dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   <%--<script src="<%=Page.ResolveUrl("~/js/jquery.js")%>" type="text/javascript" language="javascript"></script>--%>
    <script src="<%=Page.ResolveUrl("~/JQChart/js/jquery.jqRangeSlider.min.js")%>" type="text/javascript"></script>
    <script src="<%=Page.ResolveUrl("~/JQChart/js/jquery.jqChart.min.js")%>" type="text/javascript"></script>
    <script src="<%=Page.ResolveUrl("~/JQWidgets/jqwidgets/jqx-all.js")%>" type="text/javascript"></script>
    <link href="<%=Page.ResolveUrl("~/JQChart/css/jquery.jqChart.css")%>" rel="stylesheet"
        type="text/css" />
    <link href="<%=Page.ResolveUrl("~/JQChart/css/jquery.jqRangeSlider.css")%>" rel="stylesheet"
        type="text/css" />
    <link href="<%=Page.ResolveUrl("~/JQChart/themes/smoothness/jquery-ui-1.8.21.css")%>"
        rel="stylesheet" type="text/css" />
    <link href="<%=Page.ResolveUrl("~/JQWidgets/jqwidgets/styles/jqx.base.css")%>" rel="stylesheet"
        type="text/css" />
    <script lang="javascript" type="text/javascript">
        var sampleData;
        var HtlOcupncyData = new Array();
        var MonHtlOcupncyData = new Array();
        var TransportBookingData = new Array();
        var TopAgentData = new Array();
        var NotificData = new Array();
        var EmpDataArry = new Array();

        $(document).ready(function () {
            //debugger;
            //Get data for Notification
            PageMethods.FillNotification(OnSuccessNotification, function (err) { alert('Error'); });
            PageMethods.FillEmplyData('', OnSuccessEmp, function (err) { alert('Error'); });
            $('#txtEmployee').keyup(function () {
                if ($("#txtEmployee").val().length >= 3) {
                    searchText = $("#txtEmployee").val();

                    var characterReg = /^\s*[a-zA-Z0-9,\s]+\s*$/; // FOR NO SPECIAL CHARACTERS
                    if (!characterReg.test(searchText)) {
                        $(".select_bg").append("<div class=tempClass>Please enter a valid search</div>");
                    }
                    else {
                        PageMethods.FillEmplyData(searchText, OnSuccessEmp, function (err) { alert('Error'); });
                    }
                }
                else if ($("#txtEmployee").val().length == 0) {
                    searchText = $("#txtEmployee").val();
                    PageMethods.FillEmplyData('', OnSuccessEmp, function (err) { alert('Error'); });
                }
            });
            PageMethods.GetHotelWiseOcupncy($("#mainContent_ddlHotel :selected").val(), $("#mainContent_ddlHtlOcpncyYr :selected").val(), OnSuccess, function (err) { alert('Error'); });
            $('#mainContent_ddlHotel').change(function () {
                PageMethods.GetHotelWiseOcupncy($("#mainContent_ddlHotel :selected").val(), $("#mainContent_ddlHtlOcpncyYr :selected").val(), OnSuccess, function (err) { alert('Error'); });
            });
            $('#mainContent_ddlHtlOcpncyYr').change(function () {
                PageMethods.GetHotelWiseOcupncy($("#mainContent_ddlHotel :selected").val(), $("#mainContent_ddlHtlOcpncyYr :selected").val(), OnSuccess, function (err) { alert('Error'); });
            });
            PageMethods.GetMonWiseHotelOcupncy($("#mainContent_ddlYear :selected").val(), $("#mainContent_ddlMonth :selected").val(), $("#mainContent_ddlHtl :selected").val(), OnMonRptSuccess, function (err) { alert('Error'); });
            $('#mainContent_ddlYear').change(function () {
                PageMethods.GetMonWiseHotelOcupncy($("#mainContent_ddlYear :selected").val(), $("#mainContent_ddlMonth :selected").val(), $("#mainContent_ddlHtl :selected").val(), OnMonRptSuccess, function (err) { alert('Error'); });
            });
            $('#mainContent_ddlMonth').change(function () {
                PageMethods.GetMonWiseHotelOcupncy($("#mainContent_ddlYear :selected").val(), $("#mainContent_ddlMonth :selected").val(), $("#mainContent_ddlHtl :selected").val(), OnMonRptSuccess, function (err) { alert('Error'); });
            });
            $('#mainContent_ddlHtl').change(function () {
                PageMethods.GetMonWiseHotelOcupncy($("#mainContent_ddlYear :selected").val(), $("#mainContent_ddlMonth :selected").val(), $("#mainContent_ddlHtl :selected").val(), OnMonRptSuccess, function (err) { alert('Error'); });
            });
            PageMethods.GetTrnsPortWiseVchleBooking($("#mainContent_ddlTransPortYr :selected").val(), $("#mainContent_ddlTransPortMon :selected").val(), $("#mainContent_ddlTrnsPort :selected").val(), OnTrnsPortRptSuccess, function (err) { alert('Error'); });
            $('#mainContent_ddlTransPortYr').change(function () {
                PageMethods.GetTrnsPortWiseVchleBooking($("#mainContent_ddlTransPortYr :selected").val(), $("#mainContent_ddlTransPortMon :selected").val(), $("#mainContent_ddlTrnsPort :selected").val(), OnTrnsPortRptSuccess, function (err) { alert('Error'); });
            });
            $('#mainContent_ddlTransPortMon').change(function () {
                PageMethods.GetTrnsPortWiseVchleBooking($("#mainContent_ddlTransPortYr :selected").val(), $("#mainContent_ddlTransPortMon :selected").val(), $("#mainContent_ddlTrnsPort :selected").val(), OnTrnsPortRptSuccess, function (err) { alert('Error'); });
            });
            $('#mainContent_ddlTrnsPort').change(function () {
                PageMethods.GetTrnsPortWiseVchleBooking($("#mainContent_ddlTransPortYr :selected").val(), $("#mainContent_ddlTransPortMon :selected").val(), $("#mainContent_ddlTrnsPort :selected").val(), OnTrnsPortRptSuccess, function (err) { alert('Error'); });
            });
            PageMethods.GetTopAgntData($("#mainContent_ddlAgntYr :selected").val(), $("#mainContent_ddlAgntMon :selected").val(), $("#mainContent_ddlAgnt :selected").val(), OnTrvlAgntRptSuccess, function (err) { alert('Error'); });
            $('#mainContent_ddlAgntYr').change(function () {
                PageMethods.GetTopAgntData($("#mainContent_ddlAgntYr :selected").val(), $("#mainContent_ddlAgntMon :selected").val(), $("#mainContent_ddlAgnt :selected").val(), OnTrvlAgntRptSuccess, function (err) { alert('Error'); });
            });
            $('#mainContent_ddlAgntMon').change(function () {
                PageMethods.GetTopAgntData($("#mainContent_ddlAgntYr :selected").val(), $("#mainContent_ddlAgntMon :selected").val(), $("#mainContent_ddlAgnt :selected").val(), OnTrvlAgntRptSuccess, function (err) { alert('Error'); });
            });
            $('#mainContent_ddlAgnt').change(function () {
                PageMethods.GetTopAgntData($("#mainContent_ddlAgntYr :selected").val(), $("#mainContent_ddlAgntMon :selected").val(), $("#mainContent_ddlAgnt :selected").val(), OnTrvlAgntRptSuccess, function (err) { alert('Error'); });
            });
        });
        //function for Notification
        function OnSuccessNotification(data,Gvalue) {
            if (data == "") {
                var sampleDataNot = [];
            }
            else {
                sampleDataNot = jQuery.parseJSON(data);
            }
            CreateNotificationData(sampleDataNot);
        }
        function CreateNotificationData(data) {
            NotificData = new Array();
            if (data.length > 0) {
                $.each(data, function (index, value) {
                    var itemArr = [value.RowNo, value.CategoryName, value.Description, value.ActualUpldFileName];
                    NotificData.push(itemArr);
                })
            }
            ShowNotData();
        }

        function ShowNotData() {
            var imagerenderer = function (row, datafield, value) {
                var DownLodPath;
                if ((value.toLowerCase().indexOf('.doc') > -1) || (value.toLowerCase().indexOf('.docx') > -1)) {
                    DownLodPath = '<a  title="Download" target="_blank" align="center" onclick=FileValue("' + value + '","DashBoardNotifDoc")  > <img style="margin-left: 35px; margin-top:5px;" src="../img/doc-file.png" alt="Download" width="16" height="16" border="0" align="center" /> </a>';
                }
                else if ((value.toLowerCase().indexOf('.xls') > -1) || (value.toLowerCase().indexOf('.xlsx') > -1)) {
                    DownLodPath = '<a  title="Download" target="_blank" align="center" onclick=FileValue("' + value + '","DashBoardNotifDoc") > <img style="margin-left: 35px; margin-top:5px;" src="../img/xlsx-file.png" alt="Download" width="16" height="16" border="0" align="center" /> </a>';
                }
                else if ((value.toLowerCase().indexOf('.jpg') > -1) || (value.toLowerCase().indexOf('.jpeg') > -1)) {
                    DownLodPath = '<a title="Download" target="_blank" align="center" onclick=FileValue("' + value + '","DashBoardNotifDoc") > <img style="margin-left: 35px; margin-top:5px;" src="../img/jpg-file.png" alt="Download" width="16" height="16" border="0" align="center" /> </a>';
                }
                else {
                    DownLodPath = '<a  title="Download" target="_blank" align="center"  onclick=FileValue("' + value + '","DashBoardNotifDoc") > <img style="margin-left: 35px; margin-top:5px;" src="../img/pdf.png" alt="Download" width="16" height="16" border="0" align="center" /> </a>';
                }
                return DownLodPath;
            }
            var data = NotificData;
            var source =
                {
                    localdata: data,
                    datatype: "array",
                    datafields:
                [
                    { name: 'RowNo', type: 'string', map: '0' },
                    { name: 'CategoryName', type: 'string', map: '1' },
                    { name: 'Description', type: 'string', map: '2' },
                    { name: 'ActualUpldFileName', type: 'string', map: '3' }
                ]
                };
            var dataAdapter = new $.jqx.dataAdapter(source);
            $("#jqNotific").jqxGrid(
            {
                width: '99.8%',
                height: 282,
                source: dataAdapter,
                columnsresize: true,
                sortable: true,
                pageable: true,
                //autoheight: true,
                pagermode: 'simple',
                columns: [
                  { text: 'Sl#', dataField: 'RowNo', width: '7%' },
                  { text: 'Category', dataField: 'CategoryName', width: '26%' },
                  { text: 'Subject', dataField: 'Description', width: '48%' }
//                  ,
//                  { text: 'Document', dataField: 'ActualUpldFileName', width: '19%', cellsrenderer: imagerenderer, cellsalign: 'center', align: 'center', valign: 'center' }
                ]
            });
        }

        //*******************1***********************
        function OnSuccess(data) {
            if (data.length > 0) {
                sampleData = jQuery.parseJSON(data);
            }
            else {
                sampleData = '';
            }
            DrawChart(sampleData, "scheme01", "column");
        }

        function DrawChart(data, colorScheme, chartType) {
            HtlOcupncyData = new Array();

            if (data.length > 0) {
                $.each(data, function (index, value) {
                    var itemArr = [value.MonthName, value.TotalCount];
                    HtlOcupncyData.push(itemArr);
                })
                ColumnBar(1);
            }
            else {
                ColumnBar(0);
            }

        }
        //*********************************2***************
        function OnMonRptSuccess(data) {
            if (data.length > 0) {
                sampleData = jQuery.parseJSON(data);
            }
            else {
                sampleData = '';
            }
            
            DrawMonthHotelChart(sampleData, "scheme01", "column");

        }
        function DrawMonthHotelChart(data, colorScheme, chartType) {
            MonHtlOcupncyData = new Array();

            if (data.length > 0) {
                $.each(data, function (index, value) {
                    var itemArr = [value.UnitName, value.TotalCount];
                    MonHtlOcupncyData.push(itemArr);
                })
                MonHotlColumnBar(1);
            }
            else {
                MonHotlColumnBar(0);
            }
           
        }

        //*********************************3***************
        function OnTrnsPortRptSuccess(data) {
            if (data.length > 0) {
                sampleData = jQuery.parseJSON(data);
            }
            else {
                sampleData = '';
            }
           
            DrawTransportChart(sampleData, "scheme01", "column");

        }
        function DrawTransportChart(data, colorScheme, chartType) {
            TransportBookingData = new Array();

            if (data.length > 0) {
                $.each(data, function (index, value) {
                    var itemArr = [value.TransporterName, value.TotalCount];
                    TransportBookingData.push(itemArr);
                })
                TrnsportRptColumnBar(1);
            }
            else {
                TrnsportRptColumnBar(0);
            }
            
        }
        //*********************************4***************
        function OnTrvlAgntRptSuccess(data) {
            if (data.length > 0) {
                sampleData = jQuery.parseJSON(data);
            }
            else {
                sampleData = '';
            }
            DrawTopAgentChart(sampleData, "scheme01", "column");
        }
        function DrawTopAgentChart(data, colorScheme, chartType) {
            TopAgentData = new Array();

            if (data.length > 0) {
                $.each(data, function (index, value) {
                    var itemArr = [value.AgentName, value.TotalCount];
                    TopAgentData.push(itemArr);
                })
                TopAgntRptColumnBar(1);
            }
            else {
                TopAgntRptColumnBar(0);
            }
        }
        //******************************5********************************************
        //Functions for Employee directory
        function OnSuccessEmp(data) {
            if (data == "") {
                var sampleDataEmp = [];
            }
            else {
                sampleDataEmp = jQuery.parseJSON(data);
            }
            CreateEmpData(sampleDataEmp);

        }

        function CreateEmpData(data) {
            EmpDataArry = new Array();

            if (data.length > 0) {
                $.each(data, function (index, value) {
                    var itemArr = [value.CategoryName, value.ActualUpldFileName, value.Description, value.DetailsIds, value.UploadFileName];
                    EmpDataArry.push(itemArr);
                })
            }
            ShowEmpData();
        }


        //***************************************************************************
        function ColumnBar(MnthlyOcpncyCount) {
        //If Record is exist
            if (MnthlyOcpncyCount == 1) {
                $('#jqChart1').jqChart({
                    //title: { text: 'Hotel Wise Monthly Occupancy', font: '100px' },
                    border: { strokeStyle: '#fff', cornerRadius: 0 },
                    legend: {
                        visible: false
                    },
                    animation: { duration: 1 },

                    shadows:
            {
                enabled: false
            },
                    axes: [
                {
                    majorGridLines: {
                        visible: false
                    },
                    minorGridLines: {
                        visible: false
                    },
                    name: 'y1',
                    location: 'left',
                    minimum: 0,
                    labels:
                    {
                        font: 'bold 9px sans-serif',
                        angle: 0
                    }

                },
                {
                    name: 'y2',
                    location: 'bottom',
                    labels:
                    {
                        font: 'bold 9px sans-serif',
                        angle: 0
                    }
                }
               ],
                    series: [
                    {
                        axisY: 'y1',
                        axisX: 'y2',
                        type: 'column',
                        fillStyle: '#439EC9',
                        width: 1,
                        data: HtlOcupncyData
                    }
                ]
                });
            }
            else {
             $('#jqChart1').jqChart({
                    title: { text: '', font: '100px' }
                });
            }
        }
        //*****************************************************
        function MonHotlColumnBar(HotlOcpncyCount) {
            if (HotlOcpncyCount == 1) {
                $('#jqChart2').jqChart({
                    //title: { text: 'Month Wise Hotel Occupancy', font: '20px' },
                    border: { strokeStyle: '#fff', cornerRadius: 0 },
                    legend: {
                        visible: false
                    },
                    animation: { duration: 1 },

                    shadows:
            {
                enabled: false
            },
                    axes: [
                {
                    majorGridLines: {
                        visible: false
                    },
                    minorGridLines: {
                        visible: false
                    },
                    name: 'y1',
                    location: 'left',
                    minimum: 0,
                    labels:
                    {
                        font: 'bold 9px sans-serif',
                        angle: 0
                    }

                },
                {
                    name: 'y2',
                    location: 'bottom',
                    labels:
                    {
                        font: 'bold 9px sans-serif',
                        angle: 0
                    }
                }
               ],
                    series: [
                    {
                        axisY: 'y1',
                        axisX: 'y2',
                        type: 'column',
                        fillStyle: '#FCB441',
                        width: 1,
                        data: MonHtlOcupncyData
                    }
                ]
                });
            }
            else {
            $('#jqChart2').jqChart({
                    title: { text: '', font: '20px' }
                });
            }
        }
        //************************************************

        function TrnsportRptColumnBar(TrnspotCount) {
            if (TrnspotCount == 1) {
                $('#jqChart3').jqChart({
                    //title: { text: 'Transporter Wise Vehicle Booking', font: '20px' },
                    border: { strokeStyle: '#fff', cornerRadius: 0 },
                    legend: {
                        visible: false
                    },
                    animation: { duration: 1 },

                    shadows:
            {
                enabled: false
            },
                    axes: [
                {
                    majorGridLines: {
                        visible: false
                    },
                    minorGridLines: {
                        visible: false
                    },
                    name: 'y1',
                    location: 'left',
                    minimum: 0,
                    labels:
                    {
                        font: 'bold 9px sans-serif',
                        angle: 0
                    }

                },
                {
                    name: 'y2',
                    location: 'bottom',
                    labels:
                    {
                        font: 'bold 9px sans-serif',
                        angle: 0
                    }
                }
               ],
                    series: [
                    {
                        axisY: 'y1',
                        axisX: 'y2',
                        type: 'column',
                        fillStyle: '#FCB441',
                        width: 1,
                        data: TransportBookingData
                    }
                ]
                });
            }
            else {
            $('#jqChart3').jqChart({
                    title: { text: '', font: '20px' }
                });
            }
        }

        //-------------------------------
        function TopAgntRptColumnBar(AgntCount) {
            if (AgntCount == 1) {
                $('#jqChart4').jqChart({
                    //title: { text: 'Top 5 Agents', font: '20px' },
                    border: { strokeStyle: '#fff', cornerRadius: 0 },
                    legend: {
                        visible: false
                    },
                    animation: { duration: 1 },

                    shadows:
            {
                enabled: false
            },
                    axes: [
                {
                    majorGridLines: {
                        visible: false
                    },
                    minorGridLines: {
                        visible: false
                    },
                    name: 'y1',
                    location: 'left',
                    minimum: 0,
                    labels:
                    {
                        font: 'bold 9px sans-serif',
                        angle: 0
                    }

                },
                {
                    name: 'y2',
                    location: 'bottom',
                    labels:
                    {
                        font: 'bold 9px sans-serif',
                        angle: 0
                    }
                }
               ],
                    series: [
                    {
                        axisY: 'y1',
                        axisX: 'y2',
                        type: 'column',
                        fillStyle: '#FCB441',
                        width: 1,
                        data: TopAgentData
                    }
                ]
                });
            }
            else{
            $('#jqChart4').jqChart({
                    title: { text: '', font: '20px' }
                     });
            }
        }
        //************************************************************
        function ShowEmpData() {
          /*debugger;*/
            // prepare the data
            var data = EmpDataArry;
            var source =
                {
                    localData: data,
                    dataType: "array"//,
                   // sortcolumn: 'vchName',
                   // sortdirection: 'asc'
                };
            var dataAdapter = new $.jqx.dataAdapter(source);
            $("#dataTable").jqxDataTable(               
                {                    
                    width: '99.8%',
                    height: 238,
                    source: dataAdapter,
                    sortable: true,
                    pageable: true,
                    pageSize: 3,
                    pagerButtonsCount: 5,
                    enableHover: false,
                    showheader: false,
                    //selectionMode: 'none',
                    columns: [
                          {
                              text: 'Employee Directory', align: 'left',
                              // row - row's index.
                              // column - column's data field.
                              // value - cell's value.
                              // rowData - rendered row's object.
                              cellsRenderer: function (row, column, value, rowData) {
                                  var container = "<div class='dashboardTable'>";
                                  var item = "<div  class='empDetails'>";
                                  var image = "<div class='image'>";
                                  var imgurl = rowData[4];
                                  var img = '<img width=40 height=50 src="' + imgurl + '"/>';
                                  image += img;
                                  image += "</div>";
                                  var info = "<div class='empAbout'>";
                                  info += "<h2>" + rowData[0] + "</h2>";
                                  info += "<p>" + rowData[1] + "</p>";
                                  info += "<span class='phone'>" + rowData[2] + "</span>";
                                  info += "<span class='email'><a href='mailto:'" + rowData[3] + "'target='_blank'>" + rowData[3] + "</a></span>";
                                  info += "</div>";
                                  item += image;
                                  item += info;
                                  item += "</div>";
                                  container += item;
                                  container += "</div><br />";
                                  return container;
                              }
                          }
                    ]
                });
        }  

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
     <div class="row">
        <div class="col-sm-6 pdrt0">
            <div class="portal-area">
                <div class="heading-content">
                    Notifications <a href="../ManageUser/NotificRpt.aspx?linkm=G16&linkn=92&btn=158&tab=276"
                        data-toggle="tooltip" data-placement="left" title="Click here to view Report"
                        class="report-link"><i class="fa fa-table" aria-hidden="true"></i></a>
                </div>
                <div id='jqxWidget'>
                    <div id="jqNotific">
                    </div>
                </div>
            </div>
        </div>
        <div class="col-sm-6">
            <div class="portal-area">
                <div class="heading-content">
                    Employee Directory <a href="../ManageUser/EmplyDirectoryRpt.aspx?linkm=G16&linkn=92&btn=158&tab=276"
                        data-toggle="tooltip" data-placement="left" title="Click here to view Report"
                        class="report-link"><i class="fa fa-table" aria-hidden="true"></i></a> 
                </div>
                <%--<div class="body-content"><div id="jqEmployDirect"> </div></div>--%>
                <div class="search-panel-dashboard">
                <input type="text" id="txtEmployee" name="txtEmployee" style="width: 100%;" value="Enter Name / Mobile No. / Designation"
                        onfocus="if (this.value == 'Enter Name / Mobile No. / Designation') {this.value=''}"
                        onblur="if (this.value == '') {this.value='Enter Name / Mobile No. / Designation'}" />
                    
                </div>
                <div id="dataTable">
                </div>
            </div>
        </div>
        <div class="col-sm-6 pdrt0">
            <div class="portal-area">
                <div class="heading-content">
                    Hotel Wise Monthly Occupancy

                    <a href="../HotelManagement/HotelWiseMnthlyOcupncyRpt.aspx?linkm=G4&linkn=16&btn=145&tab=256"
                        data-toggle="tooltip" data-placement="left" title="Click here to view Report"
                        class="report-link"><i class="fa fa-table" aria-hidden="true"></i></a>
                </div>
                <div class="search-panel-dashboard">
                    <asp:DropDownList ID="ddlHotel" runat="server" CssClass="contrl-width">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <asp:DropDownList ID="ddlHtlOcpncyYr" runat="server">
                    </asp:DropDownList></div>
                <div class="body-content">
                    <div id="jqChart1">
                    </div>
                </div>
            </div>
        </div>
        <div class="col-sm-6">
            <div class="portal-area">
                <div class="heading-content">
                Month Wise Hotel Occupancy
                    
                    <a href="../HotelManagement/MnthWiseHotelOcupncyRpt.aspx?linkm=G4&linkn=16&btn=145&tab=256" data-toggle="tooltip" data-placement="left" title="Click here to view Report"
                        class="report-link"><i class="fa fa-table" aria-hidden="true"></i></a>
                </div>
                <div class="search-panel-dashboard">
                    <asp:DropDownList ID="ddlYear" runat="server">
                    </asp:DropDownList>
                    <asp:DropDownList ID="ddlMonth" runat="server">
                        <asp:ListItem Value="1" Text="JAN"></asp:ListItem>
                        <asp:ListItem Value="2" Text="FEB"></asp:ListItem>
                        <asp:ListItem Value="3" Text="MAR"></asp:ListItem>
                        <asp:ListItem Value="4" Text="APR"></asp:ListItem>
                        <asp:ListItem Value="5" Text="MAY"></asp:ListItem>
                        <asp:ListItem Value="6" Text="JUN"></asp:ListItem>
                        <asp:ListItem Value="7" Text="JUL"></asp:ListItem>
                        <asp:ListItem Value="8" Text="AUG"></asp:ListItem>
                        <asp:ListItem Value="9" Text="SEP"></asp:ListItem>
                        <asp:ListItem Value="10" Text="OCT"></asp:ListItem>
                        <asp:ListItem Value="11" Text="NOV"></asp:ListItem>
                        <asp:ListItem Value="12" Text="DEC"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:DropDownList ID="ddlHtl" runat="server" CssClass="contrl-width">
                        <asp:ListItem Value="0">--Select Hotel--</asp:ListItem>
                    </asp:DropDownList></div>
                <div class="body-content">
                    <div id="jqChart2">
                    </div>
                </div>
            </div>
        </div>
        <div class="col-sm-6 pdrt0">
            <div class="portal-area">
                <div class="heading-content">
                Transporter Wise Vehicle Booking
                    
                    <a href="../TransportManagement/RptonMnthWiseVicleBook.aspx?linkm=G13&linkn=25&btn=153&tab=269" data-toggle="tooltip" data-placement="left" title="Click here to view Report"
                        class="report-link"><i class="fa fa-table" aria-hidden="true"></i></a>
                </div>
                <div class="search-panel-dashboard">
                    <asp:DropDownList ID="ddlTransPortYr" runat="server">
                    </asp:DropDownList>
                    <asp:DropDownList ID="ddlTransPortMon" runat="server">
                        <asp:ListItem Value="1" Text="JAN"></asp:ListItem>
                        <asp:ListItem Value="2" Text="FEB"></asp:ListItem>
                        <asp:ListItem Value="3" Text="MAR"></asp:ListItem>
                        <asp:ListItem Value="4" Text="APR"></asp:ListItem>
                        <asp:ListItem Value="5" Text="MAY"></asp:ListItem>
                        <asp:ListItem Value="6" Text="JUN"></asp:ListItem>
                        <asp:ListItem Value="7" Text="JUL"></asp:ListItem>
                        <asp:ListItem Value="8" Text="AUG"></asp:ListItem>
                        <asp:ListItem Value="9" Text="SEP"></asp:ListItem>
                        <asp:ListItem Value="10" Text="OCT"></asp:ListItem>
                        <asp:ListItem Value="11" Text="NOV"></asp:ListItem>
                        <asp:ListItem Value="12" Text="DEC"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:DropDownList ID="ddlTrnsPort" runat="server" CssClass="contrl-width">
                        <asp:ListItem Value="0">--Select Transporter--</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="body-content">
                    <div id="jqChart3">
                    </div>
                </div>
            </div>
        </div>
        <div class="col-sm-6">
            <div class="portal-area">
                <div class="heading-content">
                Top 5 Agents
                    
                    <a href="../AgentMgmt/AgentWiseBookingRpt.aspx?linkm=G2&linkn=45&btn=159&tab=278" data-toggle="tooltip" data-placement="left" title="Click here to view Report"
                        class="report-link"><i class="fa fa-table" aria-hidden="true"></i></a>
                </div>
                <div class="search-panel-dashboard">
                    <asp:DropDownList ID="ddlAgntYr" runat="server">
                    </asp:DropDownList>
                    <asp:DropDownList ID="ddlAgntMon" runat="server">
                        <asp:ListItem Value="1" Text="JAN"></asp:ListItem>
                        <asp:ListItem Value="2" Text="FEB"></asp:ListItem>
                        <asp:ListItem Value="3" Text="MAR"></asp:ListItem>
                        <asp:ListItem Value="4" Text="APR"></asp:ListItem>
                        <asp:ListItem Value="5" Text="MAY"></asp:ListItem>
                        <asp:ListItem Value="6" Text="JUN"></asp:ListItem>
                        <asp:ListItem Value="7" Text="JUL"></asp:ListItem>
                        <asp:ListItem Value="8" Text="AUG"></asp:ListItem>
                        <asp:ListItem Value="9" Text="SEP"></asp:ListItem>
                        <asp:ListItem Value="10" Text="OCT"></asp:ListItem>
                        <asp:ListItem Value="11" Text="NOV"></asp:ListItem>
                        <asp:ListItem Value="12" Text="DEC"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:DropDownList ID="ddlAgnt" runat="server"  CssClass="contrl-width">
                        <asp:ListItem Value="0">--Select Agent--</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="body-content">
                    <div id="jqChart4">
                    </div>
                </div>
            </div>
        </div>
        <div class="clearfix">
        </div>
    </div>
   
    <script type="text/javascript">
        function FileValue(data,Fnm) {

            window.location.href = "../Download.ashx?fnm="+Fnm+"&fid=" + data;

        }
</script>
</asp:Content>

