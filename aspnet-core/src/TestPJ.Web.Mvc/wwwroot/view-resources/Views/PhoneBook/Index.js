(function () {

    var _personService = abp.services.app.person;
    var _$modal = $('#CreatePersonModal');
    var _$form = _$modal.find('form');

    _$form.validate();

    var _$peopleTable = $('#PeopleTable');
    function renderActionsCell(row) {
        var id = row.id;
        var name = (row.name || '') + ' ' + (row.surname || '');
        function htmlEncode(s) { return $('<div/>').text(s || '').html(); }
        return '' +
            '<div class="action-buttons">' +
            '<button title="Edit person" class="btn btn-sm btn-warning btn-icon-only edit-person-info" data-person-id="' + id + '"><i class="fa  fa-edit"></i></button>' +
            '<button title="Toggle phones" class="btn btn-sm btn-success btn-icon-only toggle-phones" data-person-id="' + id + '"><i class="fa fa-phone"></i></button>' +
            '<button title="Delete person" class="btn btn-sm btn-danger btn-icon-only delete-person" data-person-id="' + id + '" data-person-name="' + htmlEncode(name) + '"><i class="fa fa-trash"></i></button>' +
            '</div>';
    }

    if (_$peopleTable.length && $.fn.DataTable) {
        var dt = _$peopleTable.DataTable({
            ajax: function (data, callback) {
                var filter = $('input[name=Filter]').val() || '';
                abp.ajax({
                    url: abp.appPath + 'PhoneBook/PeopleData',
                    type: 'GET',
                    data: { filter: filter }
                }).done(function (res) {
                    var items = res && (res.data || res.result || res.items || res);
                    if (!Array.isArray(items)) {
                        items = [];
                    }
                    callback({ data: items });
                }).fail(function (e) {
                    console.error('PeopleData ajax failed', e);
                    callback({ data: [] });
                });
            },
            autoWidth: false,
            deferRender: true,
            columns: [
                {
                    data: 'id',
                    orderable: false,
                    searchable: false,
                    render: function (data) {
                        return '<input type="checkbox" class="person-checkbox" value="' + data + '">';
                    }
                },
                { data: 'name' },
                { data: 'surname' },
                { data: 'emailAddress' },
                { data: 'balance'},
                {
                    data: null, orderable: false, searchable: false,
                    render: renderActionsCell
                }
            ],
            paging: true,
            searching: false,
            ordering: true
        });
        $(document).on('submit', 'form[action$="PhoneBook/Index"]', function (e) {
            e.preventDefault();
            dt.ajax.reload();
        });
    }

    $(document).on('click', '.toggle-phones', function (e) {
        e.preventDefault();
        var $card = $(this).closest('.list-group-item');
        var id = $(this).data('person-id') || $card.data('person-id') || $card.attr('data-person-id');
        // If DataTables row
        if ($('#PeopleTable').length && $(this).closest('table').attr('id') === 'PeopleTable') {
            var table = $('#PeopleTable').DataTable();
            var tr = $(this).closest('tr');
            var row = table.row(tr);
            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            } else {
                abp.ajax({
                    url: abp.appPath + 'PhoneBook/PersonPhones',
                    type: 'GET',
                    dataType: 'html',
                    data: { id: id }
                }).done(function (html) {
                    row.child(html).show();
                    tr.addClass('shown');
                });
            }
            return;
        }
        // Card mode
        $card.toggleClass('person-editing').siblings().removeClass('person-editing');
    });
    $(document).on('click', '.edit-person-info', function (e) {
        e.preventDefault();
        var $card = $(this).closest('.list-group-item');
        var id = $(this).data('person-id') || $card.data('person-id') || $card.attr('data-person-id');
        if (!id) {
            return;
        }
        var $modal = $('#EditPersonModal');
        abp.ui.setBusy($card);
        abp.ajax({
            url: abp.appPath + 'PhoneBook/EditPersonModal',
            type: 'GET',
            dataType: 'html',
            data: { id: id }
        }).done(function (html) {
            $modal.find('.modal-content').html(html);
            $modal.modal('show');
        }).fail(function (e) {
            var msg = (e && e.responseJSON && e.responseJSON.error && e.responseJSON.error.message) || (e && e.message) || 'Open edit modal failed';
            abp.notify.error(msg);
        }).always(function () {
            abp.ui.clearBusy($card);
        });
    });
    $(document).on('click', '#EditPersonModal .save-button', function (e) {
        e.preventDefault();
        var $modal = $('#EditPersonModal');
        var $form = $modal.find('form[name=EditPersonForm]');
        $form.validate();
        if (!$form.valid()) {
            return;
        }
        var person = $form.serializeFormToObject(true);
        abp.ui.setBusy($modal);
        // Submit change for approval instead of direct update
        abp.services.app.personApproval.submitChange({
            personId: person.Id || person.id,
            name: person.Name || person.name,
            surname: person.Surname || person.surname,
            emailAddress: person.EmailAddress || person.emailAddress,
            balance:person.Balance || person.balance
        })
            .done(function () {
                $modal.modal('hide');
                abp.notify.info('Request submitted for approval');
                // keep list unchanged; optionally refresh table UI (no data change expected)
                if ($('#PeopleTable').length && $.fn.DataTable) {
                    $('#PeopleTable').DataTable().ajax.reload();
                }
            })
            .fail(function (e) {
                var msg = (e && e.responseJSON && e.responseJSON.error && e.responseJSON.error.message) || (e && e.message) || 'Edit person failed';
                abp.notify.error(msg);
            })
            .always(function () {
                abp.ui.clearBusy($modal);
            });
    });
    $('#EditPersonModal').on('hidden.bs.modal', function () {
        $(this).find('.modal-content').empty();
    });
    $('#ApprovalsModal').on('hidden.bs.modal', function () {
        $(this).find('.modal-content').empty();
    });
    $('#OpenApprovalsButton').on('click', function (e) {
        e.preventDefault();
        var $modal = $('#ApprovalsModal');
        abp.ui.setBusy($modal);
        abp.ajax({
            url: abp.appPath + 'PhoneBook/ApprovalsModal',
            type: 'GET',
            dataType: 'html'
        }).done(function (html) {
            $modal.find('.modal-content').html(html);
            $modal.modal('show');
        }).fail(function (e) {
            var msg = (e && e.responseJSON && e.responseJSON.error && e.responseJSON.error.message) || (e && e.message) || 'Open approvals failed';
            abp.notify.error(msg);
        }).always(function () {
            abp.ui.clearBusy($modal);
        });
    });

    $(document).on('click', '.button-save-phone', function (e) {
        e.preventDefault();

        var $phoneEditorRow = $(this).closest('tr');
        var $container = $phoneEditorRow.closest('.phones-container');
        var $card = $phoneEditorRow.closest('.list-group-item');
        var number = ($phoneEditorRow.find('input[name=Number]').val() || '').trim();
        if (!number) {
            abp.notify.warn('Vui lòng nhập số điện thoại');
            return;
        }
        if (!/^\d+$/.test(number)) {
            abp.notify.warn('Chỉ được nhập chữ số (0-9)');
            return;
        }
        if (number.length > 16) {
            abp.notify.warn('Số điện thoại tối đa 16 ký tự');
            return;
        }

        abp.ui.setBusy($container.length ? $container : ($card.length ? $card : $('body')));

        abp.ajax({
            url: abp.appPath + 'PhoneBook/AddPhone',
            type: 'POST',
            dataType: 'html',
            contentType: 'application/json; charset=utf-8',
            data: JSON.stringify({
                personId: ($container.data('person-id')) || $card.data('person-id') || $card.attr('data-person-id'),
                type: $phoneEditorRow.find('select[name=Type]').val(),
                number: number
            })
        }).done(function (result) {
            $(result).insertBefore($phoneEditorRow);
            $phoneEditorRow.find('input[name=Number]').val('');
        }).fail(function (e) {
            var err = 'Add phone failed';
            var r = e && e.responseJSON && e.responseJSON.error;
            if (r) {
                if (r.validationErrors && r.validationErrors.length) {
                    err = r.validationErrors.map(function (v) { return v.message; }).join('\n');
                } else if (r.details) {
                    err = r.details;
                } else if (r.message) {
                    err = r.message;
                }
            } else if (e && e.message) {
                err = e.message;
            }
            abp.notify.error(err);
        }).always(function () {
            abp.ui.clearBusy($container.length ? $container : ($card.length ? $card : $('body')));
        });
    });
    $(document).on('click', '.button-delete-phone', function (e) {
        e.preventDefault();
        var $row = $(this).closest('tr');
        var $container = $row.closest('.phones-container');
        var $card = $row.closest('.list-group-item');
        var phoneId = $row.data('phone-id') || $row.attr('data-phone-id');
        if (!phoneId) {
            return;
        }
        abp.message
            .confirm(abp.localization.localize('AreYouSureToDeleteThePerson', 'TestPJ'))
            .then(function (isConfirmed) {
                if (!isConfirmed) {
                    return;
                }
                abp.ui.setBusy($container.length ? $container : ($card.length ? $card : $('body')));
                abp.services.app.person.deletePhone({ id: phoneId })
                    .done(function () {
                        $row.remove();
                        abp.notify.info(abp.localization.localize('SuccessfullyDeleted', 'TestPJ'));
                    })
                    .fail(function (e) {
                        var msg = (e && e.responseJSON && e.responseJSON.error && e.responseJSON.error.message) || (e && e.message) || 'Delete phone failed';
                        abp.notify.error(msg);
                    })
                    .always(function () {
                        abp.ui.clearBusy($container.length ? $container : ($card.length ? $card : $('body')));
                    });
            });
    });

    $(document).on('input', 'input[name=Number]', function () {
        var v = $(this).val() || '';
        var max = parseInt($(this).attr('maxlength'), 10) || 16;
        v = v.replace(/\D/g, '');
        if (v.length > max) {
            v = v.substring(0, max);
        }
        $(this).val(v);
    });

    $(document).on('click', '#CreatePersonForm .save-button', function (e) {
        e.preventDefault();

        if (!_$form.valid()) {
            return;
        }

        var person = _$form.serializeFormToObject(true);

        abp.ui.setBusy(_$modal);

        _personService.createPerson(person).done(function () {
            _$modal.modal('hide');
            _$form[0].reset();
            abp.notify.info('Saved successfully');
            window.location.href = abp.appPath + 'PhoneBook';
        }).fail(function (e) {
            var msg = (e && e.responseJSON && e.responseJSON.error && e.responseJSON.error.message) || (e && e.message) || 'Create person failed';
            abp.notify.error(msg);
        }).always(function () {
            abp.ui.clearBusy(_$modal);
        });
    });

    $(document).on('submit', '#CreatePersonForm', function (e) {
        e.preventDefault();
        $('#CreatePersonForm .save-button').click();
    });

    _$modal.on('shown.bs.modal', function () {
        _$modal.find('input:not([type=hidden]):first').focus();
    }).on('hidden.bs.modal', function () {
        _$form[0].reset();
    });


    $(document).on('click', '.delete-person', function (e) {
        e.preventDefault();

        var $card = $(this).closest('.list-group-item');
        var personId = $(this).data('person-id') || $card.data('person-id') || $(this).attr('data-person-id');
        var personName = $(this).data('person-name') || ($card.find('h5').text().trim());

        if (!personId) {
            abp.notify.error('Delete failed: invalid person id');
            return;
        }

        abp.message
            .confirm(abp.utils.formatString(abp.localization.localize('AreYouSureToDeleteThePerson', 'TestPJ'), personName))
            .then(function (isConfirmed) {
                if (!isConfirmed) {
                    return;
                }
                abp.ui.setBusy($card);
                _personService.deletePerson({
                    id: personId
                }).done(function () {
                    abp.notify.info(abp.localization.localize('SuccessfullyDeleted', 'TestPJ'));
                    if ($card.length) {
                        $card.remove();
                    } else if (_$peopleTable.length) {
                        _$peopleTable.DataTable().ajax.reload();
                    }
                }).always(function () {
                    abp.ui.clearBusy($card);
                });
            });
    });
    $(document).on('change', '#selectAllPeople', function () {

        var checked = $(this).is(':checked');

        $('.person-checkbox').prop('checked', checked);

    });
    $('#PeopleTable tbody').on('click', 'tr', function (e) {

        if ($(e.target).is('input') || $(e.target).is('button') || $(e.target).is('i')) {
            return;
        }

        var checkbox = $(this).find('.person-checkbox');

        checkbox.prop('checked', !checkbox.prop('checked'));

    });
    function getSelectedPeopleIds() {

        var ids = [];

        $('.person-checkbox:checked').each(function () {

            ids.push($(this).val());

        });

        return ids;

    }
    $('#DeleteSelected').click(function () {

        var ids = getSelectedPeopleIds();

        if (ids.length === 0) {
            abp.notify.warn("Vui lòng chọn người cần xoá");
            return;
        }

        abp.message.confirm(
            "Bạn có chắc muốn xoá những người đã chọn?",
            function (isConfirmed) {

                if (!isConfirmed) return;

                abp.ui.setBusy();

                var deletePromises = [];

                ids.forEach(function (id) {

                    deletePromises.push(
                        abp.services.app.person.deletePerson({ id: id })
                    );

                });

                Promise.all(deletePromises).then(function () {

                    abp.notify.success("Xoá thành công");

                    $('#PeopleTable').DataTable().ajax.reload();

                }).finally(function () {

                    abp.ui.clearBusy();

                });

            }
        );

    });

})();
