<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="uploadVirtualTour.aspx.cs" Inherits="JTDC_UI.TouristPlace.uploadVirtualTour" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
    .style1
    {
        width: 100%;
    }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="top_tab_container">
        <br />
        <br />
        <a class="btn btn-info" href="#">Add</a>
        <a class="btn btn-info active" href="updateVirtualTour.aspx">Update</a>
    </div>
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
    <br />
    <br />
    <br />
    <table class="style1">
    <tr>
        <td width="25%">
            Title</td>
        <td width="1%">
            :</td>
        <td width="30%">
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        </td>
        <td width="25%">
            &nbsp;</td>
        <td width="1%">
            &nbsp;</td>
        <td width="30%">
            &nbsp;</td>
    </tr>
    <tr>
        <td width="25%">
            Description</td>
        <td width="1%">
            :</td>
        <td width="30%">
            <textarea id="TextArea1" cols="20" name="S1" rows="2"></textarea></td>
        <td width="25%">
            &nbsp;</td>
        <td width="1%">
            &nbsp;</td>
        <td width="30%">
            &nbsp;</td>
    </tr>
    <tr>
        <td width="25%">
            Upload Video</td>
        <td width="1%">
            :</td>
        <td width="30%">
            <asp:FileUpload ID="FileUpload1" runat="server" />
        </td>
        <td width="25%">
            &nbsp;</td>
        <td width="1%">
            &nbsp;</td>
        <td width="30%">
            &nbsp;</td>
    </tr>
    <tr>
        <td width="25%">
            &nbsp;</td>
        <td width="1%">
            &nbsp;</td>
        <td width="30%">
            &nbsp;</td>
        <td width="25%">
            &nbsp;</td>
        <td width="1%">
            &nbsp;</td>
        <td width="30%">
            &nbsp;</td>
    </tr>
    <tr>
        <td width="25%">
            <asp:Button ID="Button1" runat="server" Text="Add" />
        </td>
        <td width="1%">
            &nbsp;</td>
        <td width="30%">
            <asp:Button ID="Button2" runat="server" Text="cancel" />
        </td>
        <td width="25%">
            &nbsp;</td>
        <td width="1%">
            &nbsp;</td>
        <td width="30%">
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
