(function () {
    'use strict';

  
    var MANAGED_JOBS = ['send-overdue-emails', 'borrow-history-cleanup'];

 
    var CRON_FIELDS = [
        { id: 'cronSeconds', label: 'sec', from: 0, to: 59, def: '0', step: true },
        { id: 'cronMinutes', label: 'min', from: 0, to: 59, def: '0', step: true },
        { id: 'cronHours', label: 'hour', from: 0, to: 23, def: '0', step: false },
        { id: 'cronDayOfMonth', label: 'day', from: 1, to: 31, def: '*', step: false },
        {
            id: 'cronMonth', label: 'mon', from: 1, to: 12, def: '*', step: false,
            labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']
        },
        {
            id: 'cronDayOfWeek', label: 'dow', from: 0, to: 6, def: '*', step: false,
            labels: ['Sun(0)', 'Mon(1)', 'Tue(2)', 'Wed(3)', 'Thu(4)', 'Fri(5)', 'Sat(6)']
        }
    ];

    
    var PRESETS = {
        everyMin: { sec: '0', min: '*', hour: '*', dom: '*', mon: '*', dow: '*' },
        every15: { sec: '0', min: '*/15', hour: '*', dom: '*', mon: '*', dow: '*' },
        hourly: { sec: '0', min: '0', hour: '*', dom: '*', mon: '*', dow: '*' },
        daily: { sec: '0', min: '0', hour: '0', dom: '*', mon: '*', dow: '*' },
        daily830: { sec: '0', min: '30', hour: '8', dom: '*', mon: '*', dow: '*' },
        weekdays: { sec: '0', min: '0', hour: '9', dom: '*', mon: '*', dow: '1-5' },
        weekly: { sec: '0', min: '0', hour: '0', dom: '*', mon: '*', dow: '1' },
        monthly: { sec: '0', min: '0', hour: '0', dom: '1', mon: '*', dow: '*' }
    };

    jQuery(function ($) {

        var $table = $('#JobSettingTable');
        var batchMode = false;
        var currentJobId = null;
        var selectedIds = new Set();

       
        CRON_FIELDS.forEach(function (f) {
            var $s = $('#' + f.id).empty();
            $('<option>').val('*').text('* — every').appendTo($s);
            if (f.step) ['*/5', '*/10', '*/15', '*/30'].forEach(function (v) {
                $('<option>').val(v).text(v).appendTo($s);
            });
            for (var i = f.from; i <= f.to; i++) {
                var lbl = f.labels ? f.labels[i - f.from] : (i < 10 ? '0' + i : '' + i);
                $('<option>').val('' + i).text(lbl).appendTo($s);
            }
            $s.val(f.def);
        });

      
        function readFields() {
            return CRON_FIELDS.map(function (f) { return $('#' + f.id).val(); });
        }

    
        function writeFields(cronStr) {
            if (!cronStr) return;
            var parts = cronStr.trim().split(/\s+/);
            if (parts.length !== 6) return;
            CRON_FIELDS.forEach(function (f, i) {
                var v = parts[i];
                var $s = $('#' + f.id);
                if ($s.find('option[value="' + v + '"]').length === 0) {
                    $('<option>').val(v).text(v).prependTo($s); 
                }
                $s.val(v);
            });
        }

       
        function buildPayload() {
            var v = readFields();
            return {
                cron: v.join(' '),
                cronSeconds: v[0],
                cronMinutes: v[1],
                cronHours: v[2],
                cronDayOfMonth: v[3],
                cronMonth: v[4],
                cronDayOfWeek: v[5],
                enabled: $('#enableJobToggle').is(':checked')
            };
        }

        function humanize(v) {
            var sec = v[0], min = v[1], hour = v[2], dom = v[3], mon = v[4], dow = v[5];
            var pad = function (x) { return isNaN(x) ? x : String(x).padStart(2, '0'); };

            if (sec === '0' && min === '0' && hour === '0' && dom === '*' && mon === '*' && dow === '*')
                return 'Every day at 00:00:00';
            if (sec === '0' && min === '*' && hour === '*' && dom === '*' && mon === '*' && dow === '*')
                return 'Every minute at second :00';
            if (sec === '0' && min === '0' && hour === '*' && dom === '*' && mon === '*' && dow === '*')
                return 'Every hour at :00:00';
            if (min && min.startsWith('*/'))
                return 'Every ' + min.split('/')[1] + ' minutes';

            var p = [];
            p.push('At ' + (hour === '*' ? 'every hour' : pad(hour) + 'h')
                + ':' + (min === '*' ? 'every min' : pad(min) + 'm')
                + ':' + (sec === '*' ? 'every sec' : pad(sec) + 's'));
            if (dom !== '*') p.push('on day ' + dom);
            if (mon !== '*') {
                var mN = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                p.push('in ' + (mN[parseInt(mon) - 1] || mon));
            }
            if (dow !== '*') {
                var dN = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
                if (dow.includes('-')) { var ab = dow.split('-'); p.push('(' + (dN[+ab[0]] || ab[0]) + '–' + (dN[+ab[1]] || ab[1]) + ')'); }
                else p.push('(' + (dN[parseInt(dow)] || 'Day ' + dow) + ')');
            }
            return p.join(', ');
        }

        function refreshPreview() {
            var v = readFields();
            var expr = v.join(' ');
            $('#cronPreview').text(expr);
            $('#cronHumanText').text(humanize(v));

            var lbl = ['sec', 'min', 'hour', 'day', 'mon', 'dow'];
            $('#cronFieldTags').html(v.map(function (x, i) {
                var cls = (x === '*' || x.startsWith('*/')) ? 'js-cron-tag--wild' : 'js-cron-tag--specific';
                return '<span class="js-cron-tag ' + cls + '">' + lbl[i] + ':' + x + '</span>';
            }).join(''));

            $('.js-chip[data-preset]').each(function () {
                var p = PRESETS[$(this).data('preset')];
                if (!p) return;
                $(this).toggleClass('js-chip--active',
                    [p.sec, p.min, p.hour, p.dom, p.mon, p.dow].join(' ') === expr);
            });
        }

        CRON_FIELDS.forEach(function (f) { $('#' + f.id).on('change', refreshPreview); });

        $(document).on('click', '.js-chip[data-preset]', function () {
            var p = PRESETS[$(this).data('preset')]; if (!p) return;
            writeFields([p.sec, p.min, p.hour, p.dom, p.mon, p.dow].join(' '));
            refreshPreview();
        });

   
        function reloadTable() {
            if ($.fn.DataTable.isDataTable($table)) $table.DataTable().ajax.reload();
        }
        function getItems(res) {
            if (!res) return [];
            var it = (res.result && res.result.data) || res.result || res.data || res.items || [];
            return Array.isArray(it) ? it : [];
        }
        function stateBadge(row) {
            var s = (row.lastState || '').toLowerCase();
            var next = row.nextExecution ? new Date(row.nextExecution).toLocaleString('vi-VN') : '';
            var map = { succeeded: 'bg-success', failed: 'bg-danger', processing: 'bg-warning' };
            var cls = map[s] || 'bg-secondary';
            var txt = row.lastState || 'Unknown';
            if (next) txt += '<br><small class="fw-normal opacity-75">' + next + '</small>';
            return '<span class="badge badge-status ' + cls + '">' + txt + '</span>';
        }
        function actionBtns(row) {
            return  '<button class="btn-action btn-run-job" data-id="' + row.id + '" title="Run now">'
                + 'Run</button>';
        }

        function updateBulkUI() {
            var n = selectedIds.size, has = n > 0;
            $('#btn-run-selected,#btn-disable-selected').prop('disabled', !has);
            var $cnt = $('#btn-schedule-selected .js-sel-count');
            if (has) {
                if (!$cnt.length) $('#btn-schedule-selected').append('<span class="js-sel-count ms-1 badge bg-light text-primary">' + n + '</span>');
                else $cnt.text(n);
            } else { $cnt.remove(); }
        }

        if ($.fn.DataTable.isDataTable($table)) $table.DataTable().destroy();

        $table.DataTable({
            ajax: function (d, cb) {
                abp.ajax({ url: abp.appPath + 'Jobsetting/GetJobs', type: 'GET' })
                    .done(function (r) { cb({ data: getItems(r) }); })
                    .fail(function () { cb({ data: [] }); });
            },
            autoWidth: false, deferRender: true, responsive: true,
            paging: true, searching: false, ordering: true, info: true,
            lengthMenu: [5, 10, 20, -1],
            //columnDefs: [
            //    { "targets": 0, "orderable": false, "className": 'text-center', "width": '40px' }
            //],
            columns: [
                {
                    data: null,
                    orderable: false,
                    render: function (d, t, row) {
                        return '<input type="checkbox" class="row-select" data-id="' + row.id + '" ' + (selectedIds.has(row.id) ? 'checked' : '') + '/>';
                    }
                },
                { data: 'name' },
                { data: 'description' },
                {
                    data: 'cron',
                    render: function (v) {
                        if (!v) return '<span class="text-muted fst-italic small">— disabled —</span>';
                        return '<code class="js-cron-inline">' + v + '</code>';
                    }
                },
                { data: null, orderable: false, className: 'text-center', render: function (d, t, row) { return stateBadge(row); } },
                { data: null, orderable: false, className: 'text-center', render: function (d, t, row) { return actionBtns(row); } }
            ]
        });

        $table.on('change', '.row-select', function () {
            var id = $(this).data('id'); if (!id) return;
            this.checked ? selectedIds.add(id) : selectedIds.delete(id);
            $('#select-all').prop('checked', isAllChecked());
            $(this).closest('tr').toggleClass('table-active', this.checked);
            updateBulkUI();
        });
        function isAllChecked() {
            var rows = $table.DataTable().rows({ page: 'current' }).data().toArray();
            return rows.length > 0 && rows.every(function (r) { return selectedIds.has(r.id); });
        }
        $('#select-all').on('change', function () {
            var c = this.checked;
            $table.DataTable().rows({ page: 'current' }).data().each(function (r) { c ? selectedIds.add(r.id) : selectedIds.delete(r.id); });
            $table.DataTable().rows({ page: 'current' }).invalidate().draw(false);
            updateBulkUI();
        });
        $table.on('draw.dt', function () {
            $table.DataTable().rows({ page: 'current' }).every(function () {
                var r = this.data(), $r = $(this.node()), c = selectedIds.has(r.id);
                $r.toggleClass('table-active', c).find('.row-select').prop('checked', c);
            });
            $('#select-all').prop('checked', isAllChecked());
            updateBulkUI();
        });
        $table.on('click', 'tbody tr', function (e) {
            if ($(e.target).closest('button,a,input,label').length) return;
            var d = $table.DataTable().row(this).data(); if (!d) return;
            var c = !selectedIds.has(d.id);
            c ? selectedIds.add(d.id) : selectedIds.delete(d.id);
            $(this).toggleClass('table-active', c).find('.row-select').prop('checked', c);
            $('#select-all').prop('checked', isAllChecked());
            updateBulkUI();
        });

   

        function setModalSubtitle(txt) {
            $('#js-modal-job-subtitle').text(txt);
        }
        function openModal() {
            $('#enableJobToggle').prop('checked', true);
            refreshPreview();
            $('#JobSettingModal').modal('show');
        }

        // Single-job Schedule button in table row
        $table.on('click', '.btn-schedule-job', function () {
            var id = $(this).data('id');
            var row = $table.DataTable().row($(this).closest('tr')).data();
            batchMode = false;
            currentJobId = id;

            // Reset to daily first
            writeFields('0 0 0 * * *');
            setModalSubtitle(id);

            var existingCron = row && row.cron;

        
            if (MANAGED_JOBS.indexOf(id) >= 0) {
                abp.ui.setBusy($('#JobSettingModal .modal-content'));
                abp.ajax({ url: abp.appPath + 'Jobsetting/GetJobCron', type: 'GET', data: { jobId: id } })
                    .done(function (res) {
                        writeFields((res && res.cron) || existingCron || '0 0 0 * * *');
                        if (res && typeof res.enabled !== 'undefined') $('#enableJobToggle').prop('checked', !!res.enabled);
                        refreshPreview();
                    })
                    .fail(function () {
                        if (existingCron) writeFields(existingCron);
                        refreshPreview();
                    })
                    .always(function () { abp.ui.clearBusy($('#JobSettingModal .modal-content')); });
            } else {
                if (existingCron) writeFields(existingCron);
                refreshPreview();
            }
            openModal();
        });

       
        $('#btn-schedule-selected').on('click', function () {
            if (!selectedIds.size) { abp.notify.warn('Chưa chọn job nào'); return; }
            batchMode = true;
            currentJobId = null;
            writeFields('0 0 0 * * *');
            setModalSubtitle(selectedIds.size + ' jobs: ' + Array.from(selectedIds).join(', '));
            openModal();
        });

       
        $('#btnSaveTime').on('click', function () {
            var payload = buildPayload();
            if (batchMode) {
                payload.jobIds = Array.from(selectedIds);
            } else {
                payload.jobId = currentJobId;
            }

            abp.ui.setBusy($('body'));
            abp.ajax({
                url: abp.appPath + 'Jobsetting/UpdateCron',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(payload)
            })
                .done(function () {
                    $('#JobSettingModal').modal('hide');
                    abp.notify.success(
                        batchMode
                            ? 'Đã lưu lịch cho ' + selectedIds.size + ' job'
                            : 'Đã lưu lịch cho "' + currentJobId + '"'
                    );
                    selectedIds.clear();
                    updateBulkUI();
                    reloadTable();
                })
                .fail(function (e) { abp.notify.error((e && e.responseText) || 'Cập nhật thất bại'); })
                .always(function () { abp.ui.clearBusy($('body')); });
        });

    
        $table.on('click', '.btn-run-job', function () {
            var id = $(this).data('id'); if (!id) return;
            abp.message.confirm('Chạy ngay job' + id + '?', 'Xác nhận', function (ok) {
                if (!ok) return;
                abp.ui.setBusy($('body'));
                abp.ajax({
                    url: abp.appPath + 'Jobsetting/Trigger', type: 'POST',
                    contentType: 'application/json', data: JSON.stringify({ jobId: id })
                })
                    .done(function () { abp.notify.success('Đã enqueue: ' + id); reloadTable(); })
                    .fail(function (e) { abp.notify.error((e && e.responseText) || 'Thao tác thất bại'); })
                    .always(function () { abp.ui.clearBusy($('body')); });
            });
        });

        $('#btn-run-selected').on('click', function () {
            var ids = Array.from(selectedIds); if (!ids.length) { abp.notify.warn('Chưa chọn job nào'); return; }
            abp.message.confirm('Chạy ngay ' + ids.length + ' job?', 'Xác nhận', function (ok) {
                if (!ok) return;
                abp.ui.setBusy($('body'));
                abp.ajax({
                    url: abp.appPath + 'Jobsetting/TriggerMany', type: 'POST',
                    contentType: 'application/json', data: JSON.stringify({ jobIds: ids })
                })
                    .done(function () { abp.notify.success('Đã enqueue ' + ids.length + ' job'); reloadTable(); })
                    .fail(function (e) { abp.notify.error((e && e.responseText) || 'Thao tác thất bại'); })
                    .always(function () { abp.ui.clearBusy($('body')); });
            });
        });

        $('#btn-disable-selected').on('click', function () {
            var ids = Array.from(selectedIds); if (!ids.length) { abp.notify.warn('Chưa chọn job nào'); return; }
            abp.message.confirm('Disable ' + ids.length + ' job?', 'Xác nhận', function (ok) {
                if (!ok) return;
                abp.ui.setBusy($('body'));
                abp.ajax({
                    url: abp.appPath + 'Jobsetting/DisableMany', type: 'POST',
                    contentType: 'application/json', data: JSON.stringify({ jobIds: ids })
                })
                    .done(function () {
                        abp.notify.success('Đã disable ' + ids.length + ' job');
                        selectedIds.clear(); updateBulkUI(); reloadTable();
                    })
                    .fail(function (e) { abp.notify.error((e && e.responseText) || 'Thao tác thất bại'); })
                    .always(function () { abp.ui.clearBusy($('body')); });
            });
        });

     
        refreshPreview();
        updateBulkUI();

    }); 

})();