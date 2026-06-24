<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="entryTouristPlace.aspx.cs" Inherits="JTDC_UI.TouristPlace.entryTouristPlace" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .style2
        {
            width: 25%;
        }
        .style3
        {
            width: 25%;
            height: 23px;
        }
        .style4
        {
            height: 23px;
        }
    </style>

     <script type="text/javascript">
         MasterTitle = "Entry Tourist Information";
         indicate = true;
    
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <br />
    <div class="top_tab_container">
            <a class="btn btn-info active" href="#">Add</a>
            <a class="btn btn-info " href="updateTouristPlace.aspx">View</a>
        <br />
        </div>
           <div id="loadComponents"></div>
            <div class="hr hrLine"> </div>

             <div class="addTable table-responsive">
            <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td>Select Catagory</td>
                    <td>:</td>
                    <td>
                <asp:DropDownList ID="DropDownList1" CssClass="form-control"   runat="server">
                <asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Eco Tourism</asp:ListItem>
                <asp:ListItem>Cruise Tourism</asp:ListItem>
                <asp:ListItem>Mining Tourism</asp:ListItem>
                <asp:ListItem>Heritage Tourism</asp:ListItem>
                <asp:ListItem>Tribal Tourism</asp:ListItem>
                <asp:ListItem>Adventure Tourism</asp:ListItem>
                <asp:ListItem>Religious Tourism</asp:ListItem>

                </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>
                   <tr>
                    <td>Tourist Place</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox13" CssClass="form-control" runat="server"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                   <tr>
                    <td>Photo
            </td>
                    <td>:</td>
                    <td>
                <asp:FileUpload ID="FileUpload6" runat="server" CssClass="form-control" />
                       </td>
                  </tr>
                   <tr>
                    <td>Video</td>
                    <td>:</td>
                    <td>
                <asp:FileUpload ID="FileUpload7" runat="server" CssClass="form-control" />
                       </td>
                  </tr>
                  <tr>
                    <td>Description</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox14" CssClass="form-control" runat="server"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                               





                               </table>

                                                              

</div>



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
                     
                  
                     
                  <br />
<br />
</asp:Content>
