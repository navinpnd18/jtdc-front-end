<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="viewEntryOnlineComplain.aspx.cs" Inherits="JTDC_UI.CustomerCare.viewEntryOnlineComplain" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <script type="text/javascript">
         MasterTitle = "Complaint Details";
         
         printMe = true;
        </script>
</head>
<body>
    <form id="form1" runat="server">

    
   
        &nbsp;
       <table border="1" cellpadding="1" cellspacing="1">
          
            <tr>
            <td>
                Enter 
                    Token No</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                    <asp:TextBox ID="TextBox1" PlaceHolder="Token No" runat="server" 
                        CssClass="form-control" Width="180px"></asp:TextBox>
              
                </td>
                <td>
                    &nbsp;</td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
         

        </table>
  
       <div><strong>Complain Details</strong></div>
  <table border="1" cellspacing="1" cellpadding="1" >
               
                  <tr>
                    <td width="40%">Token No</td>
                    <td width="1%">:</td>
                    <td width="20%">20151000004</td>
                    
                  </tr>
                  <tr>
                  <td width="40%">Complaint Name</td>
                    <td width="1%">:</td>
                    <td width="20%">
                    &nbsp;Raghab</td></tr>
                   <tr>
                    <td width="40%">Complaint Catagory</td>
                    <td>:</td>
                    <td width="20%">Inter district related Permit</td>
                   
                  </tr>
                  <tr> <td width="40%">Complaint Detail</td>
                    <td>:</td>
                    <td width="20%">
                    Violation</td></tr>
                  <tr> <td width="40%">Complaint Status</td>
                    <td>:</td>
                    <td width="20%">
                        Closed</td></tr>
                     <tr>
                    <td width="40%">Complaint Date</td>
                    <td>:</td>
                    <td width="40%">10-11-2015</td>
                    
                  </tr>
                 
                     <tr>
                    <td width="40%">Action Taken By</td>
                    <td>:</td>
                    <td>
                        MD-JTDC</td>
                  </tr>
                 
                     <tr>
                    <td width="40%">Remark</td>
                    <td>:</td>
                    <td>
                        Action has been tacken</td>
                  </tr>
                 
                      </table> 
    </form>
</body>
</html>
