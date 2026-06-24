<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="viewAppliedRTI.aspx.cs" Inherits="JTDC_UI.CustomerCare.viewAppliedRTI" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <script type="text/javascript">
         MasterTitle = " View RTI ";
     
         printMe = true;
        </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <table border="1" cellspacing="1" cellpadding="1">
            <tr>
                <td width="25%">
                    Token No</td>
                <td width="1%">
                    :</td>
                <td width="30%">
                 
                <asp:TextBox ID="TextBox13"  CssClass="form-control" runat="server" Width="180px"></asp:TextBox>
              
                    <span class="requireed">*</span>                <asp:Button ID="Button4" runat="server" class="btn btn-success btn-sm"  Text="View" />
            </td>
            </tr>
            <tr>
                <td width="25%">
                Apply
                Date</td>
                <td width="1%">
                    :</td>
                <td>
                 
                    10-11-2015<span class="requireed">&nbsp;</span></td>
            </tr>
            <tr>
                <td width="25%">
                Applicant Details
            </td>
                <td width="1%">
                    :</td>
                <td>
                 
                    Rahul Mahajan</td>
            </tr>
            <tr>
                <td width="25%">
                Status</td>
                <td width="1%">
                    :</td>
                <td>
                 
                    Pending</td>
            </tr>
            <tr>
                <td width="25%">
                Information</td>
                <td width="1%">
                    :</td>
                <td>
                    Regarding tourist place</td>
            </tr>
            <tr>
                <td width="25%" colspan="3">
                    Do not 
                    get reply?Submit first appeal:-<table border="0" cellspacing="0">
                        <colgroup width="141">
                        </colgroup>
                        <tr>
                            <td width="40%" >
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
                        </tr>
                        <tr>
                            <td width="40%" >
                               You can submit first appeal if the information is not 
                                sent within a period of 30 days from the receipt of the RTI application</td>
                        </tr>
                    </table>
                </td>
            </tr>
            </table>
    </div>
    
    </form>
</body>
</html>
