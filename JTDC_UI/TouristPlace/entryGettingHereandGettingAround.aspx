<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="entryGettingHereandGettingAround.aspx.cs" Inherits="JTDC_UI.TouristPlace.entryGettingHereandGettingAround" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "View Getting Here and Around";
     indicate = true;
    
        </script>
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">


<%-- <div class="srvc_hdr_nav pull-right">
                <a class="btn btn-info btn-sm " href="entryTouristCatagory.aspx" 
                    style="margin-right: 1px;">Tourist Places</a>
                <a class="btn btn-info btn-sm " href="entryCatagoryWiseImgVdoUpload.aspx" 
                    style="margin-right: 1px;">Manage Photo/Video</a>
                    <a class="btn btn-info btn-sm active " href="entryGettingHereandGettingAround.aspx" 
                    style="margin-right: 1px;">Update Reference</a>
                    </div>
                     <div class="clearfix"></div>
        <div class="top_tab_container">
           
            <br /> <a class="btn btn-info active" href="#">Getting Here</a>
            <a class="btn btn-info" href="entryGettingHereandGettingAround.aspx">Getting Around</a> </div>
           <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
--%>

 <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
             <div class="well well-sm custom_color">
            <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                            Title </label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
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

                </asp:DropDownList><span class="requireed">*</span>
                        </div>
                        
                    </div>
                    </div>


<h4 class="sml_hdng">
                   Description</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">                     
                        <div class="col-sm-12">
                             <CKEditor:CKEditorControl ID="CKEditor1" BasePath="../ckeditor/" runat="server"></CKEditor:CKEditorControl>
                        </div>
                    </div>
                </div>                        
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            OnClientClick="return ValidationControl();" TabIndex="16" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>
            </div>
            </div>
            </div>
 





    











    
</asp:Content>
