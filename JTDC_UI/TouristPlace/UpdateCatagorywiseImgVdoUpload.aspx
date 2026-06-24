<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="UpdateCatagorywiseImgVdoUpload.aspx.cs" Inherits="JTDC_UI.TouristPlace.UpdateCatagorywiseImgVdoUpload" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "View Uploaded Image/Video ";
    
     printMe = true;
        </script>
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

    
            
            <%--<div class="clearfix"></div>

             <div class="srvc_hdr_nav pull-right">
                <a class="btn btn-info btn-sm" href="entryTouristCatagory.aspx" 
                    style="margin-right: 1px;">Tourist Places</a>
                <a class="btn btn-info btn-sm active" href="entryCatagoryWiseImgVdoUpload.aspx" 
                    style="margin-right: 1px;">Manage Photo/Video</a>
                     <a class="btn btn-info btn-sm " href="entryGettingHereandGettingAround.aspx" 
                    style="margin-right: 1px;">Update Reference</a>
                    </div>
                     <div class="clearfix"></div>
            <!-- PAGE CONTENT BEGINS -->
            <div class="top_tab_container"> <a href="#" class="btn btn-info active">View</a><a href="entryCatagoryWiseImgVdoUpload.aspx" 
                    class="btn btn-info">Add</a>  </div>
            <div id="loadComponents"></div>
            <div class="hr hrLine"></div>--%>



            <div id="divUploadVideo0" runat="server" class="addTable table-responsive" 
        style="visibility:visible">
        
         <asp:RadioButtonList ID="RadioButtonList2" runat="server"  
                RepeatDirection="Horizontal"  AutoPostBack="true"
                onselectedindexchanged="RadioButtonList2_SelectedIndexChanged" 
             >
        <asp:ListItem Selected="True" Value="Cat" >Category</asp:ListItem>
        <asp:ListItem  Value="Des">Destination</asp:ListItem>
      
        </asp:RadioButtonList>
  
             
    </div>
    <div id="divCat"  runat="server">
          <div class="searchTable">
       
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                Select Category</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control" >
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
   
			<div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
             <div class="addTable table-responsive">
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Category Name</th>
                    <th>Place</th>
                    <th>Location</th>
                    <th>Photo</th>
                    <th>Video</th>
                    <th width="70" class="noPrint">Edit</th>
                    <th width="70" class="noPrint">Delete</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>Eco Tourisim</td>
                    <td>Saranda Safari</td>
                    <td>Jhadkhand</td>
                    <td>
                <a href="#">Image1.jpeg</a><br /><a href="#">Image2.jpeg</a></td>
                    <td>
                     <a href="#" data-toggle="modal" data-target="#divVirtualTour"   >Video1.mp4</a><br /> <a href="#" data-toggle="modal" data-target="#divVirtualTour"   >Video2.jpeg</a>
<%--<iframe width="50px" height="50px" src="http://www.youtube.com/v/AyPzM5WK8ys" frameborder="0" allowfullscreen="true"></iframe>--%>
 </td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" 
                            href="#" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                    <td class="noPrint">
			<input type="submit" name="ctl3" value="Delete" 
            class="btn btn-danger btn-sm"></td>
                  </tr>
                  <tr>
                    <td>2</td>
                    <td>Religious Tourism</td>
                    <td>Baba Baidyanath Temple</td>
                    <td>Baidyanath Bihar</td>
                    <td>
                       
                        <a href="#" >Image3.jpeg</a><br />
                        <a href="#">Image4.jpeg</a></td>
                    <td>
                       <%-- <iframe width="50px" height="50px" src="http://www.youtube.com/v/AyPzM5WK8ys" frameborder="0" allowfullscreen="true"></iframe></td>--%>
                         <a href="#" data-toggle="modal" data-target="#divVirtualTour"   >Video3.mp4</a><br /> <a href="#" data-toggle="modal" data-target="#divVirtualTour"   >Video4.mp4</a>
                 <td class="noPrint"><a class="btn btn-xs bigger btn-primary" 
                            href="#" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </td>
                    <td class="noPrint">
			<input type="submit" name="ctl4" value="Delete" 
            class="btn btn-danger btn-sm"/></td>
                  </tr>
                </tbody>
              </table>
            </div>
           
			&nbsp;<div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>
            </div>
    </div>

    <div id="divDes"  runat="server">

     <div class="searchTable">
       
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                Select Visiting Place</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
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
                <td width="15">
                    &nbsp;</td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
        </table>
    </div>
    <div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
     <div class="addTable table-responsive">
            <div id="Div1">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Place</th>
                    <th>Location</th>
                    <th>Photo</th>
                    <th>Video</th>
                    <th width="70" class="noPrint">Edit</th>
                    <th width="70" class="noPrint">Delete</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>Saranda Safari</td>
                    <td>Jhadkhand</td>
                    <td>
                <a href="#">Image1.jpeg</a><br /><a href="#">Image2.jpeg</a></td>
                    <td>
 <a href="#" data-toggle="modal" data-target="#divVirtualTour"   >Video1.mp4</a><br /> <a href="#" data-toggle="modal" data-target="#divVirtualTour"   >Video2.jpeg</a>
 </td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" 
                            href="#" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                    <td class="noPrint">
			<input type="submit" name="ctl3" value="Delete" 
            class="btn btn-danger btn-sm"></td>
                  </tr>
                  <tr>
                    <td>2</td>
                    <td>Baba Baidyanath Temple</td>
                    <td>Baidyanath Bihar</td>
                    <td>
                       
                        <a href="#" >Image3.jpeg</a><br />
                        <a href="#">Image4.jpeg</a></td>
                    <td>
                         <a href="#" data-toggle="modal" data-target="#divVirtualTour"   >Video3.mp4</a><br /> <a href="#" data-toggle="modal" data-target="#divVirtualTour"   >Video4.jpeg</a></td>
                    <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" 
                            href=".#" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  
                  </td>
                    <td class="noPrint">
			<input type="submit" name="ctl4" value="Delete" 
            class="btn btn-danger btn-sm"></td>
                  </tr>
                </tbody>
              </table>
            </div>
         
			&nbsp;<div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>
               </div>
    </div>

    <div class="modal fade bs-example-modal-lg1" id="divVirtualTour" tabindex="-1" role="dialog" aria-labelledby="myLargeModalLabel">
    <div class="modal-dialog modal-lg">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="myModalLabel">Video</h4>
      </div>
      <div class="modal-body">
      <iframe width="100%" height="330" src="https://www.youtube.com/embed/uenij90dURI" frameborder="0" allowfullscreen></iframe>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
</asp:Content>
