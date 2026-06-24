<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PopupWindow.aspx.cs" Inherits="Registration_PopupWindow" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Registration/js/jquery.min.js"></script>
    <script src="../Registration/js/pdfobject.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="pdf" style="width: 100%; height: 600px"></div>
    </form>
</body>
<script type="text/javascript">
    $(document).ready(function () {
        //this.setAttribute("class", "hidden");

        var options = {
            pdfOpenParams: {
                pagemode: "bookmarks",
                navpanes: 0,
                toolbar: 0,
                statusbar: 0,
                width: "100%",
                height: "100%",
                view: "FitH"
            }
        };

        var myPDF = PDFObject.embed('<%=msPath%>', "#pdf", options);

        //var el = document.querySelector("#results");
        //el.setAttribute("class", (myPDF) ? "success" : "fail");
        //el.innerHTML = (myPDF) ? "PDFObject successfully added an &lt;embed> element to the page!" : "Uh-oh, the embed didn't work.";
    });
</script>
</html>
