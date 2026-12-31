<%@ Page Title="" Language="C#" MasterPageFile="~/eadmin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="GerateQuareCode.aspx.cs" Inherits="eadmin_GerateQuareCode" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <asp:Panel ID="panelMessage" runat="server">
    <div class="mydialog">
        <div class="row">
            <div class="col-md-12 text-center">
                <img width="150px" height="50px" style="margin-top:10px"  src="../img/log.png" />
            </div>
            <div class="row">
                <div class="col-md-12 text-center">
                    <h3>Task Completed</h3>

                </div>
                <div class="row">
                    <div class="col-md-12 text-center">
                       <asp:Button ID="btnCloseMessage" runat="server" Text="OK" CssClass="btn btn-success" OnClick="btnCloseMessage_Click" />

                    </div>

                </div>

            </div>
        </div>


    </div>
       </asp:Panel>


     <asp:Panel ID="panel1" runat="server">
    <div class="mydialog">
        <div class="row">
            <div class="col-md-12 text-center">
                <img width="150px" height="50px" style="margin-top:10px"  src="../img/log.png" />
            </div>
            <div class="row">
                <div class="col-md-12 text-center">
                    <h3>QR Code Already Exists</h3>

                </div>
                <div class="row">
                    <div class="col-md-12 text-center">
                       <asp:Button ID="Button2" runat="server" Text="OK" CssClass="btn btn-success" OnClick="btnCloseMessage_Click" />

                    </div>

                </div>

            </div>
        </div>


    </div>
       </asp:Panel>

     <div class="container">
        <div class="row">
            <div class="col-md-12 col-sm-12">
                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h3>QR Code Certificate</h3>
                    </div>
                    <div class="panel-body">
                        <ul class="nav nav-tabs">

                            <li class="active"><a href="#update" data-toggle="tab">All Result</a>
                            </li>
                            <li class=""><a href="#addnew" data-toggle="tab">Add QR Code </a>
                            </li>
                           
                        </ul>

                        <div class="tab-content">

                            <div class="tab-pane fade active in" id="update">
                                <%--<h4>All Slides</h4>--%>
                                
                                <div class="col-md-12">
                                    <!--    Hover Rows  -->
                                    <asp:Panel ID="viewPanel" runat="server">
                                    <div class="panel panel-default">
                                        <div class="panel-heading">
                                            QR Code 
                                             <div class="pull-right">
                                                 <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDelete_Click" />
                                             </div>
                                             <div class="pull-right" style="margin-right:10px;">
                                                 <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" style="display:inline;">
                                                     <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by Certificate No / Image Name" style="display:inline-block;width:250px;" />
                                                     <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-info" OnClick="btnSearch_Click" style="display:inline-block;" />
                                                     <asp:Button ID="btnClearSearch" runat="server" Text="Clear" CssClass="btn btn-default" OnClick="btnClearSearch_Click" style="display:inline-block;" />
                                                 </asp:Panel>
                                             </div>
                                        </div>
                                        
                                            <div class="panel-body">
                                                <div class="dataTables_wrapper">
                                                    <div class="dataTables_length" style="margin-bottom:10px;">
                                                        <asp:Button ID="btnRegenerateSelected" runat="server" Text="Regenerate Selected QR Codes"
                                                            CssClass="btn btn-warning" OnClick="btnRegenerateSelected_Click" CausesValidation="false" />
                                                        <span id="selectedQrCount" style="margin-left:10px; font-weight:bold;">0 selected</span>
                                                        <label>Show
                                                            <asp:DropDownList ID="ddlPageSize" runat="server" CssClass="form-control input-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged">
                                                                <asp:ListItem Text="10" Value="10" />
                                                                <asp:ListItem Text="25" Value="25" />
                                                                <asp:ListItem Text="50" Value="50" />
                                                                <asp:ListItem Text="100" Value="100" />
                                                            </asp:DropDownList>
                                                            entries</label>
                                                    </div>
                                                <div class="table-responsive">
                                                    <table id="example" class="table table-striped table-bordered serverpaged" cellspacing="0" width="100%">
                                                        <thead>
                                                            <tr>
                                                               <th><label><input id="selectAllQR" type="checkbox" onclick="toggleAllQR(this)" /> Select all</label></th>
                                                                <th>QR Code </th>
                                                                 <th>Certificate</th>
                                                                  <th>Certificate No</th>
                                                                <th>QR Actions</th>
                                                            </tr>
                                                        </thead>

                                                        <tfoot>
                                                            <tr>
                                                                <th>Select</th>
                                                                <th>QR Code </th>
                                                                 <th>Certificate</th>
                                                                <th>Certificate No</th>
                                                                <th>QR Actions</th>
                                                            </tr>
                                                        </tfoot>

                                                        <tbody>
                                                            <asp:Repeater ID="rpSilder" runat="server" OnItemCommand="rpProduct_ItemCommand" OnItemDataBound="rpProduct_ItemDataBound">
                                                                <ItemTemplate>
                                                                    <tr>
                                                                       
                                                                <td><asp:CheckBox ID="sliderid" runat="server" Text='<%# Eval("id") %>' onclick="updateQRSelectionCount();" /></td>
                                                                <td>
                                                                    <img width="150" height="150" class="img-responsive" style="width:150px;height:150px;max-width:100%;object-fit:contain;" src='<%# GetQRImageUrl(Convert.ToString(Eval("imagename"))) %>' /></td>

                                                                          <td>
                                                                         <img width="150px" height="70px" class="img-responsive" src="slider/<%#Eval("imagename") %>" /></td>
                                                                         <td>


                                                                          <%#Eval("imagename") %>
                                                                        </td>
                                                              
                                                                        <td>
                                                                            <a href='<%# GetQRImageUrl(Convert.ToString(Eval("imagename"))) %>' download> Download</a>
                                                                            <asp:LinkButton ID="btnRegenerateQR" runat="server" Text="Regenerate QR"
                                                                                CommandName="RegenerateQR" CommandArgument='<%# Eval("imagename") %>' CausesValidation="false" />
                                                                        </td>
                                                               
                                                                    </tr>
                                                                </ItemTemplate>
                                                            </asp:Repeater>



                                                        </tbody>
                                                    </table>
                                                </div>
                                                <div class="row" style="margin-top:10px;">
                                                    <div class="col-md-6">
                                                        <div class="dataTables_info" role="status" aria-live="polite">
                                                            <asp:Label ID="lblInfo" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <div class="dataTables_paginate paging_simple_numbers">
                                                            <ul class="pagination">
                                                                <li class="paginate_button previous">
                                                                    <asp:LinkButton ID="btnPrev" runat="server" OnClick="btnPrev_Click">Previous</asp:LinkButton>
                                                                </li>
                                                                <asp:Repeater ID="rptPages" runat="server" OnItemCommand="rptPages_ItemCommand">
                                                                    <ItemTemplate>
                                                                        <li class="paginate_button <%# (bool)Eval("IsCurrent") ? "active" : "" %>">
                                                                            <asp:LinkButton ID="lnkPage" runat="server" CommandName="page" CommandArgument='<%# Eval("PageNum") %>' Visible='<%# !(bool)Eval("IsEllipsis") %>'><%# Eval("DisplayText") %></asp:LinkButton>
                                                                            <asp:Label ID="lblEllipsis" runat="server" Visible='<%# (bool)Eval("IsEllipsis") %>' Text="..."></asp:Label>
                                                                        </li>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                                <li class="paginate_button next">
                                                                    <asp:LinkButton ID="btnNext" runat="server" OnClick="btnNext_Click">Next</asp:LinkButton>
                                                                </li>
                                                            </ul>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                                
                                            </div>
                                        
                                      
                                    </div>
                                    <!-- End  Hover Rows  -->
                                </asp:Panel>
                                      <asp:Panel ID="updatePanel" runat="server" style="display:none;">
                                              <div class="panel panel-default">
                                    <div class="panel-heading">
                                        certificate Details For Update
                                    </div>
                                    <div class="panel-body">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                 <label>Site Section</label>
                                               <%-- <asp:DropDownList ID="cmbSiteSectionUp" runat="server" CssClass="form-control">
                                                    <asp:ListItem Value="1">Main Site</asp:ListItem>
                                                   
                                                </asp:DropDownList>--%>
                                            </div>
                                            <div class="form-group">
                                            <label>Certificate Image  * 1400X855px </label>
                                           <asp:FileUpload ID="sliderUploadUp" runat="server" class="form-control" />
                                        </div>
                                     <%--<div class="form-group">
                                            <label>Offer</label>
                                            <asp:TextBox ID="txtOfferUp" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                     <div class="form-group">
                                            <label>About Offer</label>
                                           <asp:TextBox ID="txtAboutOfferUp" runat="server" class="form-control"></asp:TextBox>
                                        </div>--%>
                                        <div class="form-group">
                                            <label>certificate</label>
                                            <asp:TextBox ID="txtLinkUp" runat="server" class="form-control"></asp:TextBox>
                                            
                                        </div>
                                         <div class="form-group" style="display:none;">
                                            <label>Is Visible ?</label>
                                             <asp:CheckBox ID="chkVisibleUp" Text="Do you want to display ?" class="form-control" runat="server" />
                                            
                                        </div>
                                      
                                     
                                         
                                         <div class="form-group">

                                             <asp:Button ID="btnUpdate" class="btn btn-success" runat="server" Text="Update" onclick="btnUpdate_Click" />
                                              <asp:Button ID="btnCancel" class="btn btn-danger" runat="server" Text="Cancel" OnClick="btnCancel_Click" 
                                                  />
                                        </div>

                                        </div>
                                       <div class="col-md-6">
                                            <div class="form-group">
                                            <label>Slider Image </label>
                                             <asp:Image CssClass="img-responsive" ID="sliderImage" runat="server" />
                                            
                                        </div>
                                       </div>
                                    </div>
                                    <div class="panel-footer text-muted">
                                    </div>
                                </div>
 
                                        </asp:Panel>
                                </div>


                            </div>





                            <div class="tab-pane fade" id="addnew">
                                <h4>Add Document</h4>
                                <div class="col-md-3"></div>
                                <div class="col-md-6">
                                <div class="panel panel-default">
                                    <div class="panel-heading">
                                        Certificate Details
                                    </div>
                                    <div class="panel-body">
                                        <div class="col-md-11">
                                            <div class="form-group" style="display:none;">
                                                 <label>Site Section</label>
                                                <asp:DropDownList ID="cmbSiteSection" runat="server" CssClass="form-control">
                                                    <asp:ListItem Value="1">Main Site</asp:ListItem>
                                                   
                                                </asp:DropDownList>
                                            </div>
                                             <div class="form-group" style="display:none;">
                                            <label>Certificate Image * 1400X855px</label>
                                           <asp:FileUpload ID="sliderUpload" AllowMultiple="true" runat="server" class="form-control" />
                                        </div>
                                     <%--<div class="form-group">
                                            <label>heading</label>
                                            <asp:TextBox ID="txtOffer" runat="server" class="form-control"></asp:TextBox>
                                        </div>--%>
                                     <div class="form-group">
                                            <label>Certifitcate No QR Code</label>
                                           <asp:TextBox ID="txtAboutOffer" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                       <%-- <div class="form-group" style="display:none;">
                                            <label>URL</label>
                                            <asp:TextBox ID="txtUrl" runat="server" class="form-control"></asp:TextBox>
                                            
                                        </div>--%>
                                         <div class="form-group" style="display:none;">
                                            <label>Is Visible ?</label>
                                             <asp:CheckBox ID="chkIsVisible" Text="Do you want to display ?" class="form-control" runat="server" />
                                            
                                        </div>
                                         <div class="form-group">

                                             <asp:Button ID="btnUpload" class="btn btn-success" runat="server" Text="Upload" onclick="btnUpload_Click"
                                                 />
                                              <asp:Button ID="Button1" class="btn btn-danger" runat="server" Text="Reset" 
                                                  />
                                        </div>

                                    
                                        </div>
                                    </div>
                                    <div class="panel-footer text-muted">
                                    </div>
                                </div>
                               </div>
                            </div>



                          
                          
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        function getQRCheckboxes() {
            return document.querySelectorAll("input[type='checkbox'][id*='sliderid']");
        }

        function updateQRSelectionCount() {
            var boxes = getQRCheckboxes();
            var selected = 0;
            for (var i = 0; i < boxes.length; i++) {
                if (boxes[i].checked) selected++;
            }
            var count = document.getElementById("selectedQrCount");
            if (count) count.textContent = selected + " selected";

            var selectAll = document.getElementById("selectAllQR");
            if (selectAll) {
                selectAll.checked = boxes.length > 0 && selected === boxes.length;
                selectAll.indeterminate = selected > 0 && selected < boxes.length;
            }
        }

        function toggleAllQR(source) {
            var boxes = getQRCheckboxes();
            for (var i = 0; i < boxes.length; i++) boxes[i].checked = source.checked;
            updateQRSelectionCount();
        }

        updateQRSelectionCount();
    </script>
</asp:Content>

