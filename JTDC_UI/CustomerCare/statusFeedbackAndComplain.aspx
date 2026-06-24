<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="statusFeedbackAndComplain, App_Web_statusfeedbackandcomplain.aspx.51d5d067" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation"
    TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
     MasterTitle = "Status Report";
    
     printMe = true;
     backMe = true;   
        </script>
        <style type="text/css">
        .page-numbers
        {
            border: 1px solid #d4dfe3;
            color: #2283c5;
            display: block;
            float: left;
            font-size: 9pt;
            margin-right: 3px;
            padding: 4px;
            text-decoration: none;
            background-color: #fafafa;
        }
        
        .page-numbers.current
        {
            background-color: #2283c5;
            border: 1px solid #d4dfe3;
            color: white;
            font-weight: bold;
        }
        
        .page-numbers.next, .page-numbers.prev
        {
            border: 1px solid #d4dfe3;
            font-size: 10pt;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
    <div class="searchTable">
       
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td width="20%">
                    From date</td>
                <td align="center" width="10">
                    :</td>
                <td width="20%">
                  <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
              
                </td>
                <td width="20%">
                    To date</td>
                <td width="1%">
                    :</td>
                <td width="20%">
                    <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td width="20%">
                Enter 
                    Token No</td>
                <td align="center" width="10">
                    :</td>
                <td width="20%">
                 
                    <asp:TextBox ID="TextBox1" PlaceHolder="Token No" runat="server"  CssClass="form-control"></asp:TextBox>
              
                </td>
                <td width="20%">
                    <input class="btn btn-success btn-sm" type="submit" value="View" /></td>
                <td width="1%">
                    &nbsp;</td>
                <td width="20%">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </div>
    </div>



   
    <h4 id="H1" class="modal-title">
                &nbsp;Complaint Details</h4>
     <%-- <div style="float: right" id="divPagingShow" runat="server">
                                        <span class="text-muted">
                                            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                                            -
                                            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                                            of
                                            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
                                            <asp:DropDownList ID="ddlsize" runat="server" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged"
                                                AutoPostBack="true">
                                                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                                                <asp:ListItem Value="20">20</asp:ListItem>
                                                <asp:ListItem Value="50">50</asp:ListItem>
                                                <asp:ListItem Value="100">100</asp:ListItem>
                                                <asp:ListItem Value="500">500</asp:ListItem>
                                            </asp:DropDownList>
                                        </span>
                                        <asp:HiddenField ID="hdnTotalCount" runat="server" />
                                    </div>--%>
         <div class="table-responsive">
     <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="50">
                        SL #</th>
                    <th>
                        Token No</th>
                    <th>
                        Complaint Name</th>
                    <th>
                        Complaint
                        Details</th>
                    <th>
                        Complaint
                        Status</th>
                    <th>
                        Complaint
                        Date</th>
                    <th>
                        Location</th>
                    <th class="noPrint">
                        Details</th>
                </tr>
            </thead>
            <tr>
                <td>
                    1</td>
                <td>
                    20151000001</td>
                <td>
                    Bhagya</td>
                <td>
                    Violation</td>
                <td>
                    Inprogress</td>
                <td>
                    10-11-2015</td>
                <td>
                    Ranchi</td>
                <td class="noPrint">
               
                                        <a href="#" data-toggle="modal" data-target="#myModaltakeAction" class="btn btn-success btn-xs"><i class="fa fa-eye"></i></a></td>
            </tr>
            <tr>
                <td>
                    2</td>
                <td>
                    20151000002</td>
                <td>
                    Rahul</td>
                <td>
                    Falsifying data</td>
                <td>
                    Inprogress</td>
                <td>
                    10-11-2015</td>
                <td>
                    Bokaro</td>
                <td class="noPrint">
                     <a href="#" data-toggle="modal" data-target="#myModaltakeAction" class="btn btn-success btn-xs"><i class="fa fa-eye"></i></a>&nbsp;</td>
            </tr>
            <tr>
                <td>
                    3</td>
                <td>
                    20151000003</td>
                <td>
                    Rahul</td>
                <td>
                    Research misconduct</td>
                <td>
                    Resolved</td>
                <td>
                    11-11-2015</td>
                <td>
                    Palamu</td>
                <td class="noPrint">
                    <a href="#" data-toggle="modal" data-target="#myModaltakeAction" class="btn btn-success btn-xs"> <i class="fa fa-eye"></i></a></td>
            </tr>
            <tr>
                <td>
                    4</td>
                <td>
                    20151000004</td>
                <td>
                    Raghab</td>
                <td>
                    Provision of falsified records</td>
                <td>
                    Resolved</td>
                <td>
                    12-11-2015</td>
                <td>
                    Dhanbad</td>
                <td class="noPrint">
                     <a href="#" data-toggle="modal" data-target="#myModaltakeAction" class="btn btn-success btn-xs"><i class="fa fa-eye"></i></a></td>
            </tr>
        </table>
    </div>
    </div>
<%--<div style="float: right;" class="noPrint" id="divPaging" runat="server">
                                        <uc1:Pagingnation ID="uclPager" runat="server" />
                                        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                                    </div>
--%>


    <div class="modal fade" id="myModaltakeAction" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" >
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H2">Complaint Details</h4>
      </div>
      <div class="modal-body">
       <div class="table-responsive">
        <div class="form-horizontal">
          <div class="well well-sm custom_color">
        <div class="addTable">
    
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td width="40%">Token No</td>
                    <td width="1%">:</td>
                    <td width="20%">20151000004</td>
                    
                  </tr>
                   <tr>
                    <td width="40%">Complaint Name</td>
                    <td>:</td>
                    <td width="20%">Rahul</td>
                   
                  </tr>
                     <tr>
                    <td width="40%">Complaint Catagory</td>
                    <td>:</td>
                    <td width="40%">Inter district related Permit</td>
                    
                  </tr>
                     <tr>
                    <td width="40%">Complaint Detail</td>
                    <td>:</td>
                    <td>Falsifying data</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>
                        &nbsp;</td>
                  </tr>
                     <tr>
                    <td width="40%">Complaint&nbsp; Status</td>
                    <td>:</td>
                    <td>InProgress </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>
                        &nbsp;</td>
                  </tr>
                                      
                     <tr>
                    <td width="40%">Complaint Date</td>
                    <td>:</td>
                    <td>10-11-2015 </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>
                        &nbsp;</td>
                  </tr>
                                      
                     <tr>
                    <td width="40%">Location</td>
                    <td>:</td>
                    <td>Dhanbad</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>
                        &nbsp;</td>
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
</asp:Content>
