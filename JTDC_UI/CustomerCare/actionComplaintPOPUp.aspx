<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="actionComplaintPOPUp.aspx.cs" Inherits="JTDC_UI.CustomerCare.actionComplaintPOPUp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="addTable table-responsive"><br />
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td>Token No</td>
                    <td>:</td>
                    <td>20151000004</td>
                    <td>Registration&nbsp; Date</td>
                    <td>:</td>
                    <td>
                    10-11-2015 </td>
                  </tr>
                   <tr>
                    <td>Complaint Name</td>
                    <td>:</td>
                    <td>Raghab</td>
                    <td>Location</td>
                    <td>:</td>
                    <td>
                        &nbsp;Cuttack</td>
                  </tr>
                     <tr>
                    <td>Complaint Catagory</td>
                    <td>::</td>
                    <td>Inter district related Permit</td>
                    <td>Complaint Subcatagory</td>
                    <td>:</td>
                    <td>
                        Timing Violation </td>
                  </tr>
                     <tr>
                    <td>Current Status</td>
                    <td>:</td>
                    <td>Open New</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>
                        &nbsp;</td>
                  </tr>
                     <tr>
                    <td>Status</td>
                    <td>:</td>
                    <td>
                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                            <asp:ListItem>--Select--</asp:ListItem>
                            <asp:ListItem>Discard</asp:ListItem>
                            <asp:ListItem>Forward</asp:ListItem>
                           
                        </asp:DropDownList>
                         </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>
                    &nbsp;</td>
                  </tr>
                 
                     <tr>
                    <td>Remarks</td>
                    <td>:</td>
                    <td>
                        <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control">
                            <asp:ListItem>--Select User Name--</asp:ListItem>
                            <asp:ListItem>adminSTAOdisha</asp:ListItem>
                            <asp:ListItem>PrincipaldistRTOKhurdha</asp:ListItem>
                            <asp:ListItem>Research misconduct</asp:ListItem>
                            <asp:ListItem>Asst.SecretaryOdisha</asp:ListItem>
                           
                        </asp:DropDownList>
                         </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>
                    &nbsp;</td>
                  </tr>
                 
                     <tr>
                    <td>Reference Document</td>
                    <td>:</td>
                    <td>
                        <asp:FileUpload ID="FileUpload1" CssClass="form-control" runat="server" />
                         <br />
                    <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Only .jpeg,.jpg,.png,.gif,.doc,.xls,.pdf files allowed"></asp:Label>
                         </td>
                   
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
