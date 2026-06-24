<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Success.aspx.cs" Inherits="Success" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Transaction Success</title>
            <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
        <script type="text/javascript" data-cfasync="false" src="<%=Page.ResolveUrl("~/JS/jquery-3.4.1.min.js")%>"></script>

    <!------ Include the above in your HEAD tag ---------->
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="row text-center">
                <div class="col-sm-6 col-sm-offset-3">
                    <br/>
                    <br/>
                    <h2 style="color: #0fad00">Payment Success</h2>
                    <img src="../registration/images/check-circle.gif" />
                    <h3><%=msName %></h3>
                    <p style="font-size: 20px; color: #5C5C5C;">
                        We have sent you an email <%=msEmail %> with your details Please go to your above email.
                    </p>
                     <asp:Button runat="server" ID="btnGenCert"  class="btn btn-primary" Text="Download Certificate" OnClick="btnGenCert_Click" />
                    <a href="http://jharkhandtourism.gov.in/" class="btn btn-success" runat="server" id="PageRedirect">Go to Home Page</a>
                    <br/>
                    <br/>
                </div>

            </div>
        </div>
    </form>
</body>
</html>
