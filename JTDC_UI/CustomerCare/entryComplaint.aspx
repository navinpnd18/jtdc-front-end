<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeBehind="entryComplaint.aspx.cs" Inherits="JTDC_UI.CustomerCare.entryComplaint" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

  <div class="clearfix"></div>
     <div class="clearfix"></div>
   

    <div class="searchTable">
        <table class="style1">
            <tr>
                <td width="25%">
                Complaint Catagory</td>
                <td width="1%">
                    :</td>
                <td width="30%">
                 
                    <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control" >
                        <asp:ListItem>--Select--</asp:ListItem>
                         <asp:ListItem>Inter District related Permit</asp:ListItem>
                    </asp:DropDownList>
              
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
                    Gender</td>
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
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td width="25%">
                Name
                </td>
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
            <tr>
                <td width="25%">
                LandMark</td>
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
                Email
                </td>
                <td width="1%">
                    :</td>
                <td>
                 
                <asp:TextBox ID="TextBox13" runat="server" CssClass="form-control date-picker" 
                    data-date-format="dd-M-yyyy"></asp:TextBox>
              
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
                    Phone No</td>
                <td width="1%">
                    :</td>
                <td>
                 
                <asp:TextBox ID="TextBox14" runat="server" CssClass="form-control date-picker" 
                    data-date-format="dd-M-yyyy"></asp:TextBox>
              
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
                    Enter Complain Details in Brie</td>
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
                    Upload Document</td>
                <td width="1%">
                    :</td>
                <td>
                 
                <asp:FileUpload ID="FileUpload3" CssClass="form-control" runat="server" />
              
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
    <br />
    <br />
        
                          
</asp:Content>
