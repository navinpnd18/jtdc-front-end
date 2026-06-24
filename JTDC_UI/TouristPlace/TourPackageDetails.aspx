<%@ page language="C#" autoeventwireup="true" inherits="TourPackageDetails, App_Web_tourpackagedetails.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html>
<html lang="en">
<head id="Head1" runat="server">
    <title>Package Details</title>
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
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet' />
    <!-- ace styles -->
    <%-- <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />--%>
</head>
<body>
    <form id="form1" runat="server">
    <div class="addTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Package Name</label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:Label ID="lblPkgNm" runat="server" Text=" "></asp:Label></div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Valid From - To
                </label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label></div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Food Charge(per head)
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblFoodChrg" runat="server" Text=" "></asp:Label></div>
                <label class="col-sm-3 control-label no-padding-right">
                    Recreation Charge(per head)
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblRecChrg" runat="server" Text=" "></asp:Label></div>
            </div>
            <%-- <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Couple Package
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblCouplpkg" runat="server" Text=" "></asp:Label></div>
                <label class="col-sm-3 control-label no-padding-right">
                    No of People Allowed
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblNoofPeople" runat="server" Text=" "></asp:Label></div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Extra Person Allowed
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblExtraPerson" runat="server" Text=" "></asp:Label></div>
                <label class="col-sm-3 control-label no-padding-right">
                    Extra 
                Person Price
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:Label ID="lblExtraPrice" runat="server" Text=" "></asp:Label></div>
            </div>--%>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Price As per Vehicle Category</label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:GridView ID="grdVehicle" runat="server" class="table table-striped table-bordered table-hover"
                        AutoGenerateColumns="false" DataKeyNames="intPriceId">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="vchCategoryName" HeaderText="Category Name" />
                            <asp:BoundField DataField="vchBusName" HeaderText="Bus Name" />
                            <asp:BoundField DataField="vchPrice" HeaderText="Price" />
                            <asp:BoundField DataField="intSeatNo" HeaderText="Total Seat No" />
                            <asp:BoundField DataField="intBackSeatNo" HeaderText="Back Seat No" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Accomodation</label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:GridView ID="grvAccomm" runat="server" class="table table-striped table-bordered table-hover"
                        AutoGenerateColumns="false" DataKeyNames="intAccomodationId">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="vchUnitName" HeaderText="Hotel Name" />
                            <asp:BoundField DataField="vchRoomType" HeaderText="Room Type" />
                            <asp:BoundField DataField="intNoOfNight" HeaderText="No. of Night" />
                            <asp:BoundField DataField="intNoOfDays" HeaderText="No. of Days" />
                            <asp:BoundField DataField="dcmRoomPrice" HeaderText="Room Price" />
                            <asp:BoundField DataField="dcmExtPaxPrice" HeaderText="Ext Pax Price" />
                            <asp:TemplateField HeaderText="Image">
                                <ItemTemplate>
                                    <asp:Image ID="ImAccomimg" runat="server" Height="40px" Width="40px" ImageUrl='<%#Eval("varAccImagePath") %>' />
                                    <asp:HiddenField ID="hdcAccImg" Value='<%#Eval("varAccImageNm") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Inclusions</label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:Label ID="lblInclu" runat="server" Text=" "></asp:Label></div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Exclusions</label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:Label ID="lblExclu" runat="server" Text=" "></asp:Label></div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Itinerary</label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:GridView ID="grvItinerary" runat="server" class="table table-striped table-bordered table-hover"
                        AutoGenerateColumns="false" DataKeyNames="intItineraryId" onrowdatabound="grvItinerary_RowDataBound" 
                       >
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="intDay" HeaderText="Day" />
                            <%-- <asp:BoundField DataField="vchOrigin" HeaderText="Origin" />
                            <asp:BoundField DataField="vchDeparture" HeaderText="Departure Time" />
                            <asp:BoundField DataField="vchDestination" HeaderText="Destination" />
                            <asp:BoundField DataField="vchArrival" HeaderText="Arrival Time" />--%>
                            <asp:TemplateField HeaderText="Image">
                                <ItemTemplate>
                                    <asp:Image ID="ImItineimg" runat="server" Height="40px" Width="40px" ImageUrl='<%#Eval("varItiImagePath") %>' />
                                    <asp:HiddenField ID="hdnItineImg" Value='<%#Eval("varItineImageNm") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Itinerary Detail">
                                <ItemTemplate>
                                    <asp:Label ID="lblParticulr" runat="server" Text='<%#Eval("vchParticulars") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                           <%-- <asp:BoundField DataField="vchParticulars" HeaderText="Itinerary Detail" />--%>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    SightSeen</label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:GridView ID="grdSite" runat="server" class="table table-striped table-bordered table-hover"
                        AutoGenerateColumns="false" DataKeyNames="intSiteId" 
                        onrowdatabound="grdSite_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="vchLocation" HeaderText="Day" />
                             <asp:TemplateField HeaderText="Destinations">
                                <ItemTemplate>
                                    <asp:Label ID="lblplace" runat="server" Text='<%#Eval("vchPlace") %>'></asp:Label>
                                   <%-- <asp:Literal ID="Label1" runat="server" Text=<%#Eval("vchPlace") %> Mode="PassThrough"></asp:Literal>--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                         <%--   <asp:BoundField DataField="vchPlace" HeaderText="Destinations" />--%>
                              <asp:TemplateField HeaderText="Image">
                            <ItemTemplate>
                                <asp:Image ID="imSiteimg" runat="server" Height="40px" Width="40px" ImageUrl='<%#Eval("varSiteImagePath") %>' />
                                <asp:HiddenField ID="hdnSiteImg" Value='<%#Eval("varSiteImageNM") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="form-group" id="divPick" runat="server" visible="false">
                <label class="col-sm-3 control-label no-padding-right">
                    PickUp Point</label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:GridView ID="grdPickUp" runat="server" class="table table-striped table-bordered table-hover"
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
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Contact Detail
                </label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:Label ID="lblcontactdetails" runat="server" Text=" "></asp:Label></div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Mobile No
                </label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:Label ID="lblMbl" runat="server" Text=" "></asp:Label></div>
            </div>
            <div class="form-group">
                <label class="col-sm-3 control-label no-padding-right">
                    Terms and Condition
                </label>
                <div class="col-sm-8">
                    <span class="colon">:</span>
                    <asp:Label ID="lblDescp" runat="server" Text=" "></asp:Label></div>
            </div>
            <%-- <div class="form-group">
            <label class="col-sm-3 control-label no-padding-right"> Contact Us</label>
            <div class="col-sm-8"> <span class="colon">:</span> 
            <span> Department of Tourism Govt. of Jharkhand F.F.P Bhawan, 2nd Floor, Dhurwa, Ranchi-4.
                Phone: +91 651 2400981,Fax: +91 651 2400982 E-mail :<a href="https://mail.csmpl.com/owa/redir.aspx?C=0265cb4dd708411cbf35e556ef802c34&amp;URL=mailto%3ainfo%40jharkhandtourism.in"
                                    style="color: purple; text-decoration: underline;" target="_blank">info@jharkhandtourism.in</a></span>
            </div>
          </div>--%>
        </div>
    </div>
    </form>
</body>
</html>
