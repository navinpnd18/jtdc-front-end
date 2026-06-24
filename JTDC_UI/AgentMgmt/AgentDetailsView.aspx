<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeBehind="AgentDetailsView.aspx.cs" Inherits="JTDC_UI.AgentMgmt.AgentDetailsView" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <h4 class="sml_hdng">
                    Agent Information</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                            Agent Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="Label1" runat="server" Text="Mahavir Suppliers Pvt. Ltd."></asp:Label>                            
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Address</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:Label ID="Label2" runat="server" Text="BBSR"></asp:Label>                          
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Contact Person</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                             <asp:Label ID="Label3" runat="server" Text="Suresh"></asp:Label>     
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                            Mobile No</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <asp:Label ID="Label4" runat="server" Text="899788883"></asp:Label>    
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                            Landline Number</label>
                        <div class="col-sm-1">
                            <span class="colon">:</span>
                             <asp:Label ID="Label5" runat="server" Text="0344"></asp:Label>    
                        </div>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                           <asp:Label ID="Label6" runat="server" Text="7783823488"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtFaxNo">
                            Fax</label>
                        <div class="col-sm-1">
                            <span class="colon">:</span>
                          <asp:Label ID="Label7" runat="server" Text="0883"></asp:Label>    
                        </div>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="Label8" runat="server" Text="66526366263"></asp:Label>    
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Email Id</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="Label9" runat="server" Text="suresh@gmail.com"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Registration No.</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="Label10" runat="server" Text="324545252552"></asp:Label>    
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            State</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:Label ID="Label11" runat="server" Text="Jharkhand"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            City</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                             <asp:Label ID="Label12" runat="server" Text="Ranchi"></asp:Label>    
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                            PIN</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:Label ID="Label13" runat="server" Text="234433"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Details of Vehicle Fleet</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="Label14" runat="server" Text="Far distance"></asp:Label>    
                        </div>
                    </div>
                </div> 
                <h4 class="sml_hdng">
                    Bank Information</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtAccountNo">
                            Account No.</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:Label ID="Label15" runat="server" Text="2343243434"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="ddlBankName">
                            Bank Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <asp:Label ID="Label16" runat="server" Text="PNB"></asp:Label>    
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtLocation">
                            Branch Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="Label17" runat="server" Text="Mangalabag"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                            IFSC Code</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <asp:Label ID="Label18" runat="server" Text="fsd4343"></asp:Label>    
                        </div>
                    </div>
                </div>                     
                <h4 class="sml_hdng">
                    Detail of Facilities provided to Tourists</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">                     
                        <div class="col-sm-12">
                             <asp:Label ID="Label19" runat="server" Text="AC, Freeze, TV"></asp:Label>    
                        </div>
                    </div>
                </div>  
            </div>
        </div>
    </div>
</asp:Content>
