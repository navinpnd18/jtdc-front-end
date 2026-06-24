<%@ page language="C#" autoeventwireup="true" inherits="HotelProfileDetails" CodeFile="HotelProfileDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
<![endif]-->
    <!-- bootstrap & fontawesome -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet'>
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <h5>
        Agreement Details</h5>
    <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <div>
        <table cellpadding="0" cellspacing="0" class="table table-bordered table-striped">
            <tr>
                <td>
                    Unit Name
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblUnitName" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Property Type
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblPropertyType" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Contact Person
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblContactPerson" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Mobile No.
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblMobileNo" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Landline Number
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblLandlineNo" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Fax
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblFaxNo" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Email Id
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblEmailID" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Address
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    State
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblState" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    District
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblDistrict" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Location
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblLocation" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    PIN
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblPIN" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Snippet
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblSnippet" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Latitude/Longitude
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblLatitudeLongitude" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Check In Time
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblCheckedInTime" runat="server" Text=""></asp:Label>
                </td>
                <td>
                    Check Out Time
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:Label ID="lblCheckedOutTime" runat="server" Text=""></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    <div class="table-responsive">
    <div class="form-horizontal">
        <h4 class="sml_hdng">
            Property Information Details</h4>
        <div class="well well-sm custom_color">
            <div class="form-group">
                <div class="col-sm-12">
                    <asp:Label ID="lblPropertyDetails" runat="server" Text=""></asp:Label>
                </div>
            </div>
        </div>
        </div>
    </div>
    </form>
</body>
</html>
