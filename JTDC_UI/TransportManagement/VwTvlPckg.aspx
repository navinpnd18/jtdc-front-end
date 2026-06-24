<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="VwTvlPckg, App_Web_vwtvlpckg.aspx.77f6ee84" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   <script type="text/javascript">
       MasterTitle = "View Vehicle Package";
       printMe = true;
       backMe = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   
    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Select Package</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        <asp:ListItem>-- All --</asp:ListItem>
                        <asp:ListItem>Netarhat Tour</asp:ListItem>
                        <asp:ListItem>Deoghar Tour</asp:ListItem>
                        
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
                        Package Name</th>
                    <th width="20%">
                        Description</th>
                    <th width="15%">
                        Bus Included</th>
                   
                    <th>
                        Price</th>
                    <th class="noPrint" width="70">
                        Edit</th>
                   
                </tr>
            </thead>
            <tr>
                <td>


                    1</td>
                <td>
                    Netrahat Tour</td>
                <td>
                   Ranchi-Netarhat-Betla-Ranchi....<asp:LinkButton 
                        ID="LinkButton1" runat="server" >More</asp:LinkButton>
                </td>
          <td>
                    DFtytg657</td>
               
                <td>
                10899</td>
                <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="addRoomType.aspx" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                </td>
                
            </tr>
            <tr>
                <td>


                    2</td>
                <td>
                    Deoghar Tour</td>
                <td>
                   Ranchi-Netarhat-Betla-Ranchi....<asp:LinkButton 
                        ID="LinkButton2" runat="server" >More</asp:LinkButton>
                </td>
          <td>
                    DFtytg657</td>
               
                <td>
                10899</td>
                <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="addRoomType.aspx" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                </td>
                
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
