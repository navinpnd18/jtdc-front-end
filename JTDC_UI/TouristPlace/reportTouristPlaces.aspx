<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeBehind="reportTouristPlaces.aspx.cs" Inherits="JTDC_UI.TouristPlace.reportTouristPlaces" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Tourist Report ";
        printMe = true;
        backMe = true;   
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <%--<div class="top_tab_container">
            <br />
            <br />
        </div>
    <br />
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>--%>

   <div class="addTable table-responsive">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Select Tourist Place
                </td>
                <td align="center" width="10">
                    :
                </td>
                <td width="200">
                    <asp:DropDownList ID="DropDownList1" runat="server" Width="180px">
                        <asp:ListItem>--Select--</asp:ListItem>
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
                    &nbsp;
                </td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" />
                </td>
            </tr>
        </table>
    </div>

       <div class="text-right"> Results 1 - 7 Of 7</div>
         <div id="viewTable">
    <div class="table-responsive">
   <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="50">
                        SL #</th>
                    <th width="20%">
                        Place Name</th>
                    <th width="40%">
                        Description</th>
                    <th width="15%">
                        Photo </th>
                    <th width="15%">
                        Video </th>
                    <th width="15%">
                        View</th>
                </tr>
            </thead>
            <tr>
                <td>


                    1</td>
                <td>
                    Hundru Falls </td>
                <td>
                    Ranchi the capital of Jharkhand, is rightly called the City of Waterfalls <a href="#">.....</a></td>
                <td>
                <a href="#">Image1.jpeg</a><br /><a href="#">Image2.jpeg</a></td>
                <td>
                     <a href="#">Video1.mp4</a><br /><a href="#">Video2.jpeg</a></td>
                <td>
                   <a href="#" data-toggle="modal" data-target="#DivHungruFall" class="btn btn-success btn-xs"> <i class="fa fa-eye"></i></a></td>
            </tr>
            <tr>
                <td>


                    2</td>
                <td>
                    Netarhat </td>
                <td>
                    Located in Latehar District in the state of&nbsp; Jharkhand.Netarhat is a  <a href="#">.....</a></td>
                <td>
                <a href="#">Image1.jpeg</a><br /><a href="#">Image2.jpeg</a></td>
                <td>
                     <a href="#">Video1.mp4</a><br /><a href="#">Video2.jpeg</a></td>
                <td>
                    <a href="#" data-toggle="modal" data-target="#myModaltakeAction" class="btn btn-success btn-xs"><i class="fa fa-eye"></i></a></td>
            </tr>
        </table>
        </div>
        </div>
        <div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>
         <div class="modal fade" id="myModaltakeAction" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" >
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H5">Place Details</h4>
      </div>
      <div class="modal-body">
        <div class="table-responsive">
        <div class="form-horizontal">
          <div class="well well-sm custom_color">
        <div class="addTable">
    
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td width="20%" style="font-weight: bold">Place Name</td>
                    <td width="1%">:</td>
                    <td width="50%" style="font-weight: bold; font-style: italic; font-size: medium">
                        Netarhat</td>
                    
                  </tr>
                   <tr>
                    <td width="20%" valign="top" style="font-weight: bold">Description</td>
                    <td valign="top">:</td>
                    <td width="50%" colspan="2">
                           Netarhat is a town in Latehar district in the Indian state of Jharkhand. 
                        Referred to as the “Queen of Chotanagpur”, it is a popular hill station. The 
                        town is famous for Netarhat Residential School, set up in 1954.</td>
                   
                  </tr>
                     <tr>
                    <td width="20%" style="font-weight: bold">Location</td>
                    <td>:</td>
                    <td colspan="2" width="50%">   Located in Ranchi the state capital.</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" valign="top" style="font-weight: bold">Photo</td>
                    <td valign="top">:</td>
                    <td width="50%">
                        <img height="50px" src="netarhat.jpg"width="50px" /></td>
                    <td valign="top">&nbsp;</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" valign="top" style="font-weight: bold">Video</td>
                    <td valign="top">:</td>
                    <td width="50%">
                     <a href="#"   data-toggle="modal" data-target="#divVirtualTour">Link To Video</a>&nbsp;</td>
                    <td valign="top">&nbsp;</td>
                  </tr>
                                      
                     <tr>
                    <td width="30%" valign="top" style="font-weight: bold">Getting here and Around</td>
                    <td valign="top">:</td>
                    <td width="70%">
                       Netarhat plateau is about 4 miles (6.4&nbsp;km) long and 2.5 miles (4.0&nbsp;km) broad. It consists of crystalline rocks and 
                        has a summit capped with sandstone trap or laterite. The highest point is 3,696  feet (1,127&nbsp;m).</td>
                
                  </tr>
                                      
                      </table> 
       
        </div>
        </div>
        </div>
        </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>





















<div class="modal fade" id="DivHungruFall" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" >
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H1">Place Details</h4>
      </div>
      <div class="modal-body">
        <div class="table-responsive">
        <div class="form-horizontal">
          <div class="well well-sm custom_color">
        <div class="addTable">
    
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td width="20%" style="font-weight: bold">Place Name</td>
                    <td width="1%">:</td>
                    <td width="50%" style="font-weight: bold; font-style: italic; font-size: medium">
                        Hundru Falls</td>
                    
                  </tr>
                   <tr>
                    <td width="20%" valign="top" style="font-weight: bold">Description</td>
                    <td valign="top">:</td>
                    <td width="50%" colspan="2">
                            The Hundru Falls is created on the course of the   where it falls from a height of 98 metres (322&nbsp;ft) creating one of the highest 
                           water falls in the state. The spectacular scene of water falling from such a 
                           great height has been described as a sight to behold. The different formations 
                           of rock due to the erosion by the constantly falling of water have added to the 
                           beauty of the place.</td>
                   
                  </tr>
                     <tr>
                    <td width="20%" style="font-weight: bold">Location</td>
                    <td>:</td>
                    <td colspan="2" width="50%">   
                          It is 45 kilometres (28&nbsp;mi) from Ranchi off the Ranchi-Purulia Road.</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" valign="top" style="font-weight: bold">Photo</td>
                    <td valign="top">:</td>
                    <td width="50%">
                        <img height="50px" src="Images/Hirani%20Fallsimgjharkhand1.jpg" width="50px" /></td>
                    <td valign="top">&nbsp;</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" valign="top" style="font-weight: bold">Video</td>
                    <td valign="top">:</td>
                    <td width="50%">
                        <a data-target="#divVirtualTour" data-toggle="modal" href="#">Link To Video</a></td>
                    <td valign="top">&nbsp;</td>
                  </tr>
                                      
                     <tr>
                    <td width="30%" valign="top" style="font-weight: bold">Getting here and Around</td>
                    <td valign="top">:</td>
                    <td width="70%">
                         By Road: Hundru falls is located at a distance of 45 km from Ranchi-Purulia 
                        Road. You will need to traverse a distance of 21 km from the main road in order 
                        to reach the waterfalls. &nbsp;But shortcuts are also available. One can reach Hundru 
                        through the four lane road from Ranchi via Ormanjhi via Sikidiri to Hundru.</td>
                
                  </tr>
                                      
                      </table> 
       
        </div>
        </div>
        </div>
        </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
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
