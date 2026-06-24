<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="placeWiseImGallery.aspx.cs" Inherits="JTDC_UI.TouristPlace.placeWiseImGallery" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
  <%--  <br />
    <br />
    <br />
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>

--%>
    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                        Select Place</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" 
                       >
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
    <br />
    <h4 id="H1" class="modal-title">
        &nbsp;Photo:</h4>
    <br />
    <div  style="width:800px; margin-left:200px">
    <img src="Images/Hirani Fallsimgjharkhand1.jpg" height="180px" width="180px" />
    <img src="Images/imgjharkhand1.jpg" height="180px" width="180px" />
    <img src="Images/imgjharkhand2.jpg" height="180px" width="180px" />
    <br />
    <img src="Images/imgjharkhand3.jpeg" height="180px" width="180px" />
    <img src="Images/Jharkhandi_Dham.jpg" height="180px" width="180px" />
    <img src="Images/RajrappaTemple.JPG" height="180px" width="180px" />
    </div>
    <table class="style1">
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
</asp:Content>
