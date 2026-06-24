<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="viewAdminComplainPopup.aspx.cs" Inherits="JTDC_UI.CustomerCare.viewAdminComplainPopup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div>
    <div class="table-responsive">
        <div class="form-horizontal">
          <div class="well well-sm custom_color">
        <div class="addTable">
    
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td>Token No</td>
                    <td width="1%">:</td>
                    <td>
                        <asp:Label ID="lblTokenId" runat="server" Text="Label"></asp:Label>
                       </td>
                    
                    <td>Complaint Name</td>
                    
                    <td width="20%" style="width: 0%">:</td>
                    
                    <td width="20%" style="width: 5%">
                        <asp:Label ID="lblComplaintName" runat="server" Text="Label"></asp:Label>
                      </td>
                    
                  </tr>
                   <tr>
                    <td width="20%">Gender</td>
                    <td>:</td>
                    <td>
                        <asp:Label ID="lblGender" runat="server" Text="Label"></asp:Label>
                       </td>
                   
                    <td>Address</td>
                   
                    <td width="20%" style="width: 0%">:</td>
                   
                    <td width="20%" style="width: 5%">
                        <asp:Label ID="lblAddress" runat="server" Text="Label"></asp:Label>
                       </td>
                   
                  </tr>
                     <tr>
                    <td width="20%">Country</td>
                    <td>:</td>
                    <td style="margin-left: 40px">
                        <asp:Label 
                            ID="lblCountry" runat="server" Text="Label"></asp:Label>
                         </td>
                    
                    <td>State</td>
                    
                    <td width="20%" style="width: 0%">:</td>
                    
                    <td width="20%" style="width: 5%">
                        <asp:Label ID="lblState" runat="server" Text="Label"></asp:Label>
                         </td>
                    
                  </tr>
                     <tr>
                    <td width="20%">District</td>
                    <td>:</td>
                    <td><asp:Label ID="lblDistrict" runat="server" 
                            Text="Label"></asp:Label>
                         </td>
                    
                    <td>Phone No.</td>
                    
                    <td width="20%" style="width: 0%">:</td>
                    
                    <td width="20%" style="width: 5%">
                        <asp:Label ID="lblPhone" runat="server" Text="Label"></asp:Label>
                         </td>
                    
                  </tr>
                     <tr>
                    <td>EmailId</td>
                    <td>:</td>
                    <td><asp:Label ID="lblEmailId" runat="server" 
                            Text="Label"></asp:Label>
                         </td>
                    <td>Current Status</td>
                    <td>:</td>
                    <td><asp:Label ID="lblSts" runat="server" 
                            Text="Label"></asp:Label>
                         </td>
                  </tr>
                     <tr>
                    <td>Complaint Date</td>
                    <td>:</td>
                    <td colspan="4">
                        <asp:Label ID="lblComplaintDt" runat="server" 
                            Text="Label"></asp:Label>
                         </td>
                  </tr>
                     <tr>
                    <td>Complaint Category</td>
                    <td>:</td>
                    <td colspan="4" style="margin-left: 40px">
                        <asp:Label ID="lblComplaintCategory" runat="server" Text="Label"></asp:Label>
                         </td>
                  </tr>
                     <tr>
                    <td>Complaint Detail</td>
                    <td>:</td>
                    <td colspan="4" style="margin-left: 40px">
                        <asp:Label ID="lblDetail" runat="server" Text="Label"></asp:Label>
                         </td>
                  </tr>
                     <tr>
                    <td>Status</td>
                    <td>:</td>
                    <td colspan="4">
                        <asp:DropDownList ID="ddlStatus" runat="server" >
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">Discard</asp:ListItem>
                            <asp:ListItem Value="2">Forward</asp:ListItem>
                           <asp:ListItem Value="3">InProgress</asp:ListItem>
                            <asp:ListItem Value="4">Resolved</asp:ListItem>
                        </asp:DropDownList>
                         </td>
                  </tr>
                 
                     <tr>
                    <td valign="top">Remarks</td>
                    <td valign="top">:</td>
                    <td colspan="4">
                        <asp:TextBox ID="txtRemark" runat="server" CssClass="form-control" 
                            MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                            TextMode="MultiLine"></asp:TextBox>
                        <span class="requireed">*</span> (Maximum&nbsp;
                        <asp:Label ID="lblchar3" runat="server" ForeColor="Red" Text="500"></asp:Label>
                        &nbsp; characters allowed)</td>
                  </tr>
                 
                     <tr>
                    <td width="20%" valign="top">Reference Document</td>
                    <td valign="top">:</td>
                    <td width="78%" colspan="4">
                        <asp:FileUpload ID="fuploadDocu"  runat="server" />
                         <asp:Label ID="lblDocu" runat="server" Text=""></asp:Label>
                         <br />
                    <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Size limit is 500KB. Only jpeg,.png,.doc,.xls,.pdf files allowed"></asp:Label>
                         </td>
                   
                  </tr>
                      </table> 
                      <table>
            <tr>
            <td>
            <asp:UpdatePanel ID="updSubmit" runat="server">
            <ContentTemplate>
                <asp:Button ID="btnSubmit" cssClass="btn btn-success btn-sm"  runat="server" 
                    Text="Submit" onclick="btnSubmit_Click" />
                    <asp:Button ID="Button1" runat="server" onclick="Button1_Click" 
                    Text="Button" />
                    </ContentTemplate>
                    <Triggers>
                     <asp:PostBackTrigger ControlID="btnSubmit" />
                     <asp:PostBackTrigger ControlID="Button1" />
                    </Triggers>
             </asp:UpdatePanel>      
            </td>
            </tr>
        </table>    
       
        </div>
        </div>
      </div>
    </div>
    </div>
    </form>
</body>
</html>
