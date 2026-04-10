(function () {
    jQuery(function ($) {
        function renderTable() {
            var $t = $('#CategoryTable');
            if ($t.hasClass('dataTable')) {
                try { $t.DataTable().destroy(); } catch (e) { }
                $t.removeClass('dataTable');
            }
            $t.DataTable({
                ajax: function (d, cb) {
                    abp.services.app.categoryService.getAll().done(function (res) {
                        var items = res && (res.items || []);
                        cb({ data: items });
                    }).fail(function () { cb({ data: [] }); });
                },
                columns: [
                    { data: 'categoryName' },
                    {
                        data: null,
                        orderable: false,
                        className: 'text-center',
                        render: function (row) {
                            return '<button class="ui-btn ui-btn--sm ui-btn--warning btn-edit" data-id="' + row.id + '">Edit</button>' +
                                '<button class="ui-btn ui-btn--sm ui-btn--danger btn-delete" data-id="' + row.id + '">Delete</button>';
                        }
                    }
                ],
                drawCallback: function () {
                    var $table = $('#CategoryTable');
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
        function openModal(title, data) {
            var html =
                '<div class="ui-modal-header">' +
                '<h5 class="ui-modal-title"><i class="fa fa-tags me-2 text-primary"></i>' + title + '</h5>' +
                '</div>' +
                '<div class="modal-body">' +
                '<div class="mb-3"><label class="ui-filter-label">Tên thể loại</label><input class="ui-filter-input" id="c-name" value="' + (data && data.categoryName || '') + '" placeholder="Nhập tên thể loại..."></div>' +
                '</div>' +
                '<div class="ui-modal-footer">' +
                '<button class="ui-btn ui-btn--outline" data-bs-dismiss="modal">Đóng</button>' +
                '<button class="ui-btn ui-btn--primary" id="btn-save-category">Lưu lại</button>' +
                '</div>';
            $('#CategoryModal .modal-content').addClass('ui-modal-content').html(html);
            $('#CategoryModal').modal('show');
        }
        $('#btn-add-category').on('click', function () {
            openModal('Add Category', null);
            $('#btn-save-category').off('click').on('click', function () {
                var input = { categoryName: $('#c-name').val() };
                abp.services.app.categoryService.create(input).done(function () {
                    $('#CategoryModal').modal('hide');
                    abp.notify.success('Created');
                    renderTable();
                }).fail(function () { abp.notify.error('Failed'); });
            });
        });
        $(document).on('click', '.btn-edit', function () {
            var id = $(this).data('id');
            abp.services.app.categoryService.get({ id: id }).done(function (data) {
                openModal('Edit Category', data);
                $('#btn-save-category').off('click').on('click', function () {
                    var input = { id: id, categoryName: $('#c-name').val() };
                    abp.services.app.categoryService.update(input).done(function () {
                        $('#CategoryModal').modal('hide');
                        abp.notify.success('Updated');
                        renderTable();
                    }).fail(function () { abp.notify.error('Failed'); });
                });
            });
        });
        $(document).on('click', '.btn-delete', function () {
            var id = $(this).data('id');
            abp.message.confirm('Delete this category?', 'Confirm', function (r) {
                if (r) {
                    abp.services.app.categoryService.delete({ id: id }).done(function () {
                        abp.notify.success('Deleted');
                        renderTable();
                    }).fail(function () { abp.notify.error('Failed'); });
                }
            });
        });
        renderTable();

        // Export button
        $('#btn-export').on('click', function () {
            var filter = '';
            window.location.href = '/Category/ExportExcel?filter=' + encodeURIComponent(filter);
        });

        // Import button
        $('#btn-import').on('click', function () {
            $('#importFile').click();
        });

        // File selected
        $('#importFile').on('change', function () {
            var file = this.files[0];
            if (!file) return;

            var formData = new FormData();
            formData.append('file', file);

            $.ajax({
                url: '/Category/ImportExcel',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (response) {
                    if (response.success) {
                        abp.notify.success(response.message);
                        renderTable();
                    } else {
                        abp.notify.error(response.message);
                    }
                    $('#importFile').val('');
                },
                error: function () {
                    abp.notify.error('Lỗi khi nhập file');
                    $('#importFile').val('');
                }
            });
        });
    });
})();
