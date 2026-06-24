<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="applyRTI.aspx.cs" Inherits="JTDC_UI.CustomerCare.applyRTI" %>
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
                Applicant Name</td>
                <td width="1%">
                    :</td>
                <td width="30%">
                 
                <asp:TextBox ID="TextBox13"  CssClass="form-control" runat="server"></asp:TextBox>
              
                    <span class="requireed">*</span></td>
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
                &nbsp;Email Id</td>
                <td width="1%">
                    :</td>
                <td>
                 
                    <span class="requireed">
                 
                                 
                <asp:TextBox ID="TextBox11" runat="server" CssClass="form-control date-picker" 
                    data-date-format="dd-M-yyyy"></asp:TextBox>
              
                    *</span></td>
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
                Mobile</td>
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
                Address</td>
                <td width="1%">
                    :</td>
                <td>
                 
                    <asp:TextBox ID="txtAddress10" runat="server" CssClass="form-control" 
                        MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                        TextMode="MultiLine"></asp:TextBox>
                    <span class="requireed">*</span> (Maximum&nbsp;
                    <asp:Label ID="lblchar10" runat="server" ForeColor="Red" Text="500"></asp:Label>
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
            <tr>
                <td width="25%">
                    Tittle</td>
                <td width="1%">
                    :</td>
                <td>
                 
                                 
                    <span class="requireed">
                 
                                 
                <asp:TextBox ID="TextBox14" runat="server" CssClass="form-control date-picker" 
                    data-date-format="dd-M-yyyy"></asp:TextBox>
              
                    </span></td>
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
                Information Required</td>
                <td width="1%">
                    :</td>
                <td>
                    <asp:TextBox ID="txtAddress9" runat="server" CssClass="form-control" 
                        MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                        TextMode="MultiLine"></asp:TextBox>
                    <span class="requireed">*</span> (Maximum&nbsp;
                    <asp:Label ID="lblchar9" runat="server" ForeColor="Red" Text="500"></asp:Label>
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
            <tr>
                <td width="25%">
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
                </td>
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
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td width="25%">
                View RTI GuidLine
                </td>
                <td width="1%">
                    &nbsp;</td>
                <td>
                    <asp:LinkButton ID="LinkButton1" runat="server">Link To DownLoad</asp:LinkButton> </td>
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
    </div>







<div class="searchTable">
        </div>
</asp:Content>
