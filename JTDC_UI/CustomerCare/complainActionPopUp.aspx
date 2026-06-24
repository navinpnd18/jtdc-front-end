<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="complainActionPopUp.aspx.cs" Inherits="JTDC_UI.CustomerCare.complainActionPopUp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <br />
    <br />
    <br />
    <table class="style1">
        <tr>
            <td width="25%">
                Complaint Catagory
            </td>
            <td width="1%">
                :
            </td>
            <td width="30%">
                Violation</td>
            <td width="25%">
                &nbsp; Gender</td>
            <td width="1%">
                :&nbsp;
            </td>
            <td>
                Male&nbsp;
            </td>
        </tr>
        <tr>
            <td width="25%">
                &nbsp;
            </td>
            <td width="1%">
                &nbsp;
            </td>
            <td width="30%">
                &nbsp;
            </td>
            <td width="25%">
                &nbsp;
            </td>
            <td width="1%">
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td width="25%">
                Date</td>
            <td width="1%">
                :</td>
            <td width="30%">
                12-11-2015</td>
            <td width="25%">
                Address</td>
            <td width="1%">
                :</td>
            <td>
                Bhubaneswar,Khurdha,Odisha</td>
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
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td width="25%">
                Name
            </td>
            <td width="1%">
                :
            </td>
            <td width="30%">
                Rahul Mahajan</td>
            <td width="25%">
                LandMark</td>
            <td width="1%">
                :</td>
            <td>
                Behind Ram Mandir,2 kilometer away from Banibihar</td>
        </tr>
        <tr>
            <td width="25%">
                &nbsp;
            </td>
            <td width="1%">
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td width="25%">
                Email
            </td>
            <td width="1%">
                :
            </td>
            <td>
                rahul.mohajan@yahoo.com</td>
            <td>
                Enter Complain Details in Brief</td>
            <td>
                :&nbsp;
            </td>
            <td>
                Timing Violation</td>
        </tr>
        <tr>
            <td width="25%">
                &nbsp;
            </td>
            <td width="1%">
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td width="25%">
                Status</td>
            <td width="1%">
                :</td>
            <td>
                <asp:DropDownList ID="DropDownList1" runat="server" Width="180px">
                 <asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Discard</asp:ListItem>
                <asp:ListItem>Forward</asp:ListItem>
                <asp:ListItem>InProgress</asp:ListItem>
                <asp:ListItem>Resolved</asp:ListItem>
                </asp:DropDownList>
&nbsp;</td>
            <td>
                &nbsp; Remark</td>
            <td>
&nbsp;:</td>
            <td>
                <textarea id="TextArea1" cols="20" name="S1" rows="2"></textarea></td>
        </tr>
        <tr>
            <td width="25%">
                &nbsp;
            </td>
            <td width="1%">
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td width="25%">
                Reference</td>
            <td width="1%">
                :</td>
            <td>
                <asp:DropDownList ID="DropDownList2" runat="server" Width="180px">
                   <asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Principal Secretary</asp:ListItem>
                <asp:ListItem>Asst Secretary</asp:ListItem>
                <asp:ListItem>Asst Director</asp:ListItem>
                <asp:ListItem>Director</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                Documents</td>
            <td>
                :</td>
            <td>
                <asp:FileUpload ID="FileUpload1" runat="server" />
            </td>
        </tr>
        <tr>
            <td width="25%">
                &nbsp;</td>
            <td width="1%">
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
                &nbsp;
            </td>
            <td>
                <asp:Button ID="Button2" runat="server" Text="Cancel" />
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
    </table>
</asp:Content>
