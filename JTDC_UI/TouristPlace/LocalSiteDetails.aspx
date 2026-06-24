<%@ page language="C#" autoeventwireup="true" inherits="LocalSiteDetails, App_Web_localsitedetails.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Local Sightseeing Detail</title>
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
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet' />
</head>
<body>
    <form id="form1" runat="server">
    <div class="table-responsive">
        <table class="table table-bordered">
            <tr>
                <td width="150">
                    Package Name
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblPackage" runat="server"></asp:Label>
                </td>
                <td width="190">
                    Package Iteration.
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td width="300">
                    <asp:Label ID="lblPackageIter" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Mobile No</td>
                <td width="20" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblMbl" runat="server"></asp:Label>
                </td>
                <td width="180">
                    Departure and
                    Arrival Time 
                </td>
                <td width="20" align="center">
                   :
                </td>
                <td>
                    <asp:Label ID="lblDptime" runat="server"></asp:Label>
                &nbsp;-
                    <asp:Label ID="lblArtime" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Valid From
                  </td>
                <td width="20" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblValidfrom" runat="server"></asp:Label>
                </td>
                <td width="150">
                    Valid To
                </td>
                <td width="20" align="center">
                  :
                </td>
                <td>
                    <asp:Label ID="lblValidto" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Show In Website
                  </td>
                <td width="20" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblShwWeb" runat="server"></asp:Label>
                </td>
                <td width="150">
                    Booking Available
                </td>
                <td width="20" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblBookingAvail" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Fooding Charge(per head)
                </td>
                <td width="20" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblFoodPrice" runat="server"></asp:Label>
                </td>
                <td width="200">
                    Recreation Charge(per head)
                </td>
                <td width="20" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblRecretionPrice" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Snippet
                </td>
                <td width="20" align="center">
                    :
                </td>
                <td colspan="4">
                    <asp:Label ID="lblSnipt" runat="server"></asp:Label>
                </td>
            </tr>
            <tr visible="false">
                <td width="150">
                    Description
                </td>
                <td width="20" align="center">
                    :
                </td>
                <td colspan="4">
                    <asp:Label ID="lblDesc" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Fooding Description
                </td>
                <td width="20" align="center">
                    :
                </td>
                <td colspan="4">
                    <asp:Label ID="lblFoodingDesc" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="150">
                    Recreation Description
                </td>
                <td width="20" align="center">
                    :
                </td>
                <td colspan="4">
                    <asp:Label ID="lblRecreationDesc" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    <div class="form-group">
        <label class="col-sm-3 control-label no-padding-right">
            Price per Vehicle Category</label>
        <div class="col-sm-8">
            <span class="colon">:</span>
            <asp:GridView ID="grdVehicle" runat="server" class="table table-striped table-bordered table-hover"
                AutoGenerateColumns="false" DataKeyNames="PriceId">
                <Columns>
                    <asp:TemplateField HeaderText="Sl#">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CatS" HeaderText="Category Name" />
                    <asp:BoundField DataField="dcmPrice" HeaderText="Price" />
                    <asp:BoundField DataField="intNoofAdlt" HeaderText="Total Seat No" />
                    <asp:BoundField DataField="intNoofChlid" HeaderText="Back Seat No" />
                    <asp:BoundField DataField="vchChqueDDNo" HeaderText="Bus Name" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
    <div class="form-group">
        <label class="col-sm-3 control-label no-padding-right">
            Destinations</label>
        <div class="col-sm-8">
            <span class="colon">:</span>
            <asp:GridView ID="grdSite" runat="server" class="table table-bordered table-condensed"
                AutoGenerateColumns="false" DataKeyNames="intDestId">
                <Columns>
                    <asp:TemplateField HeaderText="Sl#">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="vchLocation" HeaderText="Location" />
                    <asp:TemplateField HeaderText="Image">
                        <ItemTemplate>
                            <asp:Image ID="imDestiimg" runat="server" Height="40px" Width="40px" ImageUrl='<%#Eval("varDestiImagePath") %>' />
                            <asp:HiddenField ID="hdnDestiImg" Value='<%#Eval("varDestiImageNM") %>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Destinations">
                        <ItemTemplate>
                            <asp:Literal ID="litPlace" Text='<%#Eval("vchPlace") %>' runat="server"></asp:Literal>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
    <div class="form-group">
        <label class="col-sm-3 control-label no-padding-right">
            Itinerary
        </label>
        <div class="col-sm-8">
            <span class="colon">:</span>
            <asp:Label ID="lbliternery" runat="server"></asp:Label></div>
    </div>
    <div class="form-group">
        <label class="col-sm-3 control-label no-padding-right">
            Inclusions
        </label>
        <div class="col-sm-8">
            <span class="colon">:</span>
            <asp:Label ID="lblInclusions" runat="server"></asp:Label></div>
    </div>
    <div class="form-group">
        <label class="col-sm-3 control-label no-padding-right">
            Exclusions
        </label>
        <div class="col-sm-8">
            <span class="colon">:</span>
            <asp:Label ID="lblExclusions" runat="server"></asp:Label></div>
    </div>
    <div class="form-group">
        <label class="col-sm-3 control-label no-padding-right">
            Terms and Condition
        </label>
        <div class="col-sm-8">
            <span class="colon">:</span>
            <asp:Label ID="lblTemrsConditn" runat="server"></asp:Label></div>
    </div>
    </form>
</body>
</html>
