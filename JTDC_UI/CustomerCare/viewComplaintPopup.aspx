<%@ page language="C#" autoeventwireup="true" inherits="viewComplaintPopup" CodeFile="viewComplaintPopup.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>Complaint Details</title>
     <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <style type="text/css">
        body
        {
            font-family: Arial;
            font-size: 10pt;
            margin-top: 2;
        }
        .modalBackground
        {
            background-color: Black;
        }
        .modalPopup
        {
            background-color: #FFFFFF;
            width: 400px;
            height: 150px;
            border: 3px solid #ec4444;
            border-radius: 12px;
            padding: 0;
        }
        .modalPopup .header
        {
            background-color: #ec4444;
            height: 30px;
            color: White;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border-top-left-radius: 6px;
            border-top-right-radius: 6px;
            padding-top: 0px;
            margin-top: 0;
        }
        .modalPopup .body
        {
            padding: 10px;
            min-height: 50px;
            text-align: center;
            font-weight: bold;
        }
        .modalPopup .footer
        {
            padding: 0px;
        }
        .modalPopup .yes, .modalPopup .no
        {
            height: 23px;
            color: White;
            line-height: 23px;
            text-align: center;
            font-weight: bold;
            cursor: pointer;
            border-radius: 4px;
        }
        .modalPopup .yes
        {
            background-color: #ec4444;
            border: 1px solid #0DA9D0;
        }
        .modalPopup .no
        {
            background-color: #ec4444;
            border: 1px solid #5C5C5C;
        }
    </style>
   <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
<![endif]-->
    <!-- bootstrap & fontawesome -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet'/>
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>

      <script type="text/javascript">

          function FileValue() {
             
              $('#DownloadLnk_Attached').hide();

          }



          function pageLoad() {
              $('#DownloadLnk_Attached').show();
          }


</script>
</head>
<body>
     <form id="form1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
  <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print" 
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>
    <br />
    <br />
    <div class="table-responsive">
        <div class="form-horizontal">
         
        <div class="addTable">
    
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td width="20%">Token No</td>
                    <td width="1%">:</td>
                    <td width="30%">
                        <asp:Label ID="lblTokenId" runat="server" Text="Label"></asp:Label>
                       </td>
                    
                    <td width="20%">Complaint Date</td>
                    
                    <td width="20%" style="width: 0%">:</td>
                    
                    <td width="40%">
                        <asp:Label ID="lblComplaintDt" runat="server" 
                            Text="Label"></asp:Label>
                      </td>
                    
                  </tr>
                   <tr>
                    <td width="20%">Complainant Name</td>
                    <td>:</td>
                    <td>
                        <asp:Label ID="lblComplaintName" runat="server" Text="Label"></asp:Label>
                       </td>
                   
                    <td>Gender</td>
                   
                    <td width="20%" style="width: 0%">:</td>
                   
                    <td width="20%" style="width: 5%">
                        <asp:Label ID="lblGender" runat="server" Text="Label"></asp:Label>
                       </td>
                   
                  </tr>
                     <tr>
                    <td width="20%">Address</td>
                    <td>:</td>
                    <td style="margin-left: 40px">
                        <asp:Label ID="lblAddress" runat="server" Text="Label"></asp:Label>
                         </td>
                    
                    <td>State</td>
                    
                    <td width="20%" style="width: 0%">:</td>
                    
                    <td width="20%" style="width: 5%">
                        <asp:Label ID="lblState" runat="server" Text="Label"></asp:Label>
                         </td>
                    
                  </tr>
                     <tr>
                    <td width="20%">EmailId</td>
                    <td>:</td>
                    <td><asp:Label ID="lblEmailId" runat="server" 
                            Text="Label"></asp:Label>
                         </td>
                    
                    <td>Phone No.</td>
                    
                    <td width="20%" style="width: 0%">:</td>
                    
                    <td width="20%" style="width: 5%">
                        <asp:Label ID="lblPhone" runat="server" Text="Label"></asp:Label>
                         </td>
                    
                  </tr>
                     <tr>
                    <td>Complaint Category</td>
                    <td>:</td>
                    <td>
                        <asp:Label ID="lblComplaintCategory" runat="server" Text="Label"></asp:Label>
                         </td>
                    <td>Current Status</td>
                    <td>:</td>
                    <td><asp:Label ID="lblSts" runat="server" 
                            Text="Label"></asp:Label>
                         </td>
                  </tr>
                     <tr>
                    <td>Complaint Detail</td>
                    <td>:</td>
                    <td>
                        <asp:Label ID="lblDetail" runat="server" Text="Label"></asp:Label>
                         </td>
                    <td>
                        Attached&nbsp;Document </td>
                    <td>
                        :</td>
                    <td>
                       <%-- <div id="divDoc" runat="server">
                            <a class="btn btn-xs bigger btn-info" id="anchView" runat="server"  target="_blank"
                                title="View Document"></a>
                        </div>--%>
                        
                         <asp:LinkButton ID="DownloadLnk_Attached" OnClick="DownloadLnk_Attached_Click" 
                                        class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
                        </td>
                  </tr>
                      </table> 
                   
        </div>
        </div>
      </div>
    
    </form>
</body>
</html>
