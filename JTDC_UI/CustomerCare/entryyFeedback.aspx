<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="entryyFeedback.aspx.cs" Inherits="JTDC_UI.CustomerCare.report" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <script type="text/javascript">
         MasterTitle = "Entry FeedBack";
         indicate = true;
         printMe = true;
        </script>

</head>
<body>
    <form id="form1" runat="server">
    <div>
    <div><strong> Feedback Entry</strong></div>
   <div class="searchTable">
    <table border="1" cellspacing="1" cellpadding="1">
        <tr>
            <td width="25%">
                Name</td>
            <td width="1%">
                :</td>
            <td width="30%">
                <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server" Width="180px"></asp:TextBox>
                <span class="requireed">*</span></td>
        </tr>
        <tr>
            <td width="25%">
                Email</td>
            <td width="1%">
                :</td>
            <td>
                <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control" Width="180px"></asp:TextBox>
                <span class="requireed">*</span></td>
        </tr>
        <tr>
            <td width="25%">
                Date</td>
            <td width="1%">
                :</td>
            <td>
                 <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy" PlaceHolder="DD-MM-YYYY" Width="180px"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div></td>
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
                    TextMode="MultiLine" Width="180px"></asp:TextBox>
                <span class="requireed">*</span> (Maximum&nbsp;
                <asp:Label ID="lblchar3" runat="server" ForeColor="Red" Text="500"></asp:Label>
                &nbsp; characters allowed)</td>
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

    </div>
    </form>
</body>
</html>
