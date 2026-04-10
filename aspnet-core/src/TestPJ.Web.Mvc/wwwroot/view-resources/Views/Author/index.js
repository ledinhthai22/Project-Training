(function () {
    jQuery(function ($) {
        function loadTable() {
            var $t = $('#AuthorTable');
            if ($t.hasClass('dataTable')) {
                try { $t.DataTable().destroy(); } catch (e) { }
                $t.removeClass('dataTable');
            }
            $t.DataTable({
                ajax: function (data, cb) {
                    abp.services.app.authorService.getAll('').done(function (res) {
                        var items = res && (res.items || res.data || res.result || res) || [];
                        cb({ data: items });
                    }).fail(function () { cb({ data: [] }); });
                },
                columns: [
                    { data: 'authorName' },
                    { data: 'age' },
                    {
                        data: 'sex',
                        render: function (d) { return d ? 'Male' : 'Female'; }
                    },
                    { data: 'address' },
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
                    var $table = $('#AuthorTable');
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
            var html = '' +
                '<div class="ui-modal-header">' +
                '<h5 class="ui-modal-title"><i class="fa ' + (data ? 'fa-user-edit' : 'fa-user-plus') + ' me-2 text-primary"></i>' + title + '</h5>' +
                '</div>' +
                '<div class="modal-body">' +
                '<div class="row g-3">' +
                '<div class="col-12">' +
                '<div class="mb-3"><label class="ui-filter-label">Tên tác giả</label><input class="ui-filter-input" id="a-name" value="' + (data && data.authorName || '') + '" placeholder="Nhập tên tác giả..."></div>' +
                '</div>' +
                '<div class="col-md-6">' +
                '<div class="mb-3"><label class="ui-filter-label">Tuổi</label><input type="number" class="ui-filter-input" id="a-age" value="' + (data && data.age || '') + '"></div>' +
                '</div>' +
                '<div class="col-md-6">' +
                '<div class="mb-3"><label class="ui-filter-label">Giới tính</label><select class="ui-filter-input" id="a-sex"><option value="true">Nam</option><option value="false">Nữ</option></select></div>' +
                '</div>' +
                '<div class="col-12">' +
                '<div class="mb-3"><label class="ui-filter-label">Địa chỉ</label><input class="ui-filter-input" id="a-address" value="' + (data && data.address || '') + '" placeholder="Nhập địa chỉ..."></div>' +
                '</div>' +
                '</div>' +
                '</div>' +
                '<div class="ui-modal-footer">' +
                '<button class="ui-btn ui-btn--outline" data-bs-dismiss="modal">Đóng</button>' +
                '<button class="ui-btn ui-btn--primary" id="btn-save-author">Lưu lại</button>' +
                '</div>';
            $('#AuthorModal .modal-content').addClass('ui-modal-content').html(html);
            $('#a-sex').val(data && data.sex ? 'true' : 'false');
            $('#AuthorModal').modal('show');
        }
        $(document).on('click', '#btn-add-author', function () {
            openModal('Add Author', null);
            $('#btn-save-author').off('click').on('click', function () {
                var input = {
                    authorName: $('#a-name').val(),
                    age: parseInt($('#a-age').val(), 10) || 0,
                    sex: $('#a-sex').val() === 'true',
                    address: $('#a-address').val()
                };
                abp.services.app.authorService.create(input).done(function () {
                    $('#AuthorModal').modal('hide');
                    abp.notify.success('Created');
                    loadTable();
                }).fail(function (e) {
                    abp.notify.error('Failed');
                });
            });
        });
        $(document).on('click', '.btn-edit', function () {
            var id = $(this).data('id');
            abp.services.app.authorService.get({ id: id }).done(function (data) {
                openModal('Edit Author', data);
                $('#btn-save-author').off('click').on('click', function () {
                    var input = {
                        id: id,
                        authorName: $('#a-name').val(),
                        age: parseInt($('#a-age').val(), 10) || 0,
                        sex: $('#a-sex').val() === 'true',
                        address: $('#a-address').val()
                    };
                    abp.services.app.authorService.update(input).done(function () {
                        $('#AuthorModal').modal('hide');
                        abp.notify.success('Updated');
                        loadTable();
                    }).fail(function () { abp.notify.error('Failed'); });
                });
            });
        });
        $(document).on('click', '.btn-delete', function () {
            var id = $(this).data('id');
            abp.message.confirm('Delete this author?', 'Confirm', function (r) {
                if (r) {
                    abp.services.app.authorService.delete({ id: id }).done(function () {
                        abp.notify.success('Deleted');
                        loadTable();
                    }).fail(function () { abp.notify.error('Failed'); });
                }
            });
        });
        $(document).ready(function () {
            loadTable();
        });

        // Export button
        $('#btn-export').on('click', function () {
            var filter = '';
            window.location.href = '/Author/ExportExcel?filter=' + encodeURIComponent(filter);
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
                url: '/Author/ImportExcel',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (response) {
                    if (response.success) {
                        abp.notify.success(response.message);
                        loadTable();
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
