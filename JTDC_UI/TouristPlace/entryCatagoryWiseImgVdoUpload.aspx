<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="entryCatagoryWiseImgVdoUpload.aspx.cs" Inherits="JTDC_UI.TouristPlace.entryCatagoryWiseImgVdoUpload" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "Upload Image/Video";
     indicate = true;
   
        </script>
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="clearfix">
    </div>
    <div class="clearfix">
    </div>
    <%--<div class="srvc_hdr_nav pull-right">
                 <a class="btn btn-info btn-sm " href="entryTouristCatagory.aspx" 
                    style="margin-right: 1px;">Tourist Places</a> 
                    <a class="btn btn-info btn-sm active" href="entryCatagoryWiseImgVdoUpload.aspx" 
                    style="margin-right: 1px;">Manage Photo/Video</a> 
                     <a class="btn btn-info btn-sm " href="entryGettingHereandGettingAround.aspx" 
                    style="margin-right: 1px;">Update Reference</a>
           
            </div>
             <div class="clearfix"></div>
            <!-- PAGE CONTENT BEGINS -->
            <div class="top_tab_container"><a class="btn btn-info" 
                    href="UpdateCatagorywiseImgVdoUpload.aspx">View</a>
                <a class="btn btn-info active" href="#">Add</a> 
    </div>
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
    
    <div id="divUploading">
    </div>--%>
    <div id="divUploadVideo1" runat="server" class="addTable table-responsive" 
        style="visibility:visible">
      
        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="true"  
            RepeatDirection="Horizontal" ontextchanged="RadioButtonList1_TextChanged" 
            onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" >
        <asp:ListItem Selected="True" Value="Video">Upload Video</asp:ListItem>
        <asp:ListItem  Value="Image">Upload Image</asp:ListItem>
        <asp:ListItem  Value="Virtual">Upload Virtual Tour</asp:ListItem>
        </asp:RadioButtonList>
        <br />
    <br />
    <strong>
        &nbsp;&nbsp;
        <asp:Label ID="lbluploading" runat="server" Text="Upload Video"></asp:Label></strong>
      <br />
        <br />
         <asp:RadioButtonList ID="RadioButtonList2" runat="server"  
                RepeatDirection="Horizontal"  AutoPostBack="true"
                onselectedindexchanged="RadioButtonList2_SelectedIndexChanged" 
             >
        <asp:ListItem Selected="True" Value="Cat" >Category</asp:ListItem>
        <asp:ListItem  Value="Des">Destination</asp:ListItem>
      
        </asp:RadioButtonList>
  
             
    </div>
    <br />

    <div class="addTable table-responsive" id="divUploadVideo" runat="server"  style="visibility:visible">


    <table class="table table-striped table-bordered table-hover">
                <thead>
                  <tr>
                    <th width="30%">Select Category&nbsp; </th>
                    <th width="30%">Title </th>
                    <th width="30%">Upload Video
                </th>
                    <th width="10%" class="noPrint">&nbsp;</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td valign="top">
                <asp:DropDownList ID="DropDownList5" CssClass="form-control" runat="server">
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
                    <td valign="top"><asp:TextBox ID="TextBox8" CssClass="form-control" runat="server"></asp:TextBox></td>
                    <td>
                <asp:FileUpload ID="FileUpload5" CssClass="form-control" runat="server" />
                <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Size limit is 500KB. Only .mp4 files allowed"></asp:Label>
                      </td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Edit"> <i class="fa fa-plus"></i> </a> </td>
                  </tr>
                </tbody>
              </table>
       
    </div>
    <div class="addTable table-responsive" id="divUploadImge" runat="server" >

    <table class="table table-striped table-bordered table-hover">
                <thead>
                  <tr>
                    <th width="30%">Select Category</th>
                    <th width="30%">Title</th>
                    <th width="30%">Upload Image
                </th>
                    <th width="10%" class="noPrint">&nbsp;</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td valign="top">
                <asp:DropDownList ID="DropDownList2" CssClass="form-control" runat="server">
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
                    <td valign="top"><asp:TextBox ID="TextBox2" CssClass="form-control" runat="server"></asp:TextBox></td>
                    <td>
                <asp:FileUpload ID="FileUpload2" CssClass="form-control" runat="server" />
                <asp:Label ID="Label2" runat="server" ForeColor="Red" Text="Size limit is 500KB. Only .jpeg,.jpg,.png,.gif,.doc,.xls,.pdf files allowed"></asp:Label>
                      </td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Edit"> <i class="fa fa-plus"></i> </a> </td>
                  </tr>
                </tbody>
              </table>


     
    </div>
    <div class="addTable table-responsive" id="div1" runat="server" >

    <table class="table table-striped table-bordered table-hover">
                <thead>
                  <tr>
                    <th width="30%">Select Visiting Place</th>
                    <th width="30%">Title</th>
                    <th width="30%">Upload Video
                </th>
                    <th width="10%" class="noPrint">&nbsp;</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td valign="top">
                <asp:DropDownList ID="DropDownList1" CssClass="form-control" runat="server">
                <asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Tirkut Pahar</asp:ListItem>
                <asp:ListItem>Nandan Pahar</asp:ListItem>
                <asp:ListItem>Tapowan</asp:ListItem>
                <asp:ListItem>BasukiNath</asp:ListItem>
                <asp:ListItem>Maluti</asp:ListItem>
                <asp:ListItem>Netarhat</asp:ListItem>
                <asp:ListItem>Belta</asp:ListItem>
                <asp:ListItem>Madhuban Parashnath</asp:ListItem>
                <asp:ListItem>Maa Chhinmastika Temple</asp:ListItem>
                 <asp:ListItem>Rajrappa</asp:ListItem>
                 <asp:ListItem>Maa Bhadrakali Mandir</asp:ListItem>
                 <asp:ListItem>Itkhori(Budhha & Jain)</asp:ListItem>

                </asp:DropDownList>

                      </td>
                    <td valign="top"><asp:TextBox ID="TextBox1" CssClass="form-control" runat="server"></asp:TextBox></td>
                    <td>
                <asp:FileUpload ID="FileUpload1" CssClass="form-control" runat="server" />
                <asp:Label ID="Label3" runat="server" ForeColor="Red" Text="Size limit is 500KB. Only .mp4 files allowed"></asp:Label>
                      </td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Edit"> <i class="fa fa-plus"></i> </a> </td>
                  </tr>
                </tbody>
              </table>


     
    </div>
    <div class="addTable table-responsive" id="div2" runat="server" >

    <table class="table table-striped table-bordered table-hover">
                <thead>
                  <tr>
                    <th width="30%">Select Visiting Place</th>
                    <th width="30%">Title</th>
                    <th width="30%">Upload Image
                </th>
                    <th width="10%" class="noPrint">&nbsp;</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td valign="top">
                <asp:DropDownList ID="DropDownList3" CssClass="form-control" runat="server">
                <asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Tirkut Pahar</asp:ListItem>
                <asp:ListItem>Nandan Pahar</asp:ListItem>
                <asp:ListItem>Tapowan</asp:ListItem>
                <asp:ListItem>BasukiNath</asp:ListItem>
                <asp:ListItem>Maluti</asp:ListItem>
                <asp:ListItem>Netarhat</asp:ListItem>
                <asp:ListItem>Belta</asp:ListItem>
                <asp:ListItem>Madhuban Parashnath</asp:ListItem>
                <asp:ListItem>Maa Chhinmastika Temple</asp:ListItem>
                 <asp:ListItem>Rajrappa</asp:ListItem>
                 <asp:ListItem>Maa Bhadrakali Mandir</asp:ListItem>
                 <asp:ListItem>Itkhori(Budhha & Jain)</asp:ListItem>

                </asp:DropDownList>

                      </td>
                    <td valign="top"><asp:TextBox ID="TextBox3" CssClass="form-control" runat="server"></asp:TextBox></td>
                    <td>
                <asp:FileUpload ID="FileUpload3" CssClass="form-control" runat="server" />
                <asp:Label ID="Label4" runat="server" ForeColor="Red" Text="Size limit is 500KB. Only .jpeg,.jpg,.png,.gif,.doc,.xls,.pdf files allowed"></asp:Label>
                      </td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Edit"> <i class="fa fa-plus"></i> </a> </td>
                  </tr>
                </tbody>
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
    </asp:Content>
