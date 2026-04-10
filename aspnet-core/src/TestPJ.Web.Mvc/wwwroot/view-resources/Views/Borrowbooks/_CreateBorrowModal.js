﻿(function() {
    jQuery(function($) {
        var _$modal = $("#CreateBorrowModal");
        var _$form = _$modal.find("form[name=createBorrowForm]");

        function loadBooks() {
            return abp.services.app.bookService.getAll('').done(function (res) {
                var items = res && (res.items || []);
                var $sel = _$form.find('#BookId');
                var html = '<option value=""> Select Book </option>';
                items.forEach(function (b) {
                    html += '<option value="' + b.id + '" data-name="' + b.name + '" data-author="' + (b.authorName || '') + '" data-category="' + (b.categoryName || '') + '">' + b.name + '</option>';
                });
                $sel.html(html);
            });
        }
        function loadAuthorsInto($sel) {
            return abp.services.app.authorService.getAll('').done(function (res) {
                var items = (res && res.items) || [];
                var html = '<option value="">Chọn tác giả </option>';
                items.forEach(function (a) {
                    html += '<option value="' + a.id + '">' + a.authorName + '</option>';
                });
                $sel.html(html);
            });
        }
        function loadCategoriesInto($sel) {
            return abp.services.app.categoryService.getAll('').done(function (res) {
                var items = (res && res.items) || [];
                var html = '<option value=""> Chọn thể loại</option>';
                items.forEach(function (c) {
                    html += '<option value="' + c.id + '">' + c.categoryName + '</option>';
                });
                $sel.html(html);
            });
        }
        function loadPersons() {
            return abp.services.app.person.getPeople({}).done(function (res) {
                var items = res && (res.items || []);
                var $sel = _$form.find('#BorrowerId');
                var html = '<option value="">Select Person</option>';
                items.forEach(function (p) {
                    html += '<option value="' + p.id + '" data-name="' + p.name + ' ' + p.surname + '">' + p.name + ' ' + p.surname + '</option>';
                });
                $sel.html(html);
            });
        }

        _$form.on('change', '#BookId', function () {
            var $opt = $(this).find('option:selected');
            var name = $opt.data('name');
            var author = $opt.data('author');
            var category = $opt.data('category');
            if (name) _$form.find('input[name=BookName]').val(name);
            if (author) _$form.find('input[name=Author]').val(author);
            if (category) _$form.find('input[name=Category]').val(category);
        });

        _$form.on('change', '#BorrowerId', function () {
            var $opt = $(this).find('option:selected');
            var name = $opt.data('name');
            if (name) _$form.find('input[name=BorrowName]').val(name);
        });

        _$form.on('change', 'input[name=BorrowDate]', function () {
            var b = _$form.find('input[name=BorrowDate]').val();
            if (!b) return;
            var d = _$form.find('input[name=DueDate]').val();
            var date = new Date(b);
            date.setDate(date.getDate() + 14);
            var yyyy = date.getFullYear();
            var mm = String(date.getMonth() + 1).padStart(2, '0');
            var dd = String(date.getDate()).padStart(2, '0');
            if (!d) _$form.find('input[name=DueDate]').val(yyyy + '-' + mm + '-' + dd);
        });

        function save() {
           

            var borrowBook = {
                BookId: parseInt(_$form.find('#BookId').val(), 10),
                BorrowerId: parseInt(_$form.find('#BorrowerId').val(), 10),
                BookName: _$form.find('input[name=BookName]').val().trim(),
                Category: _$form.find('input[name=Category]').val().trim(),
                Version: _$form.find('input:radio[name=Version]:checked').val() === 'true',
                Quanlity: parseInt(_$form.find('input[name=Quanlity]').val(), 10) || 1,
                Author: _$form.find('input[name=Author]').val().trim(),
                BorrowDate: _$form.find('input[name=BorrowDate]').val(),
                DueDate: _$form.find('input[name=DueDate]').val(),
                ReturnDate: null,
                BorrowName: _$form.find('input[name=BorrowName]').val().trim(),
                Status: false,
            };

            abp.ui.setBusy(_$form);
            $.ajax({
                url: abp.appPath + 'Borrowbooks/CreateApprovalRequest',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(borrowBook),
                success: function () {
                    _$modal.modal('hide');
                    abp.notify.info('Tạo yêu cầu mượn sách thành công!');
                    abp.event.trigger('app.createBorrowModalSaved');
                    _$form[0].reset();
                    abp.event.trigger('borrowBooksTableRefresh');
                },
                error: function (xhr) {
                    var errorMsg = 'Tạo yêu cầu thất bại';
                    try {
                        var err = JSON.parse(xhr.responseText);
                        errorMsg = err.message || errorMsg;
                    } catch (e) { }
                    abp.notify.error(errorMsg);
                },
                complete: function () { abp.ui.clearBusy(_$form); }
            });
        }

        function getCookie(name) {
            var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
            return match ? decodeURIComponent(match[2]) : null;
        }

        _$form.closest("div.modal-content").find(".save-button").click(function (e) {
            e.preventDefault();
            save();
        });

        _$form.find("input").on("keypress", function (e) {
            if (e.which === 13) {
                e.preventDefault();
                save();
            }
        });

        _$modal.on("shown.bs.modal", function () {
            _$form.find("input[type=text]:first").focus();
        });
        loadBooks();
        loadPersons();

        
        $(document).on('click', '#btn-add-person', function () {
            $('#QuickAddPersonModal').modal('show');
        });
        $(document).on('click', '#btn-save-person', function () {
            var input = {
                name: $('#person-name').val(),
                surname: $('#person-surname').val(),
                emailAddress: $('#person-email').val()
            };
            abp.ui.setBusy($('#QuickAddPersonModal'));
            abp.services.app.person.createPerson(input).done(function () {
                $('#QuickAddPersonModal').modal('hide');
                abp.notify.success('Đã thêm người mượn');
                loadPersons().done(function () {
                   
                    var full = (input.name + ' ' + input.surname).trim();
                    var $sel = _$form.find('#BorrowerId');
                    var $opt = $sel.find('option').filter(function () { return ($(this).text() || '').trim() === full; }).first();
                    if ($opt.length) {
                        $sel.val($opt.val()).trigger('change');
                    }
                });
            }).fail(function (e) {
                abp.notify.error('Tạo người mượn thất bại');
            }).always(function () {
                abp.ui.clearBusy($('#QuickAddPersonModal'));
            });
        });

        $(document).on('click', '#btn-add-author', function () {
            $('#QuickAddAuthorModal').modal('show');
        });
        $(document).on('click', '#btn-save-author', function () {
            var input = {
                authorName: $('#author-name').val(),
                age: parseInt($('#author-age').val(), 10) || 0,
                sex: $('#author-sex').val() === 'true',
                address: $('#author-address').val()
            };
            abp.ui.setBusy($('#QuickAddAuthorModal'));
            abp.services.app.authorService.create(input).done(function (data) {
                $('#QuickAddAuthorModal').modal('hide');
                abp.notify.success('Đã thêm tác giả');
            }).fail(function () {
                abp.notify.error('Tạo tác giả thất bại');
            }).always(function () {
                abp.ui.clearBusy($('#QuickAddAuthorModal'));
            });
        });

        $(document).on('click', '#btn-add-category', function () {
            $('#QuickAddCategoryModal').modal('show');
        });
        $(document).on('click', '#btn-save-category', function () {
            var input = { categoryName: $('#category-name').val() };
            abp.ui.setBusy($('#QuickAddCategoryModal'));
            abp.services.app.categoryService.create(input).done(function () {
                $('#QuickAddCategoryModal').modal('hide');
                abp.notify.success('Đã thêm thể loại');
            }).fail(function () {
                abp.notify.error('Tạo thể loại thất bại');
            }).always(function () {
                abp.ui.clearBusy($('#QuickAddCategoryModal'));
            });
        });

        $(document).on('click', '#btn-add-book', function () {
            $('#book-name').val('');
            $('#book-price').val('0');
            $('#book-qty').val('1');
            $('#book-status').val('true');
            var $selA = $('#book-author');
            var $selC = $('#book-category');
            $.when(loadAuthorsInto($selA), loadCategoriesInto($selC)).done(function () {
                $('#QuickAddBookModal').modal('show');
            });
        });
        
        $(document).on('click', '#btn-quick-author', function () {
            $('#QuickAddAuthorModal').modal('show');
        });
        $(document).on('click', '#btn-quick-category', function () {
            $('#QuickAddCategoryModal').modal('show');
        });
      
        $('#QuickAddAuthorModal').on('hidden.bs.modal', function () {
            loadAuthorsInto($('#book-author'));
        });
        $('#QuickAddCategoryModal').on('hidden.bs.modal', function () {
            loadCategoriesInto($('#book-category'));
        });
        $(document).on('click', '#btn-save-book', function () {
            var input = {
                name: $('#book-name').val(),
                authorId: parseInt($('#book-author').val(), 10) || 0,
                categoryId: parseInt($('#book-category').val(), 10) || 0,
                price: parseFloat($('#book-price').val()) || 0,
                quanlity: parseInt($('#book-qty').val(), 10) || 1,
                status: $('#book-status').val() === 'true',
                description: ''
            };
            abp.ui.setBusy($('#QuickAddBookModal'));
            abp.services.app.bookService.create(input).done(function (bk) {
                $('#QuickAddBookModal').modal('hide');
                abp.notify.success('Đã thêm sách');
                loadBooks().done(function () {
                    var $sel = _$form.find('#BookId');
                    $sel.val(bk && bk.id).trigger('change');
                });
            }).fail(function (e) {
                var msg = (e && e.responseJSON && e.responseJSON.error && e.responseJSON.error.message) || 'Tạo sách thất bại';
                abp.notify.error(msg);
            }).always(function () {
                abp.ui.clearBusy($('#QuickAddBookModal'));
            });
        });
    });
})();
