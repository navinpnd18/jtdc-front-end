<%@ page language="C#" autoeventwireup="true" inherits="TouristPlace_ReportOnTourpackagedetailsPopup, App_Web_reportontourpackagedetailspopup.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>Tourpackage Details</title>
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <style type="text/css">
        body
        {
            font-family: Arial;
            font-size: 10pt;
            margin-top: 2;
        }
        .modalBackground
        {
            background-color: Black;
        }
        
        .modalPopup
        {
            background-color: #FFFFFF;
            width: 400px;
            height: 150px;
            border: 3px solid #ec4444;
            border-radius: 12px;
            padding: 0;
        }
        .modalPopup .header
        {
            background-color: #ec4444;
            height: 30px;
            color: White;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border-top-left-radius: 6px;
            border-top-right-radius: 6px;
            padding-top: 0px;
            margin-top: 0;
        }
        .modalPopup .body
        {
            padding: 10px;
            min-height: 50px;
            text-align: center;
            font-weight: bold;
        }
        .modalPopup .footer
        {
            padding: 0px;
        }
        .modalPopup .yes, .modalPopup .no
        {
            height: 23px;
            color: White;
            line-height: 23px;
            text-align: center;
            font-weight: bold;
            cursor: pointer;
            border-radius: 4px;
        }
        .modalPopup .yes
        {
            background-color: #ec4444;
            border: 1px solid #0DA9D0;
        }
        .modalPopup .no
        {
            background-color: #ec4444;
            border: 1px solid #5C5C5C;
        }
    </style>
    <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
<![endif]-->
    <!-- bootstrap & fontawesome -->
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet' />
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
</head>
<body>
    <form id="form1" runat="server">
    <div class="table-responsive">
        <div class="form-horizontal">
            <div class="well well-sm custom_color">
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="8%" style="font-weight: bolder">
                                Package Name
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%" style="font-style: italic; font-weight: bold; font-size: large;">
                                <asp:Label ID="lblPkgNm" runat="server" Text=" "></asp:Label>
                            </td>
                        </tr>
                        <%--<tr>
                    <td style="font-weight: bold">Location</td>
                    <td>:</td>
                    <td rowspan="1">   Located in the Pat region of Chota Nagpur Plateau</td>
                  </tr>--%>
                        <tr>
                            <td style="font-weight: bold">
                                Valid from - to
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Couple package
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblcplpkg" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Extra Person Allowed
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblExtraPerson" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Extra Person Price
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblExtraPrice" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Price(Including all tax)
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:GridView ID="grdVehicle" runat="server" class="table table-striped table-bordered table-hover"
                                    AutoGenerateColumns="false" DataKeyNames="intPriceId">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="vchCategoryName" HeaderText="Category Name" />
                                        <%--<asp:BoundField DataField="Price" HeaderText="Price" />--%>
                                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                            <HeaderTemplate>
                                                Price (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblprce" runat="server" Text='<%#Eval("vchPrice") %>'>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Accomodation
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td>
                                <asp:GridView ID="grvAccomm" runat="server" class="table table-striped table-bordered table-hover"
                                    AutoGenerateColumns="false" DataKeyNames="intAccomodationId">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="intSqNo" HeaderText="Squence No." />
                                        <asp:BoundField DataField="vchUnitName" HeaderText="Hotel Name" />
                                        <asp:BoundField DataField="vchRoomType" HeaderText="Room Type" />
                                        <asp:BoundField DataField="intNoOfNight" HeaderText="No. of Night" />
                                        <asp:BoundField DataField="intNoOfDays" HeaderText="No. of Days" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <%-- <%#Container.DataItemIndex+1 %>  --%>
                        <%--<asp:BoundField DataField="Price" HeaderText="Price" />--%>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Inclusions
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblInclu" runat="server" Text=" "></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Exclusions
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblExclu" runat="server" Text=" "></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Itinerary
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%">
                                <%--<asp:BoundField DataField="Price" HeaderText="Price" />--%>
                                <asp:GridView ID="grvItinerary" runat="server" class="table table-striped table-bordered table-hover"
                                    AutoGenerateColumns="false" DataKeyNames="intItineraryId" OnRowDataBound="grvItinerary_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="intDay" HeaderText="Day" />
                                        <asp:BoundField DataField="vchOrigin" HeaderText="Origin" />
                                        <asp:BoundField DataField="vchDeparture" HeaderText="Departure Time" />
                                        <asp:BoundField DataField="vchDestination" HeaderText="Destination" />
                                        <asp:BoundField DataField="vchArrival" HeaderText="Arrival Time" />
                                        <%-- <asp:BoundField DataField="vchParticulars" HeaderText="Particulars" />--%>
                                        <asp:TemplateField HeaderText="Itinerary Detail">
                                            <ItemTemplate>
                                                <asp:Label ID="lblParticulr" runat="server" Text='<%#Eval("vchParticulars") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                SightSeen
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%">
                                <asp:GridView ID="grdSite" runat="server" class="table table-striped table-bordered table-hover"
                                    AutoGenerateColumns="false" DataKeyNames="intSiteId" 
                                    onrowdatabound="grdSite_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="vchLocation" HeaderText="Location" />
                                        <%--   <asp:BoundField DataField="vchPlace" HeaderText="Place" />--%>
                                        <asp:TemplateField HeaderText="Destinations">
                                            <ItemTemplate>
                                                <asp:Label ID="lblplace" runat="server" Text='<%#Eval("vchPlace") %>'></asp:Label>
                                                <%-- <asp:Literal ID="Label1" runat="server" Text=<%#Eval("vchPlace") %> Mode="PassThrough"></asp:Literal>--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                PickUp Point
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%">
                                <asp:GridView ID="grdPickup" runat="server" class="table table-striped table-bordered table-hover"
                                    AutoGenerateColumns="false" DataKeyNames="intPickUpId">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="intPickUpIds" HeaderText="PickUp Point" />
                                        <asp:BoundField DataField="vchPickUpTime" HeaderText="Time" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Contact Detail
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblcontact" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Description
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblDescp" runat="server" Text=" "></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
