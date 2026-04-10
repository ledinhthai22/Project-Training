(function () {

    var _reloadDataTable = null;

  
    var connection = new signalR.HubConnectionBuilder()
        .withUrl("/library-system")
        .withAutomaticReconnect()
        .configureLogging(signalR.LogLevel.Information)
        .build();

    connection.on("ChangedDataTable", function (data) {
        console.log("SignalR [ChangedDataTable] received:", data);
        if (typeof _reloadDataTable === 'function') {
            _reloadDataTable();
        }
    });

    function startConnection() {
        connection.start()
            .then(function () {
                console.log("SignalR connected! Transport: " + connection.connection.transport.constructor.name);
            })
            .catch(function (err) {
                console.error("SignalR connection error:", err);
                setTimeout(startConnection, 5000);
            });
    }

    startConnection(); 

    
    jQuery(function ($) {

       
        function initDataTable() {
            var $table = $('#ApprovalTable');
            if ($table.length === 0) return;

            if ($.fn.DataTable.isDataTable($table)) {
                $table.DataTable().destroy();
            }

            $table.DataTable({
                ajax: function (data, callback) {
                    abp.ajax({
                        url: abp.appPath + 'Borrowbooks/GetApprovalDataTable',
                        type: 'GET',
                        data: { filter: '' }
                    }).done(function (res) {
                        var items = res && (res.data || res.result || res.items || res);
                        callback({ data: Array.isArray(items) ? items : [] });
                    }).fail(function (e) {
                        console.error('GetApprovalDataTable failed', e);
                        callback({ data: [] });
                    });
                },
                autoWidth: false,
                deferRender: true,
                responsive: true,
                paging: true,
                searching: false,
                ordering: true,
                info: true,
                lengthMenu: [10, 25, -1],
                pageLength: 10,
                columns: [
                    {
                        data: null,
                        orderable: false,
                        searchable: false,
                        render: function (data, type, row) {
                            return '<input type="checkbox" class="approval-checkbox" value="' + row.id + '" />';
                        }
                    },
                    {
                        data: 'requestType',
                        render: function (data) {
                            if (data === 0) return '<span class="badge bg-primary">Create</span>';
                            if (data === 1) return '<span class="badge bg-danger">Delete</span>';
                            if (data === 2) return '<span class="badge bg-warning">Update</span>';
                            return '<span class="badge bg-secondary">Unknown</span>';
                        }
                    },
                    { data: 'bookName' },
                    {
                        data: 'creationTime',
                        render: function (data) {
                            if (!data) return '';
                            var date = new Date(data);
                            var day = String(date.getDate()).padStart(2, '0');
                            var month = String(date.getMonth() + 1).padStart(2, '0');
                            var year = date.getFullYear();
                            var hours = String(date.getHours()).padStart(2, '0');
                            var mins = String(date.getMinutes()).padStart(2, '0');
                            return day + '/' + month + '/' + year + ' ' + hours + ':' + mins;
                        }
                    },
                    {
                        data: 'status',
                        render: function (data) {
                            if (data === 0) return '<span class="badge bg-info">Pending</span>';
                            if (data === 1) return '<span class="badge bg-success">Approved</span>';
                            if (data === 2) return '<span class="badge bg-secondary">Rejected</span>';
                            if (data === 3) return '<span class="badge bg-warning">Submitted</span>';
                            return '<span class="badge bg-secondary">Unknown</span>';
                        }
                    },
                    {
                        data: null,
                        render: function (data, type, row) {
                            var originalInfo = '';
                            if (row.originalAuthorName || row.originalCategoryName) {
                                originalInfo = ' data-orig-author="' + (row.originalAuthorName || '') +
                                    '" data-orig-cat="' + (row.originalCategoryName || '') + '"';
                            }
                            if (row.requestType === 2 && row.oldData && row.newData) {
                                return '<button class="btn btn-sm btn-info btn-show-changes"' + originalInfo +
                                    ' data-old-data="' + encodeURIComponent(row.oldData) +
                                    '" data-new-data="' + encodeURIComponent(row.newData) + '">' +
                                    '<i class="fa fa-eye"></i> View Changes</button>';
                            } else if (row.requestType === 0 && row.newData) {
                                return '<button class="btn btn-sm btn-info btn-show-changes"' + originalInfo +
                                    ' data-new-data="' + encodeURIComponent(row.newData) + '">' +
                                    '<i class="fa fa-eye"></i> View Details</button>';
                            }
                            return '<span class="text-muted">-</span>';
                        }
                    },
                    {
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            if (row.status === 0) {
                                return '<button class="btn btn-sm btn-success btn-icon-only btn-approve" title="Approve" data-request-id="' + row.id + '">' +
                                    '<i class="fa fa-check"></i></button> ' +
                                    '<button class="btn btn-sm btn-danger btn-icon-only btn-reject" title="Reject" data-request-id="' + row.id + '">' +
                                    '<i class="fa fa-times"></i></button>';
                            }
                            return '';
                        }
                    }
                ],
                language: {
                    processing: 'Processing...',
                    lengthMenu: 'Show _MENU_ entries',
                    zeroRecords: 'No data found',
                    info: 'Page _PAGE_ / _PAGES_',
                    infoEmpty: 'No data available',
                    infoFiltered: '(filtered from _MAX_ entries)',
                    paginate: { first: 'First', last: 'Last', next: 'Next', previous: 'Previous' }
                }
            });
        }

        // Gán vào biến global để SignalR có thể gọi
        _reloadDataTable = function () {
            var $table = $('#ApprovalTable');
            if ($.fn.DataTable.isDataTable($table)) {
                $table.DataTable().ajax.reload(null, false); // false = giữ trang hiện tại
            }
        };

        // Init khi DOM ready
        initDataTable();

        
        $(document).on('change', '#select-all-approval', function () {
            $('.approval-checkbox').prop('checked', $(this).prop('checked'));
        });

        $(document).on('change', '.approval-checkbox', function () {
            var total = $('.approval-checkbox').length;
            var checked = $('.approval-checkbox:checked').length;
            $('#select-all-approval').prop('checked', total === checked);
        });

        
        $(document).on('click', '.btn-delete-selected', function () {
            var selectedIds = getSelectedIds();
            if (selectedIds.length === 0) {
                abp.notify.warn('Please select at least one record');
                return;
            }

            abp.message.confirm(
                'Are you sure you want to delete ' + selectedIds.length + ' selected requests?',
                'Confirm Delete',
                function (isConfirmed) {
                    if (!isConfirmed) return;

                    var promises = selectedIds.map(function (id) {
                        return abp.ajax({
                            url: abp.appPath + 'Borrowbooks/DeleteApprovalRequest',
                            type: 'POST',
                            contentType: 'application/json',
                            data: JSON.stringify({ requestId: id })
                        });
                    });

                    $.when.apply($, promises)
                        .done(function () {
                            abp.notify.success('Deleted ' + selectedIds.length + ' requests successfully');
                            _reloadDataTable();
                        })
                        .fail(function () {
                            abp.notify.error('Failed to delete');
                        });
                }
            );
        });

    
        $(document).on('click', '.btn-accept-selected', function () {
            var selectedIds = getSelectedIds();
            if (selectedIds.length === 0) {
                abp.notify.warn('Please select at least one record');
                return;
            }

            abp.message.confirm(
                'Are you sure you want to Approve ' + selectedIds.length + ' selected requests?',
                'Confirm Approve',
                function (isConfirmed) {
                    if (!isConfirmed) return;

                    var promises = selectedIds.map(function (id) {
                        return abp.ajax({
                            url: abp.appPath + 'Borrowbooks/AcceptApprovalRequest',
                            type: 'POST',
                            contentType: 'application/json',
                            data: JSON.stringify({ requestId: id })
                        });
                    });

                    $.when.apply($, promises)
                        .done(function () {
                            abp.notify.success('Approved ' + selectedIds.length + ' requests successfully');
                            _reloadDataTable();
                        })
                        .fail(function () {
                            abp.notify.error('Failed to approve');
                        });
                }
            );
        });

 
        $(document).on('click', '.btn-show-changes', function () {
            var oldDataStr = $(this).data('old-data') ? decodeURIComponent($(this).data('old-data')) : '{}';
            var newDataStr = decodeURIComponent($(this).data('new-data'));
            var origAuthor = $(this).data('orig-author');
            var origCat = $(this).data('orig-cat');

            try {
                var oldObj = JSON.parse(oldDataStr);
                var newObj = JSON.parse(newDataStr);

                var html = '';

                if (origAuthor || origCat) {
                    html += '<div class="alert alert-secondary"><strong>Thông tin gốc trong hệ thống:</strong><br/>';
                    if (origAuthor) html += 'Tác giả: ' + origAuthor + '<br/>';
                    if (origCat) html += 'Thể loại: ' + origCat;
                    html += '</div>';
                }

                var fieldNames = {
                    'BookName': 'Book Name', 'Author': 'Author', 'Category': 'Category',
                    'BorrowName': 'Borrower Name', 'BorrowDate': 'Borrow Date',
                    'ReturnDate': 'Return Date', 'Status': 'Status'
                };
                var statusValues = { 'True': 'Returned', 'False': 'Borrowing' };

                html += '<table class="table table-bordered"><thead><tr><th>Field</th><th>Old Value</th><th>New Value</th></tr></thead><tbody>';

                for (var key in newObj) {
                    var oldVal = (oldObj[key] !== undefined && oldObj[key] !== null) ? oldObj[key] : 'null';
                    var newVal = (newObj[key] !== undefined && newObj[key] !== null) ? newObj[key] : 'null';

                    if (key === 'Status') {
                        oldVal = statusValues[oldVal] || oldVal;
                        newVal = statusValues[newVal] || newVal;
                    }

                    var fieldLabel = fieldNames[key] || key;
                    var changed = oldVal.toString() !== newVal.toString();

                    html += '<tr>';
                    html += '<td><strong>' + fieldLabel + '</strong></td>';
                    html += '<td>' + oldVal + '</td>';
                    html += changed
                        ? '<td class="text-success"><strong>' + newVal + '</strong></td>'
                        : '<td>' + newVal + '</td>';
                    html += '</tr>';
                }

                html += '</tbody></table>';
                $('#changesContent').html(html);
                $('#ChangesModal').modal('show');

            } catch (e) {
                console.error(e);
                abp.notify.error('Cannot display change details');
            }
        });

        $(document).on('click', '.btn-approve', function () {
            var requestId = $(this).data('request-id');

            abp.message.confirm(
                'Are you sure you want to approve this request?',
                'Confirm Approval',
                function (isConfirmed) {
                    if (!isConfirmed) return;

                    abp.ajax({
                        url: abp.appPath + 'Borrowbooks/ApproveRequest',
                        type: 'POST',
                        contentType: 'application/json',
                        data: JSON.stringify({ requestId: requestId, rejectionReason: '' })
                    }).done(function () {
                        abp.notify.success('Approved successfully');
                        _reloadDataTable();
                    }).fail(function (e) {
                        abp.notify.error('Approval failed: ' + (e.responseJSON ? e.responseJSON.message : ''));
                    });
                }
            );
        });

        $(document).on('click', '.btn-reject', function () {
            var requestId = $(this).data('request-id');

            abp.message.confirm(
                'Are you sure you want to reject this request?',
                'Confirm Rejection',
                function (isConfirmed) {
                    if (!isConfirmed) return;

                    abp.ajax({
                        url: abp.appPath + 'Borrowbooks/RejectRequest',
                        type: 'POST',
                        contentType: 'application/json',
                        data: JSON.stringify({ requestId: requestId, rejectionReason: '' })
                    }).done(function () {
                        abp.notify.success('Request rejected');
                        _reloadDataTable();
                    }).fail(function (e) {
                        abp.notify.error('Rejection failed: ' + (e.responseJSON ? e.responseJSON.message : ''));
                    });
                }
            );
        });


        function getSelectedIds() {
            var ids = [];
            $('.approval-checkbox:checked').each(function () {
                ids.push(parseInt($(this).val(), 10));
            });
            return ids;
        }

    }); // end jQuery

})();