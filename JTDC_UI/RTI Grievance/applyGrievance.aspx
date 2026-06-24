<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="applyGrievance.aspx.cs" Inherits="JTDC_UI.RTI_Grievance.applyGrievance" %>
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
            <td colspan="6" style="text-align: center">
                Apply Grievance Form</td>
        </tr>
        <tr>
            <td width="20%">
                Applicant Name</td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </td>
            <td width="25%">
                Department Name
            </td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td width="20%">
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
            <td width="20%">
                Title</td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <asp:DropDownList ID="DropDownList1" runat="server" Width="180px">
                </asp:DropDownList>
            </td>
            <td width="25%">
                Description Of Grievance</td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <textarea id="TextArea1" cols="20" name="S1" rows="2"></textarea></td>
        </tr>
        <tr>
            <td width="20%">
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
            <td width="20%">
                Write there any witness</td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <textarea id="TextArea2" cols="20" name="S2" rows="2"></textarea></td>
            <td width="25%">
                How would you like this status to be resolved
            </td>
            <td width="1%">
                &nbsp;</td>
            <td width="30%">
                <textarea id="TextArea3" cols="20" name="S3" rows="2"></textarea></td>
        </tr>
        <tr>
            <td width="20%">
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
