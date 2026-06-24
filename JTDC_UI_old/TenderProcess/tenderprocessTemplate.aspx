<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="tenderprocessTemplate.aspx.cs" Inherits="tenderprocessTemplate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        //indicate = true;
        MasterTitle = "Template Selection";
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div style="margin-left: 23%; margin-right: 20%; top: 20%">
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-sm-4 control-label">
                            Select Template Name</label>
                        <div class="col-sm-7">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rbtnTemplateName" RepeatDirection="Vertical" runat="server">
                                <asp:ListItem Selected="True" Value="1">Single Cover-Open Tender</asp:ListItem>
                                <asp:ListItem Value="2">Two Cover-Open Tender</asp:ListItem>
                                <asp:ListItem Value="3">Three Cover-Open Tender</asp:ListItem>
                            </asp:RadioButtonList>
                            <%--<span class="requireed">*</span>--%>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-12 text-center" style="padding-top: 10px;">
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Continue"
                                TabIndex="16" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
