<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="updateTouristPlace.aspx.cs" Inherits="JTDC_UI.TouristPlace.updateTouristPlace" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "View Tourist Information";
    
     printMe = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="top_tab_container">
        <br />
        <br />
        <a class="btn btn-info" href="entryTouristPlace.aspx">Add</a>
        <a class="btn btn-info active" href="#">View</a>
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
                    Select TouristPlace</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                    <asp:DropDownList ID="DropDownList1" runat="server" Width="180px">
                <asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Eco Tourism</asp:ListItem>
                <asp:ListItem>Cruise Tourism</asp:ListItem>
                <asp:ListItem>Mining Tourism</asp:ListItem>
                <asp:ListItem>Heritage Tourism</asp:ListItem>
                <asp:ListItem>Tribal Tourism</asp:ListItem>
                <asp:ListItem>Adventure Tourism</asp:ListItem>
                <asp:ListItem>Religious Tourism</asp:ListItem>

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
                    <th>
                        Photo</th>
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
                    <iframe width="200px" height="200px" src="http://www.youtube.com/v/AyPzM5WK8ys" frameborder="0" allowfullscreen="true"></iframe>
    </td>
                <td>
                   <img src="Images/imgjharkhand1.jpg" height="200px" width="200px" /></td>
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
</asp:Content>
