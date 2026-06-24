<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="updateVirtualTour.aspx.cs" Inherits="JTDC_UI.TouristPlace.updateVirtualTour" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="top_tab_container">
            <br />
            <br />
            <a class="btn btn-info" href="uploadVirtualTour.aspx">Add</a>
            <a class="btn btn-info active" href="#">Update</a>
        </div>
    <br />
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Title</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        <asp:ListItem>-- Select --</asp:ListItem>
                        
                    </asp:DropDownList>
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
        </table>
    </div>
    <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="50">
                        SL #</th>
                    <th>
                        Description</th>
                    <th>
                        Video</th>
                    <th class="noPrint" width="70">
                        Edit</th>
                    <th class="noPrint" width="70">
                        Delete</th>
                </tr>
            </thead>
            <tr>
                <td>
                    1</td>
                <td>
                    Eco Tourisim</td>
                <td>
                    Saranda Safari</td>
                <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="addRoomType.aspx" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                </td>
                <td class="noPrint">
    <input class="btn btn-danger btn-sm" name="ctl02" type="submit" 
        value="Delete" /></td>
            </tr>
        </table>
    </div>
    &nbsp;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>
    <br />
</asp:Content>
