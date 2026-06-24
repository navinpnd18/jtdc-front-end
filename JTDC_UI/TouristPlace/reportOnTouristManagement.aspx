<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="reportOnTouristManagement.aspx.cs" Inherits="JTDC_UI.TouristPlace.reportOnTouristManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "Tourist Report";
    
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   <div class="table-responsive" id="viewTable">
                            <table class="table table-bordered table-striped table-hover">
                                <tbody>
                                    <tr>
                                        <td align="center" width="40">
                                            <i class="fa fa-list-alt"></i>
                                        </td>
                                        <td>
                                            <a href="reportTouristPlaces.aspx?linkm=<%=Request.QueryString["linkm"] %>&linkn=<%=Request.QueryString["linkn"] %>&ranNum=<%=Session["RandomNo"]%>&btn=<%= Request.QueryString["btn"] %>&tab=<%= Request.QueryString["tab"] %>" title="Report On Tax details"><strong>Report on Tourist places</strong>
                                            </a>
                                        </td>
                                    </tr>
                                     
                                </tbody>
                            </table>
                        </div>
    
</asp:Content>
