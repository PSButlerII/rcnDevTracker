$(document).ready(function () {
  // $("#search-input").on("keyup", function () {
  //    // call the search function here
  //    search();
  // });

  $('.read-more-link').on('click', function (e) {
    e.preventDefault()
    const projectDescription = $(this).closest('p').find('.project-description-full').text()
    $('#project-description-modal-text').text(projectDescription)

    const scrollPos = $(window).scrollTop()
    $('.modal-dialog').css('top', scrollPos + 20) // 20px offset from the top

    $('#project-description-modal').modal('show')
    $('.close').on('click', function () {
      $('#project-description-modal').modal('hide')
    })
  })

  $('.project-notes-link').click(function (e) {
    e.preventDefault()
    const fullNotes = $(this).closest('p').find('.project-notes-full').text().trim()
    $('#project-notes-modal-text').text(fullNotes)
    const scrollPos = $(window).scrollTop()
    $('.modal-dialog').css('top', scrollPos + 20) // 20px offset from the top

    $('#project-notes-modal').modal('show')
    $('.close').on('click', function () {
      $('#project-notes-modal').modal('hide')
    })
  })
})

//    let table;
//    // Initialize DataTable
//    table = $('table').DataTable({
//        // DataTables options
//        columnDefs: [
//            {
//                targets: 0, // Hide the first column
//                visible: false,
//            },
//            {
//                targets: 1, // Hide the second column
//                visible: false
//            },
//            {
//                targets: 2, // Hide the second column
//                visible: true
//            },
//            {
//                targets: 3, // Hide the second column
//                visible: true
//            },
//            {
//                targets: 4, // Hide the second column
//                visible: false
//            },
//            {
//                targets: 5, // Hide the second column
//                visible: false
//            },
//            {
//                targets: 6, // Hide the second column
//                visible: true
//            },

//            {
//                targets: 7, // Hide the second column
//                visible: false
//            },
//            {
//                targets: 8, // Hide the second column
//                visible: false
//            },
//            {
//                targets: 9, // Hide the second column
//                visible: false
//            },
//            {
//                targets: 10, // Hide the second column
//                visible: false
//            },
//            {
//                targets: 11, // Hide the second column
//                visible: true
//            },
//            {
//                targets: 12, // Hide the second column
//                visible: true
//            },
//            {
//                targets: 13, // Hide the second column
//                visible: true
//            },
//            {
//                targets: 14, // Hide the second column
//                visible: false
//            }
//        ],
//        dom: 'fBrtip', // Add column visibility controls to the DataTable
//        buttons: [
//            {
//                extend: 'colvis',
//                text: 'Hide/Show Columns',
//                collectionLayout: 'fixed two-column',
//                postfixButtons: ['colvisRestore'],
//            },
//        ],  // Enable column visibility controls
//        initComplete: function () {
//            $('.dataTables_wrapper').addClass('dt-custom');
//        }
//    });

//    // Function to check if the current view is different from the default one
//    function isTableViewModified() {
//        const defaultColumnVisibility = [
//            false, false, true, true, false, false, true, false, false, false, false, true, true, true, false, true, true, true, true, true, true, true

//        ];
//        const currentColumnVisibility = table.columns().visible().toArray();
//        JSON.stringify(currentColumnVisibility) !== JSON.stringify(defaultColumnVisibility) ? console.log("true:::") : console.log("false");
//        console.log("Current visibility", JSON.stringify(currentColumnVisibility) + ": " + "Default visibility: ",JSON.stringify(defaultColumnVisibility));
//        return JSON.stringify(currentColumnVisibility) !== JSON.stringify(defaultColumnVisibility);
//    }

//    // Save the current column visibility settings
//    $("#save-view").on("click", function () {
//        const columnVisibility = table.columns().visible().toArray();
//        const viewName = prompt("Please enter a name for this view:");

//        if (viewName === null || viewName.trim() === "") {
//            alert("Please provide a valid name for the view.");
//            return;
//        }

//        const UserID = $(".UserID").val();
//        // Send the settings to the server
//        $.ajax({
//            url: SaveColumnVisibilitySettings,
//            method: 'POST',
//            data: {
//                userId: UserID, // Replace with the actual user ID
//                viewName: viewName,
//                columnVisibility: JSON.stringify(columnVisibility),
//            },
//            success: function () {
//                alert('View saved successfully!');
//                loadTableViews(); // Refresh the dropdown list
//            },
//        });
//    });

//    // DeleteColumnVisibilitySettings
//    $("#delete-view").on("click", function () {
//        const UserID = $(".UserID").val();

//        $.ajax({
//            url: DeleteColumnVisibilitySettings,
//            method: 'POST',
//            data: {
//                userId: UserID, // Replace with the actual user ID
//                viewId: viewId,
//            },
//            success: function () {
//                alert('View deleted successfully!');
//                loadTableViews(); // Refresh the dropdown list
//            },
//        });
//    });

//    // GetTableViews
//    function loadTableViews() {
//        const UserID = $(".UserID").val();

//        $.ajax({
//            url: GetTableViews,
//            method: 'GET',
//            dataType:"json",
//            data: {
//                userId: UserID, // Replace with the actual user ID
//            },
//                success: function (response) {
//                    const views = response.$values;
//                    console.log(views); // Add this line
//                    // Update the dropdown list with the table views
//                    const dropdown = $("#table-views");
//                    dropdown.empty();
//                        views.forEach(view => {
//                            dropdown.append(`<option value="${view.id}">${view.name}</option>`);
//                        });
//                },
//        });
//    }

//    $("#table-views").on("click", function () {
//        loadTableViews();
//     });

//    function loadSelectedTableViews() {
//        // GetTableView
//        $.ajax({
//            url: GetTableView,
//            method: 'GET',
//                data: {
//                    userId: UserID, // Replace with the actual user ID
//                    viewId: viewId,
//                },
//                success: function (view) {
//                    const columnVisibility = JSON.parse(view.columnVisibility);
//                    table.columns().visible(columnVisibility);
//                },
//        });

//    }

//    // Prompt the user to save the current view when navigating away from the page
//    window.addEventListener("beforeunload", function (e) {
//        if (isTableViewModified()) {
//            const confirmationMessage = "Do you want to save the current view?";
//            (e || window.event).returnValue = confirmationMessage;
//            return confirmationMessage;
//        }
//    });

//    function saveTableView() {
//        const viewName = prompt("Please enter a name for this view:");

//        if (viewName === null || viewName.trim() === "") {
//            alert("Please provide a valid name for the view.");
//            return;
//        }
//        const UserID = $("#UserID").val();

//        const visibleColumns = table.columns().visible().toArray();
//        const data = {
//            userId: UserID,
//            viewName: viewName,
//            visibleColumns: visibleColumns
//        };

//        $.ajax({
//            type: "POST",
//            url: SaveColumnVisibilitySettings,
//            data: JSON.stringify(data),
//            contentType: "application/json; charset=utf-8",
//            success: function (response) {
//                // Handle success, e.g., by updating the dropdown list
//                loadTableViews();
//            },
//            error: function (error) {
//                // Handle error, e.g., by displaying an error message
//                console.error("Error saving table view:", error);
//            }
//        });
//    }
