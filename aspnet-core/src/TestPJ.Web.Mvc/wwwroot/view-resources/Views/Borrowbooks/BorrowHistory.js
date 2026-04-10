(function () {
    jQuery(function ($) {
        function initTable(filter) {
            var $table = $('#BorrowHistoryTable');
            if ($table.hasClass('dataTable')) {
                try { $table.DataTable().destroy(); } catch (e) { }
                $table.removeClass('dataTable');
            }
            $table.DataTable({
                ajax: function (data, callback) {
                    abp.ajax({
                        url: abp.appPath + 'Borrowbooks/GetBorrowLogs',
                        type: 'GET',
                        data: { filter: filter || '' }
                    }).done(function (res) {
                        var items = res && (res.data || res.result || res.items || res);
                        if (!Array.isArray(items)) items = [];
                        callback({ data: items });
                    }).fail(function () {
                        callback({ data: [] });
                    });
                },
                order: [[0, 'desc']],
                "lengthMenu": [10, 15, 20, "All"],
                columns: [
                    {
                        data: 'creationTime',
                        render: function (d) {
                            if (!d) return '';
                            var date = new Date(d);
                            var dd = String(date.getDate()).padStart(2, '0');
                            var mm = String(date.getMonth() + 1).padStart(2, '0');
                            var yyyy = date.getFullYear();
                            var hh = String(date.getHours()).padStart(2, '0');
                            var mi = String(date.getMinutes()).padStart(2, '0');
                            return '<div class="fw-600 text-dark">' + dd + '/' + mm + '/' + yyyy + '</div><div class="small text-muted">' + hh + ':' + mi + '</div>';
                        }
                    },
                    { 
                        data: 'creatorUserId',
                        render: function(d) {
                            return '<span class="badge bg-soft-secondary text-secondary"><i class="fa fa-user me-1"></i>ID: ' + d + '</span>';
                        }
                    },
                    { 
                        data: 'action',
                        render: function(d) {
                            var cls = 'bg-soft-info text-info';
                            if (d.includes('Create')) cls = 'bg-soft-primary text-primary';
                            if (d.includes('Delete')) cls = 'bg-soft-danger text-danger';
                            if (d.includes('Approve')) cls = 'bg-soft-success text-success';
                            return '<span class="badge ' + cls + '">' + d + '</span>';
                        }
                    },
                    { 
                        data: 'type',
                        render: function(d) {
                            return '<span class="text-muted small">' + (d || ' ') + '</span>';
                        }
                    },
                    { 
                        data: 'bookName',
                        render: function(d) {
                            return '<span class="fw-600">' + (d || ' ') + '</span>';
                        }
                    },
                    { data: 'requestId', render: function(d) { return d ? '<code class="small">' + d + '</code>' : ' '; } },
                    { data: 'borrowBookId', render: function(d) { return d ? '<code class="small">' + d + '</code>' : ' '; } },
                    {
                        data: 'data',
                        className: 'log-data-cell',
                        render: function (d) {
                            if (!d) return '';
                            try {
                                var obj = typeof d === 'string' ? JSON.parse(d) : d;
                                var jsonStr = JSON.stringify(obj);
                                return '<div title=\'' + jsonStr + '\'>' + jsonStr + '</div>';
                            } catch (e) {
                                return '<div>' + d + '</div>';
                            }
                        }
                    }
                ],
                paging: true,
                searching: false,
                ordering: true,
                info: true
            });
        }
        $('#btn-search').on('click', function () {
            var f = $('#log-filter').val();
            initTable(f);
        });
        $(document).ready(function () {
            initTable('');
        });
    });
})();
