function openNewClientModal() {

    var modal = document.getElementById("addClientModal");

    if (!modal) {
        console.error("Add Client Modal was not found.");
        return;
    }

    modal.style.display = "flex";

    currentClientTab = 0;

    // Display the first tab
    var tabs = document.getElementsByClassName("client-tab");

    if (tabs.length > 0) {
        showClientTab("basicTab", tabs[0]);
    }

    updateClientTabButtons();
}

function closeClientModal() {

    var modal = document.getElementById("addClientModal");

    if (modal) {
        modal.style.display = "none";
    }
}



var currentClientTab = 0;

var clientTabIds = [
    "basicTab",
    "contactTab",
    "addressTab",
    "arrangementTab"
];

function showClientTab(tabId, button) {

    var contents = document.getElementsByClassName("client-tab-content");
    var tabs = document.getElementsByClassName("client-tab");

    for (var i = 0; i < contents.length; i++) {
        contents[i].classList.remove("active");
    }

    for (var i = 0; i < tabs.length; i++) {
        tabs[i].classList.remove("active");
    }

    document.getElementById(tabId).classList.add("active");
    button.classList.add("active");

    currentClientTab = clientTabIds.indexOf(tabId);

    updateClientTabButtons();
}

function changeClientTab(direction) {

    var nextIndex = currentClientTab + direction;

    if (nextIndex < 0 || nextIndex >= clientTabIds.length) {
        return;
    }

    var tabs = document.getElementsByClassName("client-tab");

    showClientTab(clientTabIds[nextIndex], tabs[nextIndex]);
}

function updateClientTabButtons() {

    var previousButton = document.getElementById("previousClientTab");
    var nextButton = document.getElementById("nextClientTab");

    var saveButton = document.querySelector(".btn-save");

    // Stop if the modal buttons are not available
    if (!previousButton || !nextButton || !saveButton) {
        return;
    }

    previousButton.style.display =
        currentClientTab === 0 ? "none" : "inline-block";

    nextButton.style.display =
        currentClientTab === clientTabIds.length - 1
            ? "none"
            : "inline-block";

    saveButton.style.display =
        currentClientTab === clientTabIds.length - 1
            ? "inline-block"
            : "none";
}

//Saving client
function saveClient() {

    var clientType = document.querySelector("[id$='ddlClientType']").value;
    var clientName = document.querySelector("[id$='txtClientName']").value.trim();

    console.log("Client Type: " + clientType);
    console.log("Client Name: " + clientName);

    if (clientType === "" || clientName === "") {
        alert("Please enter Client Type and Client Name.");
        return;
    }

    var xhr = new XMLHttpRequest();

    var url = window.location.pathname + "/SaveClient";

    console.log("Request URL: " + url);

    xhr.open("POST", url, true);

    xhr.setRequestHeader(
        "Content-Type",
        "application/json; charset=utf-8"
    );

    xhr.onreadystatechange = function() {

        if (xhr.readyState === 4) {

            console.log("HTTP Status: " + xhr.status);
            console.log("Response: " + xhr.responseText);

            if (xhr.status === 200) {

                var response = JSON.parse(xhr.responseText);

                alert(response.d);

                closeClientModal();

                loadClients();

            } else {

                alert("Unable to save client. Check the console.");

            }
        }
    };

    var data = {
        clientType: clientType,
        clientName: clientName
    };

    // BREAKPOINT 5: Check the data being sent
    xhr.send(JSON.stringify(data));
}


function validateClientForm() 
{

}

//loading the client table
function loadClients() {

    var xhr = new XMLHttpRequest();

    var url = "ClientManagement.aspx/GetClients";

    xhr.open("POST", url, true);

    xhr.setRequestHeader(
        "Content-Type",
        "application/json; charset=utf-8"
    );

    xhr.onreadystatechange = function() {

        if (xhr.readyState === 4) {

            if (xhr.status === 200) {

                var response = JSON.parse(xhr.responseText);
                var clients = response.d;

                var tableBody = document.getElementById("clientTableBody");

                if (!tableBody) {
                    return;
                }

                tableBody.innerHTML = "";

                if (clients.length === 0) {
                    tableBody.innerHTML =
                        "<tr><td colspan='6'>No clients found.</td></tr>";
                    return;
                }

                for (var i = 0; i < clients.length; i++) {

                    var client = clients[i];

                    var row = document.createElement("tr");

                    var values = [
                        client.ClientID,
                        client.ClientType,
                        client.ClientName,
                        client.ContactPerson,
                        client.ContactNumber,
                        client.ClientStatus
                    ];

                    for (var j = 0; j < values.length; j++) {

                        var cell = document.createElement("td");

                        // Display values as text, not HTML
                        cell.textContent = values[j] || "";

                        row.appendChild(cell);
                    }

                    tableBody.appendChild(row);
                }

            } else 
            {
                console.log("Unable to load clients.");
                console.log("HTTP Status:", xhr.status);
                console.log("Request URL:", url);
                console.log("Server Error:", xhr.responseText);
            }
        }
    };

    xhr.send("{}");
}



// UPLOAD EXCEL

var selectedExcel = null;

var previewedExcelClients = [];

// Open upload modal
function openUploadModal() {

    var modal = document.getElementById("uploadExcelModal");

    if (!modal) {
        console.error("Upload modal not found.");
        return;
    }

    modal.style.display = "flex";

    initializeExcelUpload();
}


// Close upload modal
function closeUploadModal() {

    var modal = document.getElementById("uploadExcelModal");

    if (modal) {
        modal.style.display = "none";
    }
}
    
// Initialize upload events
function initializeExcelUpload() {

    var fileInput = document.getElementById("excelFileInput");
    var dropArea = document.getElementById("excelDropArea");

    if (!fileInput || !dropArea) {
        console.error("Excel upload elements not found.");
        return;
    }

    // File browser selection
    fileInput.onchange = function() {

        if (this.files.length > 0) {
            handleExcelFile(this.files[0]);
        }

    };

    // Prevent input click from bubbling to drop area
    fileInput.onclick = function(e) {
        e.stopPropagation();
    };

    // Dragging file over the area
    dropArea.ondragover = function(e) {

        e.preventDefault();
        e.stopPropagation();

        this.classList.add("drag-over");

    };

    // Leaving the area
    dropArea.ondragleave = function(e) {

        e.preventDefault();

        this.classList.remove("drag-over");

    };

    // Dropping a file
    dropArea.ondrop = function(e) {

        e.preventDefault();
        e.stopPropagation();

        this.classList.remove("drag-over");

        if (e.dataTransfer.files.length > 0) {
            handleExcelFile(e.dataTransfer.files[0]);
        }

    };
}


// Validate selected file
function handleExcelFile(file) {

    if (!file) {
        return;
    }

    // Check file extension
    var fileName = file.name.toLowerCase();

    if (fileName.substring(fileName.lastIndexOf(".")) !== ".xlsx") {
        alert("Please select an Excel .xlsx file.");
        return;
    }

    selectedExcel = file;

    document.getElementById("excelFileName").textContent = file.name;

    document.getElementById("selectedExcelFile").style.display = "block";

    document.getElementById("continueExcelUploadBtn").disabled = false;
    
}

// Remove selected file
function removeExcelFile() {

    selectedExcel = null;

    document.getElementById("excelFileInput").value = "";

    document.getElementById("selectedExcelFile").style.display = "none";

    document.getElementById("continueExcelUploadBtn").disabled = true;

}
// Continue

function continueExcelUpload() {

    if (!selectedExcel) {
        alert("Please select an Excel file first.");
        return;
    }

    var button = document.getElementById("continueExcelUploadBtn");

    button.disabled = true;
    button.textContent = "Reading Excel...";

    var formData = new FormData();
    formData.append("excelFile", selectedExcel);

    var xhr = new XMLHttpRequest();

    xhr.open("POST", "ClientExcelPreview.ashx", true);

    xhr.onreadystatechange = function() {

        if (xhr.readyState === 4) {

            button.disabled = false;
            button.textContent = "Continue";

            if (xhr.status === 200) {

                try {

                    var response = JSON.parse(xhr.responseText);

                    if (!response.success) {
                        alert(response.message);
                        return;
                    }

                    displayExcelPreview(response.clients);

                }
                catch (error) {
                    alert("Unable to read the server response.");
                    console.log(xhr.responseText);
                }

            } else {

                alert("Upload failed. Please check the server.");
                console.log(xhr.responseText);

            }
        }
    };

    xhr.send(formData);
}


function displayExcelPreview(clients) {

    previewedExcelClients = clients;
    
    var tableBody = document.getElementById("excelPreviewTableBody");

    tableBody.innerHTML = "";

    for (var i = 0; i < clients.length; i++) {

        var client = clients[i];

        var row = document.createElement("tr");

        var values = [
            client.ClientType,
            client.ClientName,
            client.ContactPerson,
            client.ContactNumber
        ];

        for (var j = 0; j < values.length; j++) {

            var cell = document.createElement("td");

            cell.textContent = values[j] || "";

            row.appendChild(cell);
        }

        tableBody.appendChild(row);
    }

    document.getElementById("excelPreviewCount").textContent =
        "Total records: " + clients.length;

    document.getElementById("excelUploadSection").style.display = "none";

    document.getElementById("excelPreviewSection").style.display = "block";

}


// Prevent browser from opening dropped files
document.addEventListener("dragover", function(e) {
    e.preventDefault();
});

document.addEventListener("drop", function(e) {
    e.preventDefault();
});


function importExcelClients() {

    if (previewedExcelClients.length === 0) {
        alert("There are no client records to import.");
        return;
    }

    var button = document.getElementById("importExcelBtn");

    button.disabled = true;
    button.textContent = "Importing...";

    var xhr = new XMLHttpRequest();

    xhr.open("POST", "ClientManagement.aspx/ImportClients", true);

    xhr.setRequestHeader(
        "Content-Type",
        "application/json; charset=utf-8"
    );

    xhr.onreadystatechange = function() {

        if (xhr.readyState === 4) {

            button.disabled = false;
            button.textContent = "Import Clients";

            if (xhr.status === 200) {

                try {

                    var response = JSON.parse(xhr.responseText);
                    var result = response.d;

                    if (result.Success) {

                        alert(result.Message);

                        previewedExcelClients = [];

                        closeUploadModal();

                        document.getElementById("excelPreviewSection").style.display = "none";
                        document.getElementById("excelUploadSection").style.display = "block";

                        removeExcelFile();

                        loadClients();

                    } else {

                        alert(result.Message);

                    }

                }
                catch (error) {
                    alert("Unable to process the import response.");
                    console.log(xhr.responseText);
                }

            } else {

                alert("Import request failed. Please check the server.");
                console.log(xhr.responseText);

            }
        }
    };

    xhr.send(JSON.stringify({clients: previewedExcelClients}));
}
