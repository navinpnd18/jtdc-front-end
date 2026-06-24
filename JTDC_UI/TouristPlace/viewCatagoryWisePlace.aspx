<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="viewCatagoryWisePlace.aspx.cs" Inherits="JTDC_UI.TouristPlace.viewCatagoryWisePlace" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
    MasterTitle = "View TourPlace Information";
  
    printMe = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    
       
  
    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Category</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                    <asp:DropDownList ID="ddlCategory" runat="server" Width="180px">
                <asp:ListItem Value="0">--Select--</asp:ListItem>
                <%--<asp:ListItem>Eco Tourism</asp:ListItem>
                <asp:ListItem>Cruise Tourism</asp:ListItem>
                <asp:ListItem>Mining Tourism</asp:ListItem>
                <asp:ListItem>Heritage Tourism</asp:ListItem>
                <asp:ListItem>Tribal Tourism</asp:ListItem>
                <asp:ListItem>Adventure Tourism</asp:ListItem>
                <asp:ListItem>Religious Tourism</asp:ListItem>--%>

                </asp:DropDownList>
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                       <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" 
                           Text="Show" onclick="btnShow_Click" 
                                         />
                                </td>
            </tr>
        </table>
    </div>
    <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>
         <div class="table-responsive">
    <div id="viewTable">





              <asp:GridView ID="grdTourPLace" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                DataKeyNames="TourPlaceID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdTourPLace_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="2%"  />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Sl #">
                                    <HeaderStyle Width="55px" />
                                    <ItemStyle Width="5%"  />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Category" DataField="CategoryNameE">
                                    <ItemStyle Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Title" DataField="Title">
                                    <ItemStyle Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Place" DataField="TourPlace">
                                    <ItemStyle Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Location" DataField="Location">
                                    <ItemStyle Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Season to visit" DataField="season">
                                    <ItemStyle Width="10%" />
                                    </asp:BoundField>
                                     <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            Lati. and Longi.</HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnLatitu" Value='<%#Eval("Latitude") %>' runat="server" />
                                            <asp:HiddenField ID="hdnLongitu" Value='<%#Eval("Longitude") %>' runat="server" />
                                            <asp:Label ID="lblLatiLong" runat="server" Text="Label"></asp:Label>
                                        </ItemTemplate>

<ControlStyle CssClass="noPrint"></ControlStyle>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="75px" />
                                    <ItemStyle Width="10%"  />
                                    </asp:TemplateField>



                                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            Route Map</HeaderTemplate>
                                        <ItemTemplate>
                                          <a href="#" data-toggle="modal"  data-target="#myModaltakeAction" >Route Map</a>
                                        </ItemTemplate>

<ControlStyle CssClass="noPrint"></ControlStyle>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="75px" />
                                    <ItemStyle Width="10%"  />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            Details</HeaderTemplate>
                                        <ItemTemplate>
                                          <a href="#" data-toggle="modal"  data-target="#myModaltakeActionDetails"  class="btn btn-success btn-xs" ><i class="fa fa-eye"></i></a>
                                        </ItemTemplate>

<ControlStyle CssClass="noPrint"></ControlStyle>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="75px" />
                                    <ItemStyle Width="10%"  />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            Action</HeaderTemplate>
                                        <ItemTemplate>
                                            <a  id="Edit" class="btn btn-xs bigger btn-primary" 
                                                href="../TouristPlace/entryTouristCatagory.aspx?TourPlaceId=<%# DataBinder.Eval(Container.DataItem,"TourPlaceID") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=6">
                                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                                        </ItemTemplate>

<ControlStyle CssClass="noPrint"></ControlStyle>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="75px" />
                                    <ItemStyle Width="5%"  />
                                    </asp:TemplateField>
                                </Columns>
                                
                                <EmptyDataTemplate>
                                    <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                        No Records Found.
                                    </div>
                                </EmptyDataTemplate>
                                <HeaderStyle Font-Bold="True" />
                                <PagerStyle CssClass="paging" />
                            </asp:GridView>





        
    </div>
    </div>
    <asp:Button CssClass="btn btn-danger btn-sm" runat="server" Text="Delete" 
                ID="btnDelete" onclick="btnDelete_Click" 
                            />
    &nbsp;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>
    <br />
     

       <div class="modal fade" id="myModaltakeAction" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" >
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
       <h4 class="modal-title" id="H3">Route Map </h4>
      </div>
   
      <div class="modal-body">

      <asp:Image ID="Image1" runat="server" ImageUrl="~/img/007.jpg" Width="100%" Height="100%"/>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
      </div>
    </div>
  </div>
</div>


<div class="modal fade" id="myModaltakeActionDetails" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" >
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
                    <td width="20%" valign="top" style="font-weight: bold">Category</td>
                    <td valign="top">:</td>
                    <td width="50%" colspan="2">
                           Eco Tourisim</td>
                   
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
                    <td width="20%" style="font-weight: bold">District</td>
                    <td>:</td>
                    <td colspan="2" width="50%">   Jhadkhand</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" style="font-weight: bold">Block</td>
                    <td>:</td>
                    <td colspan="2" width="50%">   Silli Block</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" style="font-weight: bold">Elevation</td>
                    <td>:</td>
                    <td colspan="2" width="50%">   
                          629.00 metres</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" style="font-weight: bold">Best season to visit</td>
                    <td>:</td>
                    <td colspan="2" width="50%">   Oct-Feb</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" style="font-weight: bold">Latitude and Longitude</td>
                    <td>:</td>
                    <td colspan="2" width="50%">   8.77 and 78.999</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" style="font-weight: bold">Nearest Place Information</td>
                    <td>:</td>
                    <td colspan="2" width="50%">   Police Station-City Police station, Railway 
                        Station-Ranchi Junction Railway station, Airport-Birsa Munda Airport, Way to go 
                        from Ranchi-</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" style="font-weight: bold">Distance travel by vehicle</td>
                    <td>:</td>
                    <td colspan="2" width="50%">   Bus-4.5 km, Train-2 km</td>
                  </tr>
                                      
                     <tr>
                    <td width="20%" valign="top" style="font-weight: bold">Photo</td>
                    <td valign="top">:</td>
                    <td width="50%">
                        <img height="50px" src="netarhat.jpg"width="50px" /></td>
                    <td valign="top">&nbsp;</td>
                  </tr>
                                      
                     <tr>
                    <td width="30%" valign="top" style="font-weight: bold">Description</td>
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
















<script type="text/javascript" language="javascript">
    $('.routemap').click(function () {
       
        var location_detl_hdr = 'Route Map';
        var location_detl_body_cnt = 'routmapPopup.aspx';
        var frm_hit = 250;
        var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Cancel</button>';
        openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
    });

    $(document).ready(function () {
        var totChk = $('.RowCheck input[type="checkbox"]').length;
        var totChecked;
        $('[id$=chkSelectAll]').change(function () {

            if ($(this).is(':checked')) {
                $('.RowCheck input[type="checkbox"]').prop('checked', true);
            } else {
                $('.RowCheck input[type="checkbox"]').prop('checked', false);
            }
        });
        $('.RowCheck input[type="checkbox"]').change(function () {
            totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
            if (totChecked == totChk) {
                $('[id$=chkSelectAll]').prop('checked', true);
            } else {
                $('[id$=chkSelectAll]').prop('checked', false);
            }
        });

        $("#mainContent_btnDelete").click(function (e) {

            totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
            if (totChecked == 0) {
                alert('Select Record(s) Want To Delete');
                e.preventDefault();
                return;
            }
            if (!confirm('Are you sure you want to Delete?')) {
                return false;
            }
            else {
                return true;
            }
        });
    });




</script>



</asp:Content>
