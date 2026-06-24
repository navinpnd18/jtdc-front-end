<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="entryFeedback.aspx.cs" Inherits="JTDC_UI.CustomerCare.entryFeedback" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">

        .style1
        {
            width: 100%;
        }
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <br />
    <br />

    <div class="searchTable">
    <table class="style1">
        <tr>
            <td width="25%">
                Name</td>
            <td width="1%">
                :</td>
            <td width="30%">
                <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server"></asp:TextBox>
                <span class="requireed">*</span></td>
            <td width="25%">
                &nbsp;</td>
            <td width="1%">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td width="25%">
                Email</td>
            <td width="1%">
                :</td>
            <td>
                <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control"></asp:TextBox>
                <span class="requireed">*</span></td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td width="25%">
                Date</td>
            <td width="1%">
                :</td>
            <td>
                <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div></td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td width="25%">
                Feedback
                Description </td>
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
        </tr>
        </table>
                                   <table>
            <tr>
            <td></td>
            <td width="10" align="center"></td>
            <td>
                <asp:Button ID="Button5" cssClass="btn btn-success btn-sm" runat="server" 
                    Text="Submit" />
                      <asp:Button ID="Button6" cssClass="btn btn-danger btn-sm" runat="server" 
                    Text="Reset" />
            </td>
            </tr>
        </table>
        
                  
    </div>
</asp:Content>
