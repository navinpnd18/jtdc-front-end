<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="reportOnCatagoryWiseTouristPlaces.aspx.cs" Inherits="JTDC_UI.TouristPlace.reportOnCatagoryWiseTouristPlaces" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "Tourist Report";
    
     printMe = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   <%-- <div class="top_tab_container">
        <br />
        <br />
        <br />
        <br />
    </div>
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
--%>

    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Select&nbsp; Catagory</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                    <asp:DropDownList ID="DropDownList1" runat="server" Width="180px">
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
    <h4 id="H1" class="modal-title">
        &nbsp;Place Name :</h4>
    Hundru Falls
    <br />
    &nbsp;<h4 id="H2" class="modal-title">
    Place Description:</h4>
    <br />
    <strong style="padding: 0px; margin: 0px; outline: none; list-style: none; border: 0px none; color: rgb(51, 51, 51); font-family: 'Open Sans'; font-size: 16px; font-style: normal; font-variant: normal; letter-spacing: normal; line-height: 24px; orphans: auto; text-align: start; text-indent: 0px; text-transform: none; white-space: normal; widows: 1; word-spacing: 0px; -webkit-text-stroke-width: 0px; background-color: rgb(255, 255, 255);">
    Ranchi</strong> the capital of Jharkhand, is rightly called the City of 
    Waterfalls. Blessed with the best of nature, Ranchi captivates your soul with 
    authority. It is so rich in mineral resources that it is also called as the 
    ‘Manchester of the East’. Here are the top attractions in Ranchi.&nbsp;&nbsp; 
    .........................
    <asp:LinkButton ID="LinkButton1" runat="server">Continue</asp:LinkButton>
    <br />
    <br />
    <h4 id="H3" class="modal-title">
    Photo:</h4>
    <br />
    <br />
    &nbsp;&nbsp;
    <img height="180px" src="Images/Hirani%20Fallsimgjharkhand1.jpg" 
        width="180px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <img height="180px" src="Images/Hirni_Falls.jpg" 
        width="180px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;   <img height="180px" src="Images/Ranchi-422160_3.JPG" 
        width="180px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <img height="180px" src="Images/2217.jpg" 
        width="180px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
    <br />
    <h4 id="H4" class="modal-title">
    Video:</h4>
    <h4 id="H5" class="modal-title">
     Contact details:</h4>
        Ph: +91 490 2413160<br />
    <h4 id="H6" class="modal-title">
   Getting there
   Nearest railway station: Thalassery about 55 km away 
   Nearest airport: Calicut International Airport, about 96 km from Thalassery town
   </h4>
    <h4 id="H7" class="modal-title">
        Place Name:&nbsp;</h4>
    Rajarpa Temple<br />
    <br />
    <h4 id="H8" class="modal-title">
    Place Description:</h4>
    <br />
    <span style="color: rgb(37, 37, 37); font-family: sans-serif; font-size: 14px; font-style: normal; font-variant: normal; font-weight: normal; letter-spacing: normal; line-height: 22.4px; orphans: auto; text-align: start; text-indent: 0px; text-transform: none; white-space: normal; widows: 1; word-spacing: 0px; -webkit-text-stroke-width: 0px; display: inline !important; float: none; background-color: rgb(255, 255, 255);">
    The temple enshrines the Goddess Chinnamasta (the beheaded Goddess Kali), one of 
    the ten forms of the Goddess Durga. The statue shows the goddess holding her own 
    head in her left hand and her head drinking the blood&nbsp; 
    .........................
    <asp:LinkButton ID="LinkButton3" runat="server">Continue</asp:LinkButton>
    <br />
    .</span><sup 
        id="cite_ref-india9_6-0" class="reference" 
        style="line-height: 1; unicode-bidi: -webkit-isolate; font-size: 11.2px; font-weight: normal; font-style: normal; color: rgb(37, 37, 37); font-family: sans-serif; font-variant: normal; letter-spacing: normal; orphans: auto; text-align: start; text-indent: 0px; text-transform: none; white-space: normal; widows: 1; word-spacing: 0px; -webkit-text-stroke-width: 0px; background-color: rgb(255, 255, 255);"><a 
        href="https://en.wikipedia.org/wiki/Chhinnamasta_Temple#cite_note-india9-6" 
        style="text-decoration: none; color: rgb(11, 0, 128); white-space: nowrap; background: none;"><span>[</span>6<span>]</span></a></sup><br />
    &nbsp;<br />
    <h4 id="H9" class="modal-title">
    Photo:</h4>
    <br />
    &nbsp;&nbsp;&nbsp;
    <img height="180px" src="Images/RajrappaTemple.JPG" 
        width="180px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <img height="180px" src="Images/FYPEK6xnMgk.jpg" 
        width="180px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;   <img height="180px" src="Images/Ranchi-422160_3.JPG" 
        width="180px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <img height="180px" src="Images/usa - sri ganesha hindu temple of ut.deities 2.jpg" 
        width="180px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
    <br />
    <h4 id="H10" class="modal-title">
    Video:</h4>
    <h4 id="H11" class="modal-title">
     Contact details:</h4>
        Ph: +91 490 2413160<br />
    <h4 id="H12" class="modal-title">
   Getting there
   Nearest railway station: Thalassery about 55 km away 
   Nearest airport: Calicut International Airport, about 96 km from Thalassery town
   </h4>
        <br />
   <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
</asp:Content>