<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AddDocument" CodeFile="AddDocument.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Add Document";

        printMe = No;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    
<div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <h4 class="sml_hdng">
                    Upload Document</h4>
                   <div class="well well-sm custom_color">
                   <div class="form-group">
                   <label class="col-sm-2 control-label no-padding-right">
                   Catagory</label>
                   <div class="col-sm-4">
                   <span class="colon">:</span>
                                    <asp:DropDownList ID="ddlCatagoryNm" class="form-control" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                </asp:DropDownList>
                     <span class="requireed">*</span>
                     </div>   
                    </div>
                    <div class="form-group">
                     <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Title</label>
                      <div class="col-sm-4">
                            <span class="colon">:</span>
                             <asp:TextBox ID="txtTitle" class="form-control"  runat="server"></asp:TextBox>
                            <span class="requireed">*</span>
                      </div>
                      </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Upload File</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:FileUpload ID="FluPhoto" class="form-control"  runat="server" onChange="return checkForFileTyp(this);" />
                              <span class="requireed" >*</span>
                             <asp:Label ID="lblFluphoto" runat="server" ForeColor="Blue"></asp:Label>
                           
                            <asp:Label ID="Label1" runat="server" Text="( Upload your file )" Width="300px"
                               ForeColor="Red"></asp:Label>
                            <asp:HiddenField ID="hdnFldFluPhoto" runat="server" />
                            
                        </div>
                        
                       </div>
                       <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                           Description</label>
                              <div class="col-sm-4">
                              <span class="colon">:</span>
                              <asp:TextBox class="form-control" ID="txtDescription"  runat="server" TextMode="MultiLine"
                              TabIndex="12" Height="80px"></asp:TextBox>
                              
                              <div class="chrtr_lmt">
                               <small>Maximum Characters</small>
                               <asp:Label ID="lblDescription" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label>
                        </div>
                     </div> 
            </div>
        </div>
        <div style="text-align:center">
        <asp:UpdatePanel runat="server" ID="U1">
        <Triggers><asp:PostBackTrigger ControlID="btnSubmit" /><asp:PostBackTrigger ControlID="btnReset" /></Triggers>
        <ContentTemplate>
        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
            OnClick="btnSubmit_Click" />
        <asp:HiddenField ID="hdnfldSub" runat="server" />
        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
            OnClick="btnReset_Click" />
            </ContentTemplate></asp:UpdatePanel>
            </div>
    </div>
    </div>
    </div>
    

    
    <script type="text/javascript" language="javascript">

//        function checkForFileTyp(ctrl) {
//            checkForFileType(ctrl, ['jpg', 'png', 'jpeg']);
//        }

        $(document).ready(function () {
            var elem = $("#mainContent_lblDescription");
            $("#mainContent_txtDescription").limiter(400, elem);

        });
        $("#mainContent_btnSubmit").click(function (e) {



            if (!ValidateDropdown('mainContent_ddlCatagoryNm', 'Catagory Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtTitle', 'Title')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtTitle')) {
                return false;
            };
            //            alert($("#mainContent_hdnFldFluPhoto").val());
            //$("#MyFileUploadControl").val()
            if ($("#mainContent_lblFluphoto").text() == "") {
                if ($("#mainContent_FluPhoto").val() == "") {

                    alert('Please Upload File!');
                    return false;
                }
            }

            if ($("#mainContent_hdnfldSub").val() == "") {
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                if (!confirm('Are you sure you want to Update?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        });



    </script>
</asp:Content>
