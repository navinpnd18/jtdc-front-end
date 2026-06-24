<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="entryTouristCatagory.aspx.cs" Inherits="JTDC_UI.TouristPlace.entryTouristCatagory" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "Tour Place Information";
     indicate = true;
    
        </script>
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
    
             <%-- <div class="top_tab_container">
            <div class="srvc_hdr_nav pull-right">
                 <a class="btn btn-info btn-sm active" href="entryTouristCatagory.aspx" 
                    style="margin-right: 1px;">Tourist Places</a> 
                    <a class="btn btn-info btn-sm " href="entryCatagoryWiseImgVdoUpload.aspx" 
                    style="margin-right: 1px;">Manage Photo/Video</a>
                 <a class="btn btn-info btn-sm " 
                     href="entryGettingHereandGettingAround.aspx" style="margin-right: 1px;">
                 Update Reference</a></div>
            <br />
            <br /> <a class="btn btn-info " href="viewCatagoryWisePlace.aspx">View</a>
            <a class="btn btn-info active" href="#">Add</a>
           

        </div>
         <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>--%>



      <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
             
              
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtAccountNo">
                            Select Category</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <asp:DropDownList ID="ddlCategory" CssClass="form-control"   runat="server">
                <%--<asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Eco Tourism</asp:ListItem>
                <asp:ListItem>Cruise Tourism</asp:ListItem>
                <asp:ListItem>Mining Tourism</asp:ListItem>
                <asp:ListItem>Heritage Tourism</asp:ListItem>
                <asp:ListItem>Tribal Tourism</asp:ListItem>
                <asp:ListItem>Adventure Tourism</asp:ListItem>
                <asp:ListItem>Religious Tourism</asp:ListItem>--%>

                </asp:DropDownList>
                            
                            <span class="requireed">*</span></div>
                        <label class="col-sm-2 control-label no-padding-right" for="ddlBankName">
                            Tourist Place</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                             <asp:TextBox ID="txtTourplace" CssClass="form-control" runat="server"></asp:TextBox>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtLocation">
                            Title</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
                           
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                             Location</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtLoc" CssClass="form-control" runat="server"></asp:TextBox>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                     <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtLocation">
                            District</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:DropDownList ID="DropDownList1" CssClass="form-control"   runat="server">
                          <asp:ListItem>
                          --Select--</asp:ListItem>
                          <asp:ListItem>
                         Jhadkhand</asp:ListItem></asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                             Block</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:DropDownList ID="DropDownList2" CssClass="form-control"   runat="server">
                          <asp:ListItem>
                          --Select--</asp:ListItem>
                          <asp:ListItem>
                         Chandil</asp:ListItem>
                          <asp:ListItem>
                         Silli</asp:ListItem></asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                     <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtLocation">
                            Elevation</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                         <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server"></asp:TextBox>
                          
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                              Best Season to vsit</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <asp:TextBox ID="txtSeason" CssClass="form-control" runat="server"></asp:TextBox>
                           
                        </div>
                    </div>

                       
                    <div class="form-group">
                     <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                             Latitude</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtLatit" CssClass="form-control" runat="server"></asp:TextBox>
                          <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtLocation">
                            Longitude</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:TextBox ID="txtLongit" CssClass="form-control" runat="server"></asp:TextBox>
                            <span class="requireed">*</span>
                        </div>
                       
                    </div> 
                    
                   
                     <h4 class="sml_hdng">
                    Nearest Informaion</h4>&nbsp;
                    <div class="form-group">
                     <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                             Police Station</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server"></asp:TextBox>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtLocation">
                            Railway Station</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server"></asp:TextBox>
                            <span class="requireed">*</span>
                        </div>
                       
                    </div>
                    <div class="form-group">
                     <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                            Airport</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="TextBox5" CssClass="form-control" runat="server"></asp:TextBox>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtLocation">
                            Way to go from Ranchi</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:TextBox ID="TextBox6" CssClass="form-control" runat="server"></asp:TextBox>
                            <span class="requireed">*</span>
                        </div>
                       
                    </div>


                     <span class="requireed">*</span><h4 class="sml_hdng">
                    Upload Nearest Place Image</h4>&nbsp;

                     <div class="marginb-15">
      
      <div class="table-responsive">
        <table class="table table-striped table-bordered table-hover">
          <thead>
            <tr>
              <th width="30%"> Place Name </th>
              <th width="30%"> Description</th>
              <th width="30%"> Upload Photo</th>
              <th width="10%" class="noPrint">&nbsp; </th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td valign="top"><asp:TextBox ID="TextBox11" CssClass="form-control" runat="server"></asp:TextBox></td>
              <td valign="top">
               <asp:TextBox class="form-control" ID="TextBox8" Rows="1" runat="server" TextMode="MultiLine"
                             TabIndex="12"></asp:TextBox>
                             <div class="chrtr_lmt"> <small>Maximum Characters
                <input size="3" value="400" name="text_num" readonly class="remaining" />
                </small></div>
                </td>
              <td><asp:FileUpload ID="FileUpload5" CssClass="form-control" runat="server" />
                <%--<asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Size limit is 500KB. Only .jpeg,.jpg,.png,.gif files allowed"></asp:Label>--%></td>
              <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Edit"><i
                                            class="fa fa-plus"></i></a></td>
            </tr>
           
          </tbody>
        </table>
      </div>
    </div>
  


                          <h4 class="sml_hdng">
                   Distance Travel by Vehicle</h4>&nbsp;
                   <div class="marginb-15">
   
      <div class="table-responsive">
        <table class="table table-striped table-bordered table-hover">
          <thead>
            <tr>
              <th width="30%"> Vehicle Type</th>
              <th width="30%"> Description</th>
              <th width="30%"> Distance in KM</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td valign="top">
                  <asp:Label ID="Label1" runat="server" Text="By Bus"></asp:Label></td>
              <td valign="top">
               <asp:TextBox class="form-control" ID="TextBox9" Rows="1" runat="server" TextMode="MultiLine"
                             TabIndex="12"></asp:TextBox> <div class="chrtr_lmt"> <small>Maximum Characters
                <input size="3" value="400" name="text_num" readonly class="remaining" />
                </small></div>
                </td>
              <td>
                  <asp:TextBox ID="TextBox12" runat="server" CssClass="form-control"></asp:TextBox>
                <%--<asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Size limit is 500KB. Only .jpeg,.jpg,.png,.gif files allowed"></asp:Label>--%></td>
            </tr>
              <tr>
                  <td valign="top">
                      <asp:Label ID="Label2" runat="server" Text="By Train"></asp:Label>
                  </td>
                  <td valign="top">
                      <asp:TextBox ID="TextBox17" runat="server" class="form-control" Rows="1" 
                          TabIndex="12" TextMode="MultiLine"></asp:TextBox> <div class="chrtr_lmt"> <small>Maximum Characters
                <input size="3" value="400" name="text_num" readonly class="remaining" />
                </small></div>
                  </td>
                  <td>
                      <asp:TextBox ID="TextBox18" runat="server" CssClass="form-control"></asp:TextBox>
                      <%--<asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Size limit is 500KB. Only .jpeg,.jpg,.png,.gif files allowed"></asp:Label>--%>
                  </td>
              </tr>
              <tr>
                  <td valign="top">
                      <asp:Label ID="Label4" runat="server" Text="Other conveyance"></asp:Label>
                  </td>
                  <td valign="top">
                      <asp:TextBox ID="TextBox19" runat="server" class="form-control" Rows="1" 
                          TabIndex="12" TextMode="MultiLine"></asp:TextBox> <div class="chrtr_lmt"> <small>Maximum Characters
                <input size="3" value="400" name="text_num" readonly class="remaining" />
                </small></div>
                  </td>
                  <td>
                      <asp:TextBox ID="TextBox20" runat="server" CssClass="form-control"></asp:TextBox>
                      <%--<asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Size limit is 500KB. Only .jpeg,.jpg,.png,.gif files allowed"></asp:Label>--%>
                  </td>
              </tr>
          </tbody>
        </table>
      </div>
    </div>
    <div class="form-group">
                     <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                             Upload Map</label>&nbsp;
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <asp:FileUpload ID="FileUpload1" CssClass="form-control" runat="server" />
                            <span class="requireed">*</span>
                        </div>
                    </div>
                  

                <h4 class="sml_hdng">
                    Description</h4>&nbsp;
                    <div class="form-group">                     
                        <div class="col-sm-12">
                             <CKEditor:CKEditorControl ID="ckeDesc" BasePath="../ckeditor/" runat="server"></CKEditor:CKEditorControl>
                        </div>
                    </div>
                 
            </div>
            </div>
            </div>
            <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                             TabIndex="16" 
                            onclick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" onclick="btnReset_Click" />
                    </div>
                </div>
                </ContentTemplate>
    </asp:UpdatePanel>

                <script type="text/javascript" language="javascript">

                    $(document).ready(function () {

                    });

                    $("#mainContent_btnSubmit").click(function (e) {
                       
                        if (!ValidateDropdown('mainContent_ddlCategory', 'Category')) {
                            return false;
                        };
                        if (!BlankTextBox('mainContent_txtTourplace', 'Tour Place')) {
                            return false;
                        };
                        if (!BlankTextBox('mainContent_txtTitle', 'Title')) {
                            return false;
                        };
                        if (!BlankTextBox('mainContent_txtLoc', 'Location')) {
                            return false;
                        };
                       

                        if (!IsSpecialCharacter1stPalce('mainContent_txtTourplace')) {
                            return false;
                        };
                        if (!IsSpecialCharacter1stPalce('mainContent_txtTitle')) {
                            return false;
                        };
                        if (!IsSpecialCharacter1stPalce('mainContent_txtLoc')) {
                            return false;
                        };
                        if (!IsSpecialCharacter1stPalce('mainContent_txtLatit')) {
                            return false;
                        };
                        if (!IsSpecialCharacter1stPalce('mainContent_txtLongit')) {
                            return false;
                        };

                        if (!confirm('Are you sure you want to Save?')) {
                            return false;
                        }
                        else {
                            return true;
                        }
                    });
</script>
</asp:Content>
