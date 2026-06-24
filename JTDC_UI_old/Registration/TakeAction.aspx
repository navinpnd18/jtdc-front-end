<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TakeAction.aspx.cs"
    Inherits="OnlneAflsnApval_AffActionRemark" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Take Action</title>
    <script type="text/javascript">
        MasterTitle = "Take Action";
        printMe = true;
    </script>
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <style type="text/css">
        body {
            font-family: Arial;
            font-size: 10pt;
            margin-top: 2;
        }

        .modalBackground {
            background-color: Black;
        }

        .modalPopup {
            background-color: #FFFFFF;
            width: 400px;
            height: 150px;
            border: 3px solid #ec4444;
            border-radius: 12px;
            padding: 0;
        }

            .modalPopup .header {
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

            .modalPopup .body {
                padding: 10px;
                min-height: 50px;
                text-align: center;
                font-weight: bold;
            }

            .modalPopup .footer {
                padding: 0px;
            }

            .modalPopup .yes, .modalPopup .no {
                height: 23px;
                color: White;
                line-height: 23px;
                text-align: center;
                font-weight: bold;
                cursor: pointer;
                border-radius: 4px;
            }

            .modalPopup .yes {
                background-color: #ec4444;
                border: 1px solid #0DA9D0;
            }

            .modalPopup .no {
                background-color: #ec4444;
                border: 1px solid #5C5C5C;
            }
    </style>
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet' />
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <script src="../js/customNew.js"></script>
    <script src="../js/sweetalert.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="box-section pd-15" id="divAction">
            <h4 class="margntop0 pull-left">Take Action</h4>
            <div class="clearfix "></div>
            <div class="form-horizontal well well-sm custom_color no-border">
                <div class="form-group">
                    <label class="col-sm-2">Action<sup class="requirred">*</sup></label>
                    <div class="col-sm-3">
                        <asp:DropDownList runat="server"
                            CssClass="form-control tool-select" ID="ddlAction">
                            <asp:ListItem Text="Select Action" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Approved" Value="Approved"></asp:ListItem>
                            <asp:ListItem Text="Rejected" Value="Rejected"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="form-group" id="divCategory" runat="server">
                    <label class="col-sm-2">Category<sup class="requirred">*</sup></label>
                    <div class="col-sm-3">
                        <asp:DropDownList runat="server"
                            CssClass="form-control tool-select" ID="ddlCategory">
                            <asp:ListItem Text="Select Category" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Category-A" Value="9000"></asp:ListItem>
                            <asp:ListItem Text="Category-B" Value="6000"></asp:ListItem>
                            <asp:ListItem Text="Category-C" Value="3000"></asp:ListItem>

                        </asp:DropDownList>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">Remarks<sup class="requirred">*</sup></label>
                    <div class="col-sm-8">
                        <asp:TextBox TextMode="MultiLine" Rows="4" Columns="4"
                            runat="server" ID="txtRemarks" CssClass="form-control">
                        </asp:TextBox>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-2"></div>
                    <div class="col-sm-3">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" OnClick="btnSubmit_Click" Text="Submit" />
                    </div>
                </div>
            </div>
        </div>

    </form>
</body>
<script type="text/javascript">
    $("#<%=btnSubmit.ClientID%>").click(function (e) {
        if (!ValidateDropdown('ddlAction', 'Action')) {
            return false;
        }
        if ($('#ddlCategory').is(':visible')) {
            if (!ValidateDropdown('ddlCategory', 'Category')) {
                return false;
            }
        }
        if (!BlankTextBox('txtRemarks', 'Remarks')) {
            return false;
        }
        return true;
    });
</script>
</html>
