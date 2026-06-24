<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="placewiseVideoGallery.aspx.cs" Inherits="JTDC_UI.TouristPlace.placewiseVideoGallery" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
    </style>

    <script type="text/javascript">
  window.onload = function() {
    var videos = document.querySelectorAll(".thumbnail");
    for (var i = 0; i < videos.length; i++) {
        videos[i].addEventListener('click', clickHandler, false);
    };

  function clickHandler(el) {
    var mainVideo = document.getElementById("mainVideo");
    mainVideo.src = el.srcElement.currentSrc;
  }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <%--<br />
    <br />
    <br />
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>

--%>
    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                        Select Place</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" 
                       >
                        <asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Eco Tourism</asp:ListItem>
                <asp:ListItem>Cruise Tourism</asp:ListItem>
                <asp:ListItem>Mining Tourism</asp:ListItem>
                <asp:ListItem>Heritage Tourism</asp:ListItem>
                <asp:ListItem>Tribal Tourism</asp:ListItem>
                <asp:ListItem>Adventure Tourism</asp:ListItem>
                <asp:ListItem>Religious Tourism</asp:ListItem>
                    </asp:DropDownList>
              
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
        </table>
    </div>
    <br />
    <h4 id="H1" class="modal-title">
        &nbsp;Video:</h4>
    <iframe width="200px" height="200px" src="http://www.youtube.com/v/AyPzM5WK8ys" frameborder="0" allowfullscreen="true"></iframe>    <iframe width="200px" height="200px" src="http://www.youtube.com/v/AyPzM5WK8ys" frameborder="0" allowfullscreen="true"></iframe>      
    <iframe width="200px" height="200px" src="http://www.youtube.com/v/AyPzM5WK8ys" frameborder="0" allowfullscreen="true"></iframe>     <iframe width="200px" height="200px" src="http://www.youtube.com/v/AyPzM5WK8ys" frameborder="0" allowfullscreen="true"></iframe>
    <br />
    <br />
    <br />

    

  <%-- <div>  
   <iframe  title="Jhadkhand Tourisim" width="1000"  height="750" src="Jharkhand Tourism- Pahari Baba Shiv Mandir,Ranchi.mp4" frameborder="0"  ></iframe>
   </div>
--%>

   <%--<video class="thumbnail" width=100 height=100>
    <source src="Jharkhand Tourism- Pahari Baba Shiv Mandir,Ranchi.mp4" type="video/mp4">
  
    </video>
--%>
    <%--<object type="application/x-vlc-plugin" 
                id="vlc" 
                width="720"
                height="548" 
                classid="clsid:9BE31822-FDAD-461B-AD51-BE1D1C159921" >
                <param name="MRL" 
                    value="aa.mp4" />
                <param name="volume" value="50" />
            
            </object>--%>

            <%--<object width="720"
                height="548" type="application/x-vlc-plugin" >
            <param  name="src"   value="https://www.youtube.com/watch?v=vyOWIahz-y4&list=PLHGJFOxCJ5Ixe4S2BlS1YW1657m4BIu82&index=9"/>
            <embeded ></embeded>
            </object>--%>

    <table class="style1">
        <tr>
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
            <td>
                &nbsp;</td>
        </tr>
        <tr>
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
            <td>
                &nbsp;</td>
        </tr>
    </table>

</asp:Content>
