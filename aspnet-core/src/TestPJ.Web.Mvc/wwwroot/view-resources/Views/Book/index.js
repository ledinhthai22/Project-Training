(function () {
    jQuery(function ($) {
        var authorCache = [];
        var categoryCache = [];
        function loadAuthors() {
            return abp.services.app.authorService.getAll('').then(function (res) {
                authorCache = (res && res.items) || [];
            });
        }
        function loadCategories() {
            return abp.services.app.categoryService.getAll('').then(function (res) {
                categoryCache = (res && res.items) || [];
            });
        }
        function renderTable() {
            var $t = $('#BookTable');
            if ($t.hasClass('dataTable')) {
                try { $t.DataTable().destroy(); } catch (e) { }
                $t.removeClass('dataTable');
            }
            $t.DataTable({
                ajax: function (d, cb) {
                    abp.services.app.bookService.getAll('').done(function (res) {
                        var items = res && (res.items || []);
                        cb({ data: items });
                    }).fail(function () { cb({ data: [] }); });
                },
                columns: [
                    { data: 'name' },
                    { data: 'authorName' },
                    { data: 'categoryName' },
                    { data: 'price' },
                    { data: 'quanlity' },
                    {
                        data: 'status',
                        render: function (d) { return d ? 'Active' : 'Inactive'; }
                    },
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
                    var $table = $('#BookTable');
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
        function drawSelectOptions($sel, items, idField, textField, selectedId) {
            var html = items.map(function (x) {
                var val = x[idField];
                var txt = x[textField];
                var sel = selectedId && selectedId === val ? ' selected' : '';
                return '<option value="' + val + '"' + sel + '>' + txt + '</option>';
            }).join('');
            $sel.html(html);
        }
        function openModal(title, data) {
            var html =
                '<div class="ui-modal-header">' +
                '<h5 class="ui-modal-title"><i class="fa fa-book me-2 text-primary"></i>' + title + '</h5>' +
                '</div>' +
                '<div class="modal-body">' +
                '<div class="row g-3">' +
                '<div class="col-12">' +
                '<div class="mb-3"><label class="ui-filter-label">Tên sách</label><input class="ui-filter-input" id="b-name" value="' + (data && data.name || '') + '" placeholder="Nhập tên sách..."></div>' +
                '</div>' +
                '<div class="col-12">' +
                '<div class="mb-3"><label class="ui-filter-label">Mô tả</label><textarea class="ui-filter-input" id="b-desc" rows="2" placeholder="Nhập mô tả sách...">' + (data && data.description || '') + '</textarea></div>' +
                '</div>' +
                '<div class="col-md-6">' +
                '<div class="mb-3"><label class="ui-filter-label">Tác giả</label><select class="ui-filter-input" id="b-author"></select></div>' +
                '</div>' +
                '<div class="col-md-6">' +
                '<div class="mb-3"><label class="ui-filter-label">Thể loại</label><select class="ui-filter-input" id="b-category"></select></div>' +
                '</div>' +
                '<div class="col-md-4">' +
                '<div class="mb-3"><label class="ui-filter-label">Giá (VNĐ)</label><input type="number" class="ui-filter-input" id="b-price" value="' + (data && data.price || 0) + '"></div>' +
                '</div>' +
                '<div class="col-md-4">' +
                '<div class="mb-3"><label class="ui-filter-label">Số lượng</label><input type="number" class="ui-filter-input" id="b-qty" value="' + (data && data.quanlity || 0) + '"></div>' +
                '</div>' +
                '<div class="col-md-4">' +
                '<div class="mb-3"><label class="ui-filter-label">Trạng thái</label><select class="ui-filter-input" id="b-status"><option value="true">Hoạt động</option><option value="false">Ngừng</option></select></div>' +
                '</div>' +
                '</div>' +
                '</div>' +
                '<div class="ui-modal-footer">' +
                '<button class="ui-btn ui-btn--outline" data-bs-dismiss="modal">Đóng</button>' +
                '<button class="ui-btn ui-btn--primary" id="btn-save-book">Lưu lại</button>' +
                '</div>';
            $('#BookModal .modal-content').addClass('ui-modal-content').html(html);
            $('#b-status').val(data && data.status ? 'true' : 'false');
            drawSelectOptions($('#b-author'), authorCache, 'id', 'authorName', data && data.authorId);
            drawSelectOptions($('#b-category'), categoryCache, 'id', 'categoryName', data && data.categoryId);
            $('#BookModal').modal('show');
        }
        $('#btn-add-book').on('click', function () {
            openModal('Add Book', null);
            $('#btn-save-book').off('click').on('click', function () {
                var input = {
                    name: $('#b-name').val(),
                    description: $('#b-desc').val(),
                    price: parseFloat($('#b-price').val()) || 0,
                    quanlity: parseInt($('#b-qty').val(), 10) || 0,
                    status: $('#b-status').val() === 'true',
                    authorId: parseInt($('#b-author').val(), 10),
                    categoryId: parseInt($('#b-category').val(), 10)
                };
                if (!input.authorId || isNaN(input.authorId)) { abp.notify.warn('Vui lòng chọn tác giả'); return; }
                if (!input.categoryId || isNaN(input.categoryId)) { abp.notify.warn('Vui lòng chọn thể loại'); return; }
                abp.services.app.bookService.create(input).done(function () {
                    $('#BookModal').modal('hide');
                    abp.notify.success('Created');
                    renderTable();
                }).fail(function () { abp.notify.error('Failed'); });
            });
        });
        $(document).on('click', '.btn-edit', function () {
            var id = $(this).data('id');
            abp.services.app.bookService.get({ id: id }).done(function (data) {
                openModal('Edit Book', data);
                $('#btn-save-book').off('click').on('click', function () {
                    var input = {
                        id: id,
                        name: $('#b-name').val(),
                        description: $('#b-desc').val(),
                        price: parseFloat($('#b-price').val()) || 0,
                        quanlity: parseInt($('#b-qty').val(), 10) || 0,
                        status: $('#b-status').val() === 'true',
                        authorId: parseInt($('#b-author').val(), 10),
                        categoryId: parseInt($('#b-category').val(), 10)
                    };
                    if (!input.authorId || isNaN(input.authorId)) { abp.notify.warn('Vui lòng chọn tác giả'); return; }
                    if (!input.categoryId || isNaN(input.categoryId)) { abp.notify.warn('Vui lòng chọn thể loại'); return; }
                    abp.services.app.bookService.update(input).done(function () {
                        $('#BookModal').modal('hide');
                        abp.notify.success('Updated');
                        renderTable();
                    }).fail(function () { abp.notify.error('Failed'); });
                });
            });
        });
        $(document).on('click', '.btn-delete', function () {
            var id = $(this).data('id');
            abp.message.confirm('Delete this book?', 'Confirm', function (r) {
                if (r) {
                    abp.services.app.bookService.delete({ id: id }).done(function () {
                        abp.notify.success('Deleted');
                        renderTable();
                    }).fail(function () { abp.notify.error('Failed'); });
                }
            });
        });
        $.when(loadAuthors(), loadCategories()).done(function () {
            renderTable();
        });

        // Export button
        $('#btn-export').on('click', function () {
            var filter = '';
            window.location.href = '/Book/ExportExcel?filter=' + encodeURIComponent(filter);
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
                url: '/Book/ImportExcel',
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
