<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="entryScheme.aspx.cs" Inherits="JTDC_UI.TouristPlace.entryScheme" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

    <div class="addTable table-responsive">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td colspan="8" style="text-align: center" valign="middle">
                    Tourist Scheme Entry</td>
            </tr>
            <tr>
                <td colspan="8">
                    &nbsp;</td>
            </tr>
            <tr>
                <td colspan="1" width="25%">
                    From Date</td>
                <td>
                    :</td>
                <td width="30%">
                    <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control"></asp:TextBox>
                    <span class="requireed">*</span></td>
                <td>
                </td>
                <td width="25%">
                    To Date</td>
                <td>
                    :</td>
                <td width="30%">
                    <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control"></asp:TextBox>
                    <span class="requireed">*</span></td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    :</td>
                <td>
                    &nbsp;</td>
                <td>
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
                <td>
                    Description</td>
                <td>
                    :</td>
                <td>
                    <asp:TextBox ID="TextBox20" runat="server" CssClass="form-control" 
                        MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                        TextMode="MultiLine"></asp:TextBox>
                    <span class="requireed">*</span> (Maximum&nbsp;
                    <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="500"></asp:Label>
                    &nbsp; characters allowed) <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td colspan="1" width="25%">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
                <td width="30%">
                    &nbsp;</td>
                <td>
                </td>
                <td width="25%">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
                <td width="30%">
                    &nbsp;</td>
                </tr>
            <tr>
                <td colspan="7" style="width: 55%; text-align: center;" width="25%">
                    <asp:Button ID="Submit" runat="server" cssClass="btn btn-success btn-sm" 
                        Text="Submit" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Reset" runat="server" cssClass="btn btn-danger btn-sm" 
                        Text="Reset" />
                </td>
                </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
            </tr>
        </table>
    </div>

</asp:Content>
