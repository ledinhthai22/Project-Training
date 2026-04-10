(function () {
    $(function () {
        var _dashboardService = abp.services.app.dashboard;


        var ctx1 = document.getElementById('book-chart');
        var ctx2 = document.getElementById('return-chart');

        if (!ctx1 || !ctx2) return;


        var colors = {
            blue: '#4e73df',
            green: '#1cc88a',
            info: '#36b9cc',
            warning: '#f6c23e',
            danger: '#e74a3b',
            secondary: '#858796',
            light: '#f8f9fc',
            dark: '#5a5c69'
        };

        var bookChart = new Chart(ctx1, {
            type: 'doughnut',
            data: {
                labels: ['Sách sẵn có', 'Sách đang mượn'],
                datasets: [{
                    labels: 'Sách sẵn có',
                    data: [0],
                    backgroundColor: [colors.blue, colors.danger],
                    hoverBackgroundColor: ['#2e59d9', '#be2617'],
                    hoverBorderColor: "rgba(234, 236, 244, 1)",
                }]
            },
            options: {
                maintainAspectRatio: false,
                tooltips: {
                    backgroundColor: "rgb(255,255,255)",
                    bodyFontColor: "#858796",
                    borderColor: '#dddfeb',
                    borderWidth: 1,
                    xPadding: 15,
                    yPadding: 15,
                    displayColors: false,
                    caretPadding: 10,
                },
                legend: {
                    display: true,
                    position: 'bottom'
                },
                cutoutPercentage: 80,
            }
        });

        var returnChart = new Chart(ctx2, {
            type: 'bar',
            data: {
                labels: ['Thống kê'],
                datasets: [
                    {
                        label: 'Trả đúng hạn',
                        data: [0],
                        backgroundColor: colors.blue,
                        hoverBackgroundColor: "#2e59d9",
                        borderColor: "#4e73df",
                        maxBarThickness: 50,
                    },
                    {
                        label: 'Trả quá hạn',
                        data: [0],
                        backgroundColor: colors.danger,
                        hoverBackgroundColor: "#be2617",
                        borderColor: "#e74a3b",
                        maxBarThickness: 50,
                    }
                ]
            },
            options: {
                maintainAspectRatio: false,

                animation: {
                    duration: 1000,
                    easing: 'easeInOutQuart'
                },

                layout: {
                    padding: {
                        left: 10,
                        right: 25,
                        top: 25,
                        bottom: 0
                    }
                },

                scales: {
                    x: {
                        grid: {
                            display: false,
                            drawBorder: false
                        },
                        ticks: {
                            maxTicksLimit: 6
                        }
                    },
                    y: {
                        beginAtZero: true,
                        ticks: {
                            padding: 2,
                            precision: 0
                        },
                        grid: {
                            color: "rgb(234, 236, 244)",
                            drawBorder: false,
                            borderDash: [2]
                        }
                    }
                },

                plugins: {
                    legend: {
                        display: true,
                        position: 'top'
                    }
                }
            }
        });



        var currentPeriod = 'day';

        function loadDashboardData(period) {
            currentPeriod = period;

            abp.ajax({
                url: abp.appPath + 'Dashboard/GetBookStatistics',
                type: 'GET',
                success: function (res) {
                    var data = res.result || res;
                    var total = data.total || 0;
                    var borrowed = data.borrowed || 0;
                    var available = total - borrowed;

                    bookChart.data.datasets[0].data = [available, borrowed];
                    bookChart.update();
                }
            });

            abp.ajax({
                url: abp.appPath + 'Dashboard/GetCountObject',
                type: 'GET',
                success: function (res) {
                    var data = res.result || res;

                    $('#total-books').text(data.totalBooks || 0);
                    $('#borrowing-books').text(data.totalBorrows || 0);
                    $('#Total-Author').text(data.totalAuthors || 0);
                    $('#Total-Categories').text(data.totalCategories || 0);
                }
            });
            abp.ajax({
                url: abp.appPath + 'Dashboard/GetReturnStatistics',
                data: { period: period },
                type: 'GET',
                success: function (res) {
                    var data = res.result || res;
                    var onTime = data.onTime || data.onTimeCount || 0;
                    var overdue = data.overdue || data.overdueCount || 0;

                    var periodLabels = {
                        'day': 'Hôm nay',
                        'week': 'Tuần này',
                        'month': 'Tháng này',
                        'quarter': 'Quý này',
                        '4months': '4 Tháng này',
                        'year': 'Năm nay'
                    };

                    returnChart.data.labels = [periodLabels[period] || period];
                    returnChart.data.datasets[0].data = [onTime];
                    returnChart.data.datasets[1].data = [overdue];
                    returnChart.update();
                }
            });
        }



        $('#period-filters button').on('click', function () {
            var $btn = $(this);
            var period = $btn.data('period');

            $btn.addClass('active').siblings().removeClass('active');
            loadDashboardData(period);
        });
        var connection = new signalR.HubConnectionBuilder()
            .withUrl("/library-system")
            .withAutomaticReconnect()
            .configureLogging(signalR.LogLevel.Information)
            .build();

        connection.on("refreshDashboardUpdate", function (data) {
            console.log("Realtime Dashboard Update Received:", data);

            // 1. Cập nhật Book Chart ngay lập tức từ data nhận được
            if (bookChart && data) {
                bookChart.data.datasets[0].data = [
                    data.available,
                    data.borrowed
                ];
                bookChart.update();
            }

            // 2. Tải lại Return Chart theo period hiện tại
            loadDashboardData(currentPeriod);
        });

        async function startConnection() {
            try {
                await connection.start();
                console.log("SignalR Connected using transport: " + connection.connection.transport.constructor.name);
            } catch (err) {
                console.error("SignalR Connection Error: ", err);
                setTimeout(startConnection, 5000);
            }
        };

        startConnection();
        loadDashboardData('day');
    });
})();
