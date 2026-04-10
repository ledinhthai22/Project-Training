(function () {
    jQuery(function ($) {
        var _borrowBookService = abp.services.app.borrowBookService;
        var _$modal = $("#EditBorrowModal");
        var _$form = _$modal.find("form[name=EditBorrowForm]");
        var _oldData = null;

        function getFormData() {
            var bookId = parseInt(_$form.find('#EditBookId').val(), 10);
            var borrowerId = parseInt(_$form.find('#EditBorrowerId').val(), 10);
            return {
                Id: _$form.find('input[name=Id]').val(),
                BookId: isNaN(bookId) ? null : bookId,
                BorrowerId: isNaN(borrowerId) ? null : borrowerId,
                BookName: _$form.find('input[name=BookName]').val(),
                Category: _$form.find('input[name=Category]').val(),
                Author: _$form.find('input[name=Author]').val(),
                BorrowDate: _$form.find('input[name=BorrowDate]').val(),
                ReturnDate: _$form.find('input[name=ReturnDate]').val(),
                DueDate: _$form.find('input[name=DueDate]').val(),
                BorrowName: _$form.find('input[name=BorrowName]').val(),
                Status: _$form.find('input[name=Status]').is(':checked'),
                Version: _$form.find('input:radio[name=Version]:checked').val() === 'true',
                Quanlity: parseInt(_$form.find('input[name=Quanlity]').val(), 10) || 1,
            };
        }

        function normalizeOld(d) {
            return {
                BookId: parseInt(d.BookId, 10) || null,
                BorrowerId: parseInt(d.BorrowerId, 10) || null,
                BookName: d.BookName || '',
                Author: d.Author || '',
                Category: d.Category || '',
                BorrowName: d.BorrowName || '',
                BorrowDate: (d.BorrowDate || '').substring(0, 10),
                ReturnDate: (d.ReturnDate || '').substring(0, 10),
                DueDate: (d.DueDate || '').substring(0, 10),
                Status: d.Status === true || d.BorrowStatus === 1,
                Version: d.Version === true || d.Version === 'true',
                Quanlity: parseInt(d.Quanlity, 10) || 0,
            };
        }

        function getChanges(oldNorm, newData) {
            var fields = ['BookId', 'BorrowerId', 'BookName', 'Author', 'Category',
                'BorrowName', 'BorrowDate', 'ReturnDate', 'DueDate',
                'Status', 'Version', 'Quanlity'];
            var changes = {};
            fields.forEach(function (key) {
                if (oldNorm[key] !== newData[key]) {
                    changes[key] = newData[key];
                }
            });
            return changes;
        }

        function save() {
            if (!_$form.valid()) return;

            var newData = getFormData();
            var oldNorm = _oldData ? normalizeOld(_oldData) : null;
            var changes = oldNorm ? getChanges(oldNorm, newData) : {};

            if (Object.keys(changes).length === 0) {
                _$modal.modal('hide');
                abp.notify.info('No changes to save');
                return;
            }

            abp.ui.setBusy(_$form);
            abp.ajax({
                url: abp.appPath + 'Borrowbooks/CreateUpdateApprovalRequest',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify({
                    borrowBookId: parseInt(newData.Id),
                    requestType: 2,
                    bookName: newData.BookName,
                    oldData: JSON.stringify(oldNorm),
                    newData: JSON.stringify(changes),
                })
            })
                .done(function () {
                    _$modal.modal('hide');
                    abp.notify.success('Update request sent. Please wait for approval.');
                    abp.event.trigger('app.editBorrowModalSaved');
                })
                .fail(function () {
                    abp.notify.error('Failed to send update request');
                })
                .always(function () {
                    abp.ui.clearBusy(_$form);
                });
        }



        _$modal.find('.save-button').on('click', function (e) {
            e.preventDefault();
            save();
        });

        _$form.on('keypress', 'input', function (e) {
            if (e.which === 13) { e.preventDefault(); save(); }
        });


        _$form.on('change', 'input[name=Status]', function () {
            if ($(this).is(':checked')) {
                var today = new Date();
                var yyyy = today.getFullYear();
                var mm = String(today.getMonth() + 1).padStart(2, '0');
                var dd = String(today.getDate()).padStart(2, '0');
                _$form.find('input[name=ReturnDate]').val(yyyy + '-' + mm + '-' + dd);
            } else {
                _$form.find('input[name=ReturnDate]').val('');
            }
        });

        _$modal.on('shown.bs.modal', function () {
            _$form.find('input[type=text]:first').focus();
            _oldData = getFormData();
        });
    });
})();