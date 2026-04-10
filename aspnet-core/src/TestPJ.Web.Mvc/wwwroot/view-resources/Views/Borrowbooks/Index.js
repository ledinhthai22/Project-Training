(function () {
    jQuery(function ($) {
        var dt;
        var selectedBorrowIds = new Set();

        // Toggle switch text in Edit Modal
        $(document).on('change', '#statusCheckbox', function() {
            var label = $(this).next('label');
            if ($(this).is(':checked')) {
                label.text('Đã trả sách').addClass('text-success').removeClass('text-dark');
            } else {
                label.text('Chưa trả sách').addClass('text-dark').removeClass('text-success');
            }
        });

        function getFilterParams() {
            return {
                filter: '',
                bookName: $('#filterBookName').val(),
                author: $('#filterAuthor').val(),
                category: $('#filterCategory').val(),
                borrowName: $('#filterBorrowName').val(),
                version: $('#filterVersion').val() === '' ? null : $('#filterVersion').val() === 'true',
                status: $('#filterStatus').val() === '' ? null : $('#filterStatus').val() === 'true',
                overdue: $('#filterOverdue').val() || null,
                borrowDateFrom: $('#filterBorrowDateFrom').val() || null,
                borrowDateTo: $('#filterBorrowDateTo').val() || null,
                returnDateFrom: $('#filterReturnDateFrom').val() || null,
                returnDateTo: $('#filterReturnDateTo').val() || null
            };
        }

        function getSelectedRows() {
            if (!dt) return [];
            var all = dt.rows().data().toArray();
            return all.filter(function (row) { return selectedBorrowIds.has(row.id); });
        }

        if (!abp.auth.isGranted('Pages_Borrowbooks')) {
            $('#btnCreate').prop('disabled', true);
        }
        function updateActionButtons() {
            var selected = getSelectedRows();
            if (!selected.length) {
                $('.btn-mark-returned-selected').hide();
                return;
            }
            var allNotReturned = selected.every(function (row) {
                return row.status !== true && row.status !== 'True';
            });
            $('.btn-mark-returned-selected').toggle(allNotReturned);
        }

        function updateButtonByFilter() {
            $('.btn-mark-returned-selected').toggle($('#filterStatus').val() === 'false');

            if ($('#filterStatus').val() === 'false') {
                $('.btn-send-overdue').show();
            } else {
                updateSendOverdueButton();
            }
        }

        function updateHeaderCheckbox() {
            if (!dt) return;
            var pageData = dt.rows({ page: 'current' }).data().toArray();
            var selectedCount = pageData.filter(function (r) { return selectedBorrowIds.has(r.id); }).length;
            var allSelected = pageData.length > 0 && selectedCount === pageData.length;
            var someSelected = selectedCount > 0 && !allSelected;
            var $hdr = $('#select-all');
            $hdr.prop('checked', allSelected);
            $hdr.prop('indeterminate', someSelected);
        }

        function sendApprovalRequests(items, requestType, newData, successMsg, errorMsg) {
            var promises = items.map(function (item) {
                return abp.ajax({
                    url: abp.appPath + 'Borrowbooks/Create' + (requestType === 1 ? 'Delete' : 'Update') + 'ApprovalRequest',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify({
                        borrowBookId: item.id,
                        requestType: requestType,
                        bookName: item.bookName,
                        oldData: null,
                        newData: newData ? JSON.stringify(newData) : undefined
                    })
                });
            });
            $.when.apply($, promises)
                .done(function () { abp.notify.success(successMsg); reloadDataTable(); })
                .fail(function () { abp.notify.error(errorMsg); });
        }

        function initDataTable() {
            var $table = jQuery('#BorrowTable');
            if (!$table.length) return;

            if ($.fn.DataTable.isDataTable($table)) {
                $table.DataTable().destroy();
            }

            dt = $table.DataTable({
                ajax: function (data, callback) {
                    abp.ajax({
                        url: abp.appPath + 'Borrowbooks/GetBorrowDataTable',
                        type: 'GET',
                        data: getFilterParams()
                    }).done(function (res) {
                        var items = res && (res.data || res.result || res.items || res);
                        callback({ data: Array.isArray(items) ? items : [] });
                    }).fail(function () {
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
                lengthMenu: [5, 10, 20, -1],
                columnDefs: [
                    { targets: 0, orderData: false, className: 'text-center', width: '40px' },
                    { targets: 1, width: '90px', className: 'text-center' },
                    { targets: 4, width: '70px', className: 'text-center', orderable: false},
                    { targets: 5, width: '90px', className: 'text-center' },
                    { targets: 6, width: '90px', className: 'text-center', orderable: false },
                    { targets: 7, width: '90px', className: 'text-center', orderable: false },
                    { targets: 8, width: '90px', className: 'text-center', orderable: false },
                    { targets: 9, width: '120px', className: 'text-center', orderable: false },
                    { targets: 11, width: '120p', className: 'text-center', orderable: false },
                    { targets: 12, width: '120p', className: 'text-center', orderable: false },
                    { targets: 13, width: '120p', className: 'text-center', orderable: false }
                ],
                columns: [
                    {
                        data: null,
                        orderable: false,
                        searchable: false,
                        render: function (data, type, row) {
                            var checked = selectedBorrowIds.has(row.id) ? 'checked' : '';
                            return '<input type="checkbox" class="borrow-checkbox" value="' + row.id + '" ' + checked + ' />';
                        }
                    },
                    { data: 'bookName', orderable: false, render: function (d) { return d ? '<span class="text-ellipsis" title="' + d + '">' + d + '</span>' : ''; } },
                    { data: 'author', orderable: false, render: function (d) { return d ? '<span class="text-ellipsis" title="' + d + '">' + d + '</span>' : ''; } },
                    { data: 'category', orderable: false, render: function (d) { return d ? '<span class="text-ellipsis" title="' + d + '">' + d + '</span>' : ''; } },
                    {
                        data: 'version',
                        visible: false,
                        render: function (data) {
                            return data
                                ? '<span class="ui-badge ui-badge--success">Soft</span>'
                                : '<span class="ui-badge ui-badge--warning">Hard</span>';
                        }
                    },
                    { data: 'quanlity', visible: false },
                    { data: 'borrowDate', render: function (data) { return data ? data.substring(0, 10) : ''; } },
                    { data: 'dueDate', render: function (data) { return data ? data.substring(0, 10) : ''; } },
                    {
                        data: "returnDate",
                        render: function (data, type, row) {
                            if (!row) return '';
                            if (!data || data === '0001-01-01T00:00:00' || data === '0001-01-01') return '';
                            var d = new Date(data);
                            if (isNaN(d.getTime()) || d.getFullYear() <= 1) return '';
                            return d.toLocaleDateString('vi-VN'); // dd/MM/yyyy
                        }
                    },  
                    {
                        data: null,
                        render: function (data, type, row) {
                            if (!row.dueDate) return '<span class="ui-badge ui-badge--info">N/A</span>';
                            try {
                                var due = new Date(row.dueDate);
                                due.setHours(0, 0, 0, 0);

                                // Đã trả: so returnDate vs dueDate
                                if (row.status === true || row.status === 'True') {
                                    if (!row.returnDate) return '<span class="ui-badge ui-badge--success">Đã trả</span>';
                                    var ret = new Date(row.returnDate);
                                    ret.setHours(0, 0, 0, 0);
                                    var diff = Math.floor((ret - due) / 864e5);
                                    if (diff > 0) return '<span class="ui-badge ui-badge--danger">Quá hạn ' + diff + ' ngày</span>';
                                    if (diff === 0) return '<span class="ui-badge ui-badge--success">Đúng hạn</span>';
                                    return '<span class="ui-badge ui-badge--success">Trả sớm ' + Math.abs(diff) + ' ngày</span>';
                                }

                                // Chưa trả: nếu có returnDate thì dùng returnDate, không thì dùng today
                                var compareDate = row.returnDate ? new Date(row.returnDate) : new Date();
                                compareDate.setHours(0, 0, 0, 0);
                                var diffDays = Math.floor((compareDate - due) / 864e5);
                                if (diffDays > 0) return '<span class="ui-badge ui-badge--danger">Quá hạn ' + diffDays + ' ngày</span>';
                                if (diffDays === 0) return '<span class="ui-badge ui-badge--warning">Hết hạn hôm nay</span>';
                                return '<span class="ui-badge ui-badge--info">Còn ' + Math.abs(diffDays) + ' ngày</span>';
                                

                            } catch (e) {
                                return '<span class="ui-badge ui-badge--info">N/A</span>';
                            }
                        }
                    },
                    { data: 'borrowName', orderable: false, render: function (d) { return d ? '<span class="text-ellipsis" title="' + d + '">' + d + '</span>' : ''; } },
                    {
                        data: 'status',
                        render: function (data) {
                            return data
                                ? '<span class="ui-badge ui-badge--success">Returned</span>'
                                : '<span class="ui-badge ui-badge--warning">Not Returned</span>';
                        }
                    },
                    {
                        data: 'requestStatus',
                        render: function (data) {
                            var cls = 'ui-badge--warning';
                            var label = 'Pending';
                            if (data === true || data === 'True') {
                                cls = 'ui-badge--success';
                                label = 'approval';
                            }
                            return '<span class="ui-badge ' + cls + '">' + label + '</span>';
                        }
                    },
                    {
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            var btnDeleteClass = row.status ? 'ui-btn--danger' : 'ui-btn--outline';
                            var disabled = row.status ? '' : 'disabled';
                            return '<button class="ui-btn ui-btn--sm ui-btn--warning edit-borrow-info" title="Edit" data-borrow-id="' + row.id + '">' +
                                'Edit</button>' +
                                '<button class="ui-btn ui-btn--sm delete-borrow ' + btnDeleteClass + '" title="Delete" data-borrow-id="' + row.id + '" data-borrow-name="' + row.bookName + '" data-status="' + row.status + '" ' + disabled + '>' +
                                'Delete</button>';
                        }
                    }
                ],
                rowCallback: function (row, data) {
                    var $cb = $('input.borrow-checkbox', row);
                    if ($cb.length) {
                        $cb.prop('checked', selectedBorrowIds.has(data.id));
                    }

                    try {
                        $(row).removeClass('row-overdue');
                        if (!data.dueDate) return;

                        // đã trả → không tô đỏ
                        if (data.status === true || data.status === 'True' || data.status === 1) return;

                        var due = new Date(data.dueDate);       
                        due.setHours(0, 0, 0, 0);
                     
                        var today = new Date();
                        today.setHours(0, 0, 0, 0);
                      
                        var isOverdueToday = today > due;
                       
                        var isOverdueReturn = false;
                        if (data.returnDate) {
                            var ret = new Date(data.returnDate); 
                            ret.setHours(0, 0, 0, 0);
                            isOverdueReturn = ret > due;
                        }

                        if (isOverdueToday || isOverdueReturn ) {
                            $(row).addClass('row-overdue');
                           
                        }
                 

                    } catch (e) { }
                },
                language: {
                    processing: 'Processing...',
                    lengthMenu: 'Show _MENU_ entries',
                    zeroRecords: 'No data found',
                    info: 'Page _PAGE_ / _PAGES_',
                    infoEmpty: 'No data available',
                    infoFiltered: '(filtered from _MAX_ entries)',
                    paginate: { first: 'First', last: 'Last', next: 'Next', previous: 'Previous' }
                },
                drawCallback: function () {
                    updateHeaderCheckbox();
                    if (typeof updateSendOverdueButton === 'function') {
                        updateSendOverdueButton();
                    }
                    
                    // Add data-label for responsive view
                    var $table = $('#BorrowTable');
                    var headers = [];
                    $table.find('thead th').each(function () {
                        headers.push($(this).text().trim());
                    });
                    $table.find('tbody tr').each(function () {
                        $(this).find('td').each(function (index) {
                            if (headers[index]) {
                                $(this).attr('data-label', headers[index]);
                            }
                        });
                    });
                }
            });
        }

        function reloadDataTable() {
            if (dt) {
                dt.ajax.reload(function () {
                    selectedBorrowIds.clear();
                    $('.btn-mark-returned-selected').hide();
                    updateHeaderCheckbox();
            if (typeof updateSendOverdueButton === 'function') {
                updateSendOverdueButton();
            }
                });
            }
        }

        $(document).on('change', '#BorrowTable tbody .borrow-checkbox', function () {
            var id = parseInt(this.value, 10);
            if (this.checked) selectedBorrowIds.add(id); else selectedBorrowIds.delete(id);
            updateActionButtons();
            updateHeaderCheckbox();
            if (typeof updateSendOverdueButton === 'function') {
                updateSendOverdueButton();
            }
        });


        $(document).on('change', '#select-all', function () {
            console.log('[select-all] fired, checked=', this.checked, 'dt=', !!dt);
            if (!dt) return;
            var checked = this.checked;
            var count = 0;
            dt.rows({ page: 'current' }).every(function () {
                var id = this.data().id;
                if (checked) selectedBorrowIds.add(id); else selectedBorrowIds.delete(id);
                $('input.borrow-checkbox', this.node()).prop('checked', checked);
                count++;
            });
            console.log('[select-all] processed', count, 'rows, selectedBorrowIds.size=', selectedBorrowIds.size);
            $(this).prop('indeterminate', false);
            updateActionButtons();
            if (typeof updateSendOverdueButton === 'function') {
                updateSendOverdueButton();
            }
        });

        function updateSendOverdueButton() {
            if (!dt) { $('.btn-send-overdue').hide(); return; }

            // Nếu filter = chưa trả → luôn show, không cần checkbox
            if ($('#filterStatus').val() === 'false') {
                $('.btn-send-overdue').show();
                return;
            }

            // Không có checkbox nào được chọn → ẩn
            if (!selectedBorrowIds.size) { $('.btn-send-overdue').hide(); return; }

            var today = new Date(); today.setHours(0, 0, 0, 0);
            var allData = dt.rows().data().toArray();
            var idToRow = {};
            allData.forEach(function (r) { if (r) idToRow[r.id] = r; });

            // TẤT CẢ row được chọn phải đều đủ điều kiện
            var allEligible = Array.from(selectedBorrowIds).every(function (id) {
                var row = idToRow[id];
                if (!row) return false;

                if (row.status === true || row.status === 'True' || row.status === 1) return false;
                if (!row.dueDate) return false;

                var due = new Date(row.dueDate); due.setHours(0, 0, 0, 0);
                var isOverdueToday = today > due;
                var isOverdueReturn = false;
                if (row.returnDate) {
                    var ret = new Date(row.returnDate); ret.setHours(0, 0, 0, 0);
                    isOverdueReturn = ret > due;
                }

                return isOverdueToday || isOverdueReturn;
            });

            $('.btn-send-overdue').toggle(allEligible);
        }

        $(document).on('click', '.btn-send-overdue', function () {
            var today = new Date(); today.setHours(0, 0, 0, 0);
            var all = dt.rows().data().toArray();
            var idToRow = {};
            all.forEach(function (r) { if (r) idToRow[r.id] = r; });

           

            var sourceIds = selectedBorrowIds.size > 0
                ? Array.from(selectedBorrowIds)
                : all.map(function (r) { return r.id; });

            var eligible = [];
            sourceIds.forEach(function (id) {
                var row = idToRow[id];
                if (!row) { console.log('id', id, '→ không tìm thấy row'); return; }

                var isReturned = row.status === true || row.status === 'True' || row.status === 1;
                var isOverdueToday = false, isOverdueReturn = false;

                if (row.dueDate) {
                    var due = new Date(row.dueDate); due.setHours(0, 0, 0, 0);
                    isOverdueToday = today > due;
                    if (row.returnDate) {
                        var ret = new Date(row.returnDate); ret.setHours(0, 0, 0, 0);
                        isOverdueReturn = ret > due;
                    }
                }

               
                eligible.push(id);
            });

           

            if (!eligible.length) { abp.notify.warn('Không có bản ghi quá hạn hợp lệ để gửi'); return; }

            abp.message.confirm('Gửi email nhắc quá hạn cho ' + eligible.length + ' bản ghi?', 'Xác nhận gửi email', function (isConfirmed) {
                if (!isConfirmed) return;
                if (abp.ui && abp.ui.setBusy) abp.ui.setBusy($('body'));
                $.ajax({
                    url: '/Borrowbooks/SendOverdueEmailsByIds',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(eligible),
                    success: function (res) {
                      
                        if (abp.ui && abp.ui.clearBusy) abp.ui.clearBusy($('body'));
                        if (res && res.success) {
                            abp.notify.success(res.message || ('Đã gửi ' + (res.sent || 0) + ' email quá hạn.'));
                        } else {
                            abp.notify.warn('Không gửi được email.');
                        }
                    },
                    error: function (xhr) {
                  
                        if (abp.ui && abp.ui.clearBusy) abp.ui.clearBusy($('body'));
                        abp.notify.error('Lỗi khi gửi email quá hạn');
                    }
                });
            });
        });
      

        $(document).ready(function () { initDataTable(); });

        abp.event.on('app.createBorrowModalSaved', reloadDataTable);
        abp.event.on('app.editBorrowModalSaved', reloadDataTable);

        $(document).on('click', '.btn-add-borrow', function () {
            abp.ajax({ url: abp.appPath + 'Borrowbooks/CreateBorrowModal', type: 'GET', dataType: 'html' })
                .done(function (html) {
                    $('#CreateBorrowModal .modal-content').html(html);
                    $('#CreateBorrowModal').modal('show');
                    $.getScript(abp.appPath + 'view-resources/Views/Borrowbooks/_CreateBorrowModal.js');
                });
        });

        $(document).on('click', '.edit-borrow-info', function (e) {
            e.preventDefault();
            abp.ajax({ url: abp.appPath + 'Borrowbooks/EditBorrowModal?id=' + $(this).data('borrow-id'), type: 'GET', dataType: 'html' })
                .done(function (html) {
                    $('#EditBorrowModal .modal-content').html(html);
                    $('#EditBorrowModal').modal('show');
                    $.getScript(abp.appPath + 'view-resources/Views/Borrowbooks/_EditBorrowModal.js');
                });
        });

        $(document).on('click', '.delete-borrow', function (e) {
            e.preventDefault();
            var $btn = $(this);
            var isReturned = $btn.data('status') === true || $btn.data('status') === 'True';
            if (!isReturned) { abp.notify.warn('Only returned books can be deleted. Please mark the book as returned first.'); return; }

            abp.message.confirm(
                'Are you sure you want to delete the borrow record "' + $btn.data('borrow-name') + '"?',
                'Confirm Delete Request',
                function (isConfirmed) {
                    if (!isConfirmed) return;
                    abp.ajax({
                        url: abp.appPath + 'Borrowbooks/CreateDeleteApprovalRequest',
                        type: 'POST',
                        contentType: 'application/json',
                        data: JSON.stringify({ borrowBookId: $btn.data('borrow-id'), requestType: 1, bookName: $btn.data('borrow-name') })
                    }).done(function () {
                        abp.notify.success('Delete request sent. Please wait for approval.');
                        reloadDataTable();
                    }).fail(function () { abp.notify.error('Failed to send delete request'); });
                }
            );
        });

        $(document).on('click', '.btn-delete-selected', function () {
            var selected = getSelectedRows();
            if (!selected.length) { abp.notify.warn('Please select at least one record'); return; }

            var allReturned = selected.every(function (row) { return row.status === true || row.status === 'True'; });
            if (!allReturned) { abp.notify.warn('Only returned books can be deleted'); return; }

            var items = selected.map(function (row) { return { id: row.id, bookName: row.bookName }; });

            abp.message.confirm(
                'Are you sure you want to delete ' + items.length + ' selected records?',
                'Confirm Delete Request',
                function (isConfirmed) {
                    if (!isConfirmed) return;
                    sendApprovalRequests(items, 1, null,
                        'Delete request sent for ' + items.length + ' records. Please wait for approval.',
                        'Failed to send delete request');
                }
            );
        });

        $(document).on('click', '.btn-mark-returned-selected', function () {
            var selected = getSelectedRows();
            var items = selected
                .filter(function (row) { return row.status !== true && row.status !== 'True'; })
                .map(function (row) { return { id: row.id, bookName: row.bookName }; });

            if (!items.length) { abp.notify.warn('Tất cả bản ghi đã ở trạng thái Returned'); return; }

            abp.message.confirm(
                'Gửi yêu cầu đánh dấu ĐÃ TRẢ cho ' + items.length + ' bản ghi?', 'Xác nhận cập nhật',
                function (isConfirmed) {
                    if (!isConfirmed) return;
                    sendApprovalRequests(items, 2, { Status: true },
                        'Đã gửi yêu cầu cập nhật trạng thái. Vui lòng chờ phê duyệt.',
                        'Gửi yêu cầu cập nhật thất bại');
                }
            );
        });

        $(document).on('click', '.btn-mark-not-returned-selected', function () {
            var selected = getSelectedRows();
            var items = selected
                .filter(function (row) { return row.status === true || row.status === 'True'; })
                .map(function (row) { return { id: row.id, bookName: row.bookName }; });

            if (!items.length) { abp.notify.warn('Tất cả bản ghi đã ở trạng thái Not Returned'); return; }

            abp.message.confirm(
                'Gửi yêu cầu đánh dấu CHƯA TRẢ cho ' + items.length + ' bản ghi?', 'Xác nhận cập nhật',
                function (isConfirmed) {
                    if (!isConfirmed) return;
                    sendApprovalRequests(items, 2, { Status: false },
                        'Đã gửi yêu cầu cập nhật trạng thái. Vui lòng chờ phê duyệt.',
                        'Gửi yêu cầu cập nhật thất bại');
                }
            );
        });

        $(document).on('click', '.btn-export', function () {
            var selected = getSelectedRows();
            var ids = selected.length
                ? selected.map(function (row) { return row.id; })
                : dt.rows({ page: 'current' }).data().toArray().map(function (row) { return row.id; }).filter(Boolean);

            if (!ids.length) { abp.notify.warn('Không có bản ghi để export'); return; }
            window.location.href = '/Borrowbooks/ExportExcelByIds?ids=' + encodeURIComponent(ids.join(','));
        });

        $(document).on('click', '.btn-import', function () { $('#importFile').click(); });

        $(document).on('change', '#importFile', function () {
            var file = this.files[0];
            if (!file) return;

            var formData = new FormData();
            formData.append('file', file);
            if (abp.ui && abp.ui.setBusy) abp.ui.setBusy($('body'));

            $.ajax({
                url: '/Borrowbooks/ImportExcel',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                dataType: 'json',
                success: function (res) {
                    if (abp.ui && abp.ui.clearBusy) abp.ui.clearBusy($('body'));
                    res.success ? abp.notify.success(res.message) : abp.message.error(res.message || 'Có lỗi khi nhập');
                    if (res.errors && res.errors.length) abp.message.error(res.errors.join('<br/>'), 'Chi tiết lỗi import');
                    reloadDataTable();
                    $('#importFile').val('');
                },
                error: function (xhr) {
                    if (abp.ui && abp.ui.clearBusy) abp.ui.clearBusy($('body'));
                    var msg = 'Lỗi khi nhập file';
                    try { msg = (xhr.responseJSON && xhr.responseJSON.message) || xhr.responseText || msg; } catch (e) { }
                    abp.message.error(msg);
                    $('#importFile').val('');
                }
            });
        });

        $(document).on('click', '#btnApplyFilter', function () { reloadDataTable(); updateButtonByFilter(); });

        $(document).on('click', '#btnClearFilter', function () {
            $('#filterBookName, #filterAuthor, #filterCategory, #filterBorrowName, #filterVersion, #filterStatus, #filterOverdue, #filterBorrowDateFrom, #filterBorrowDateTo, #filterReturnDateFrom, #filterReturnDateTo').val('');
            $('.btn-mark-returned-selected').hide();
            $('.btn-send-overdue').hide(); 
            reloadDataTable();
        });

      
        var connection = new signalR.HubConnectionBuilder()
            .withUrl("/library-system")
            .withAutomaticReconnect()
            .build();

        connection.on("ChangedDataTable", function (data) {
            console.log("Realtime Data Update Received");
            reloadDataTable();
        });

        async function startConnection() {
            try {
                await connection.start();
                console.log("SignalR Connected (Main List)");
            } catch (err) {
                console.error("SignalR Connection Error: ", err);
                setTimeout(startConnection, 5000);
            }
        }

        $(document).ready(function () {
            startConnection();
        });
    });
})();
