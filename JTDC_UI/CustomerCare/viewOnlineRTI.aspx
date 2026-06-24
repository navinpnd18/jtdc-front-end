<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="viewOnlineRTI.aspx.cs" Inherits="JTDC_UI.CustomerCare.viewOnlineRTI" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">

        .style1
        {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="clearfix"></div>
     <div class="clearfix"></div>
   

    <div class="searchTable">
        <table class="style1">
            <tr>
                <td width="25%">
                Application No</td>
                <td width="1%">
                    :</td>
                <td width="30%">
                 
                <asp:TextBox ID="TextBox13"  CssClass="form-control" runat="server"></asp:TextBox>
              
                    <span class="requireed">*</span>                <a href="#" data-toggle="modal" data-target="#myModaltakeAction"><asp:Button ID="Button4" runat="server" class="btn btn-success btn-sm"  Text="View" /></a>
            </td>
                <td width="25%">
                    &nbsp;</td>
                <td width="1%">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td width="25%">
                Apply
                Date</td>
                <td width="1%">
                    :</td>
                <td>
                 
                <asp:RadioButtonList ID="RadioButtonList3" runat="server" CssClass="form-control" 
                        RepeatDirection="Horizontal">
                <asp:ListItem Selected="" >Male</asp:ListItem>
                <asp:ListItem>FeMale</asp:ListItem>
                </asp:RadioButtonList>
              
                    <span class="requireed">*</span></td>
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
                <td width="25%">
                Applicant Details
            </td>
                <td width="1%">
                    :</td>
                <td>
                 
                    <asp:TextBox ID="TextBox11" runat="server" CssClass="form-control date-picker" 
                        data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="requireed">*</span></td>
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
                <td width="25%">
                Status</td>
                <td width="1%">
                    :</td>
                <td>
                 
                <asp:TextBox ID="TextBox12"  CssClass="form-control" runat="server"></asp:TextBox>
              
                </td>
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
                <td width="25%">
                Information</td>
                <td width="1%">
                    :</td>
                <td>
                    <asp:TextBox ID="txtAddress3" runat="server" CssClass="form-control" 
                        MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                        TextMode="MultiLine"></asp:TextBox>
                    <span class="requireed">*</span> (Maximum&nbsp;
                    <asp:Label ID="lblchar3" runat="server" ForeColor="Red" Text="500"></asp:Label>
                    &nbsp; characters allowed)</td>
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
        <table>
            <tr>
                <td>
                </td>
                <td align="center" width="10">
                </td>
                <td>
                    <asp:Button ID="Button7" runat="server" cssClass="btn btn-success btn-sm" 
                        Text="Submit" />
                    <asp:Button ID="Button8" runat="server" cssClass="btn btn-danger btn-sm" 
                        Text="Reset" />
                </td>
            </tr>
        </table>
    </div>






    </asp:Content>
