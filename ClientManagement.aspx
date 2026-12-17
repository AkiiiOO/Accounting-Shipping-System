<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="ClientManagement.aspx.cs" Inherits="new_project.ClientManagement" %>

<asp:Content ID="ClientManagement" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-content">
        <div id="clientOverview">
            <h2>Client Management</h2>
            <hr class="sidebar-hr">
            
            <div class="ClientM-toolbar">
                <div class="toolbar-left">
                    <input type="text" id="searchClient" class="search-input" placeholder="Search Client..." onkeyup="filterClientCards(this.value)" />
                    <select id="filterStatus" class="filter-select">
                        <option value="all">All Status</option>
                        <option value="active">Active</option>
                        <option value="not-active">Not Active</option>
                    </select>
                </div>
                <div class="btn-right">
                    <button type="button" class="upload-btn" onclick="openUploadModal()">Upload </button>
                    <button type="button" class="add-newclient-btn" onclick="openNewClientModal()">+ Add New Client </button>
                </div>
            </div>
        </div>
        <!-- Client Table -->
        <div class="client-table-container">

            <h3>Client Records</h3>

            <table class="client-table">

                <thead>
                    <tr>
                        <th>Client ID</th>
                        <th>Client Type</th>
                        <th>Client Name</th>
                        <th>Contact Person</th>
                        <th>Contact Number</th>
                        <th>Status</th>
                    </tr>
                </thead>

                <tbody id="clientTableBody">
                    <tr>
                        <td colspan="6">Loading clients...</td>
                    </tr>
                </tbody>
            </table>
        </div>
        
        <!-- All Modal -->
        <!-- Upload Excel Modal -->
        <div class="modal-overlay" id="uploadExcelModal">
            <div class="client-modal upload-modal">

                <div class="modal-header">
                    <h2>Upload Client Records</h2>

                    <button type="button" onclick="closeUploadModal()"> &times;</button>
                </div>

                
                <div class="modal-body">

                    <!-- FILE SELECTION SECTION -->
                    <div id="excelUploadSection">

                        <div class="excel-drop-area" id="excelDropArea" onclick="document.getElementById('excelFileInput').click()">

                            <div class="upload-icon">&#128196;</div>
                            <h3>Drag and drop your Excel file here</h3>
                            <p>or click to browse your computer</p>
                            <span>Supported file: .xlsx</span>

                            <input type="file" id="excelFileInput" accept=".xlsx,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" style="display:none;" />

                        </div>

                        <div id="selectedExcelFile" style="display:none;">
                            <p>Selected file:</p>
                            <span id="excelFileName"></span>
                            <button type="button" onclick="removeExcelFile()">Remove</button>
                        </div>

                    </div>


                    <!-- EXCEL PREVIEW SECTION -->
                    <div id="excelPreviewSection" style="display:none;">

                        <h3>Preview Client Records</h3>

                        <p id="excelPreviewMessage">
                            Review the records before importing them.
                        </p>

                        <div class="excel-preview-table-container">

                            <table class="excel-preview-table">

                                <thead>
                                    <tr>
                                        <th>Client Type</th>
                                        <th>Client Name</th>
                                        <th>Contact Person</th>
                                        <th>Contact Number</th>
                                    </tr>
                                </thead>

                                <tbody id="excelPreviewTableBody">
                                </tbody>

                            </table>

                        </div>

                        <p id="excelPreviewCount"></p>
                        
                        <div class="excel-import-actions">
                            <button type="button" id="importExcelBtn" onclick="importExcelClients()">Import Clients </button>
                        </div>
                        
                    </div>

                </div>
                
                <div class="modal-footer">
                    <button type="button" onclick="closeUploadModal()"> Cancel </button>

                    <button type="button" id="continueExcelUploadBtn" disabled onclick="continueExcelUpload()">Continue</button>
                </div>
            </div>
        </div>
        
        <!-- Add Client Modal -->
        <div class="modal-overlay" id="addClientModal">
            <div class="client-modal">
                <!-- Modal Header -->
                <div class="modal-header">
                    <div>
                        <h2>Add New Client</h2>
                        <p>Enter the client's information below.</p>
                    </div>

                    <button type="button" class="modal-close" onclick="closeClientModal()">&times;</button>
                </div>
                <!-- Indicator / Notification Area -->
                <div id="clientFormIndicator" class="client-form-indicator">
                
                </div>
                <!-- Horizontal Tabs -->
                <div class="client-tabs">
                    <button type="button" class="client-tab active"
                        onclick="showClientTab('basicTab', this)">
                        Basic Information
                    </button>

                    <button type="button" class="client-tab"
                        onclick="showClientTab('contactTab', this)">
                        Contact Details
                    </button>

                    <button type="button" class="client-tab"
                        onclick="showClientTab('addressTab', this)">
                        Address Information
                    </button>

                    <button type="button" class="client-tab"
                        onclick="showClientTab('arrangementTab', this)">
                        Client Arrangement
                    </button>
                </div>
                 <!-- Modal Body -->
                <div class="modal-body">
                     <!-- BASIC INFORMATION -->
                    <div class="client-tab-content active" id="basicTab">

                        <div class="section-heading">
                            <h3>Basic Information</h3>
                            <p>Enter the client's basic identification details.</p>
                        </div>

                        <div class="form-row">
                            <div class="form-group">
                                <label>Client Classification <span>*</span></label>
                                <select id="ddlClientType" class="form-control" runat="server">
                                    <option value="">Select classification</option>
                                    <option value="Business">Business</option>
                                    <option value="Individual">Individual</option>
                                </select>
                            </div>

                            <div class="form-group">
                                <label>Client Status</label>
                                <select id="ddlClientStatus" class="form-control" runat="server">
                                    <option value="1">Active</option>
                                    <option value="0">Inactive</option>
                                </select>
                            </div>
                        </div>

                        <div class="form-group">
                            <label>Company / Individual Name <span>*</span></label>
                            <input type="text" id="txtClientName" class="form-control" runat="server" placeholder="Enter company or individual name"> 
                        </div>

                        <div class="form-row">
                            <div class="form-group">
                                <label>Trade Name</label>
                                <input type="text" id="txtTradeName" class="form-control" runat="server" placeholder="Enter trade name">
                            </div>

                            <div class="form-group">
                                <label>Tax Identification Number (TIN)</label>
                                <input type="text" id="txtTIN" class="form-control" runat="server" placeholder="Enter TIN">
                            </div>
                        </div>

                        <div class="form-group">
                            <label>Business Registration Number</label>
                            <input type="text" id="txtRegistrationNumber" class="form-control" runat="server" placeholder="Enter registration number">
                        </div>
                    </div>
                
                    <!-- CONTACT DETAILS -->
                    <div class="client-tab-content" id="contactTab">

                        <div class="section-heading">
                            <h3>Contact Details</h3>
                            <p>Provide the client's contact information.</p>
                        </div>

                        <div class="form-row">
                            <div class="form-group">
                                <label>Contact Person <span>*</span></label>
                                <input type="text" id="txtContactPerson" class="form-control" runat="server" placeholder="Enter contact person">
                            </div>

                            <div class="form-group">
                                <label>Position</label>
                                <input type="text" id="txtPosition" class="form-control" runat="server" placeholder="Enter position">
                            </div>
                        </div>

                        <div class="form-row">
                            <div class="form-group">
                                <label>Contact Number <span>*</span></label>
                                <input type="text" id="txtContactNumber" class="form-control" runat="server" placeholder="Enter contact number">
                            </div>

                            <div class="form-group">
                                <label>Alternative Number</label>
                                <input type="text" id="txtAlternativeNumber" class="form-control" runat="server" placeholder="Enter alternative number">
                            </div>
                        </div>

                        <div class="form-group">
                            <label>Email Address</label>
                            <input type="text" id="txtEmailAddress" class="form-control" runat="server" placeholder="Enter email address">
                        </div>

                    </div>
                    
                    <!-- ADDRESS INFORMATION -->
                    <div class="client-tab-content" id="addressTab">

                        <div class="section-heading">
                            <h3>Address Information</h3>
                            <p>Provide the client's business and billing addresses.</p>
                        </div> 

                        <div class="form-group">
                            <label>Business Address <span>*</span></label>
                            <textarea id="txtBusinessAddress" class="form-control" runat="server" placeholder="Enter complete business address"></textarea>
                        </div>

                        <div class="same-address">
                            <input type="checkbox" id="sameBillingAddress" runat="server">
                            <label for="sameBillingAddress">
                                Billing address is the same as business address
                            </label>
                        </div>

                        <div class="form-group">
                            <label>Billing Address</label>
                            <textarea id="txtBillingAddress" class="form-control" runat="server" placeholder="Enter complete billing address"></textarea>
                        </div>

                    </div>
                    <!-- CLIENT ARRANGEMENT -->
                    <div class="client-tab-content" id="arrangementTab">

                        <div class="section-heading">
                            <h3>Client Arrangement</h3>
                            <p>Specify the client's relationship and business arrangement.</p>
                        </div>

                        <div class="form-row">
                            <div class="form-group">
                                <label>Client Relationship</label>
                                <select id="ddlClientRelationship" class="form-control" runat="server">
                                    <option value="">Select relationship</option>
                                    <option value="New Client">New Client</option>
                                    <option value="Existing Client">Existing Client</option>
                                </select>
                            </div>

                            <div class="form-group">
                                <label>Engagement Type</label>
                                <select id="ddlEngagementType" class="form-control" runat="server">
                                    <option value="">Select arrangement</option>
                                    <option value="One-time">One-time</option>
                                    <option value="Regular">Regular</option>
                                    <option value="Contractual">Contractual</option>
                                </select>
                            </div>
                        </div>

                        <div class="form-group">
                            <label>Acquisition Source</label>
                            <select id="ddlAcquisitionSource" class="form-control" runat="server">
                                <option value="">Select source</option>
                                <option value="Direct">Direct</option>
                                <option value="Referral">Referral</option>
                                <option value="Agent / Broker">Agent / Broker</option>
                                <option value="Other">Other</option>
                            </select>
                        </div>

                        <div class="form-group">
                            <label>Remarks</label>
                            <textarea id="txtRemarks" class="form-control" runat="server" placeholder="Enter additional notes about the client"></textarea>
                        </div>

                    </div>
                </div>
                <!-- Modal Footer -->
                <div class="modal-footer">

                    <button type="button" class="btn-cancel" onclick="closeClientModal()">Cancel</button>

                    <div class="footer-actions">
                        <button type="button" class="btn-previous" id="previousClientTab" onclick="changeClientTab(-1)"> Previous </button>

                        <button type="button" class="btn-next" id="nextClientTab" onclick="changeClientTab(1)"> Next </button>

                        <button type="button" class="btn-save" onclick="saveClient()"> Save Client </button>
                    </div>

                </div>
            </div>
        </div>
    </div>

</asp:Content>