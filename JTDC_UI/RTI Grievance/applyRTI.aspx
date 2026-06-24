<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="applyRTI.aspx.cs" Inherits="JTDC_UI.RTI_Grievance.applyRTI" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <table class="style1">
        <tr>
            <td width="25%">
                Applicant Name</td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </td>
            <td width="25%">
                Address</td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            </td>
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
                Country</td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <asp:DropDownList ID="DropDownList1" runat="server" Width="180px">
                </asp:DropDownList>
            </td>
            <td width="25%">
                State
            </td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <asp:DropDownList ID="DropDownList2" runat="server" Width="180px">
                </asp:DropDownList>
            </td>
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
                Email Id</td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
            </td>
            <td width="25%">
                Citizen ship</td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <asp:DropDownList ID="DropDownList3" runat="server" Width="180px">
                </asp:DropDownList>
            </td>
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
            <td>
                Information Required</td>
            <td>
                &nbsp;</td>
            <td>
                <textarea id="TextArea1" cols="20" name="S1" rows="2"></textarea></td>
            <td>
                Supporting Document</td>
            <td>
                &nbsp;</td>
            <td>
                <asp:FileUpload ID="FileUpload1" runat="server" />
            </td>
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
        <tr>
            <td>
                Amount To Diposite (postal stamp)</td>
            <td>
                &nbsp;</td>
            <td>
                <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
            </td>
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
        <tr>
            <td>
                <asp:Button ID="Button1" runat="server" Text="Submit" />
            </td>
            <td>
                &nbsp;</td>
            <td>
                <asp:Button ID="Button2" runat="server" Text="Cancel" />
            </td>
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
