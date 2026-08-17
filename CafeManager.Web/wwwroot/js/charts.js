// Dashboard Charts
$(function () {
    if (typeof window.dashboardData === 'undefined') return;

    // Common Chart.js defaults
    Chart.defaults.font.family = "'Inter', sans-serif";
    Chart.defaults.color = '#858796';

    const themeObserver = new MutationObserver(function (mutations) {
        mutations.forEach(function (mutation) {
            if (mutation.attributeName === 'data-bs-theme') {
                updateChartColors();
            }
        });
    });
    themeObserver.observe(document.documentElement, { attributes: true });

    // Format currency
    function number_format(number, decimals, dec_point, thousands_sep) {
        number = (number + '').replace(',', '').replace(' ', '');
        var n = !isFinite(+number) ? 0 : +number,
            prec = !isFinite(+decimals) ? 0 : Math.abs(decimals),
            sep = (typeof thousands_sep === 'undefined') ? ',' : thousands_sep,
            dec = (typeof dec_point === 'undefined') ? '.' : dec_point,
            s = '',
            toFixedFix = function (n, prec) {
                var k = Math.pow(10, prec);
                return '' + Math.round(n * k) / k;
            };
        s = (prec ? toFixedFix(n, prec) : Math.round(n)).toString().split('.');
        if (s[0].length > 3) {
            s[0] = s[0].replace(/\B(?=(?:\d{3})+(?!\d))/g, sep);
        }
        if ((s[1] || '').length < prec) {
            s[1] = s[1] || '';
            s[1] += new Array(prec - s[1].length + 1).join('0');
        }
        return s.join(dec);
    }

    // 1. Sales Line Chart
    var ctxSales = document.getElementById("salesChart");
    if (ctxSales) {
        window.salesChart = new Chart(ctxSales, {
            type: 'line',
            data: {
                labels: window.dashboardData.salesLabels,
                datasets: [{
                    label: "Revenue",
                    lineTension: 0.3,
                    backgroundColor: "rgba(59, 130, 246, 0.05)",
                    borderColor: "rgba(59, 130, 246, 1)",
                    pointRadius: 3,
                    pointBackgroundColor: "rgba(59, 130, 246, 1)",
                    pointBorderColor: "rgba(59, 130, 246, 1)",
                    pointHoverRadius: 5,
                    pointHoverBackgroundColor: "rgba(59, 130, 246, 1)",
                    pointHoverBorderColor: "rgba(59, 130, 246, 1)",
                    pointHitRadius: 10,
                    pointBorderWidth: 2,
                    data: window.dashboardData.salesData,
                    fill: true
                }],
            },
            options: {
                maintainAspectRatio: false,
                layout: { padding: { left: 10, right: 25, top: 25, bottom: 0 } },
                scales: {
                    x: {
                        grid: { display: false, drawBorder: false },
                        ticks: { maxTicksLimit: 7 }
                    },
                    y: {
                        ticks: {
                            maxTicksLimit: 5,
                            padding: 10,
                            callback: function (value, index, values) {
                                return '$' + number_format(value);
                            }
                        },
                        grid: { color: "rgb(234, 236, 244)", zeroLineColor: "rgb(234, 236, 244)", drawBorder: false, borderDash: [2], zeroLineBorderDash: [2] }
                    }
                },
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: "rgb(255,255,255)",
                        bodyColor: "#858796",
                        titleColor: '#6e707e',
                        titleMarginBottom: 10,
                        titleFont: { size: 14 },
                        borderColor: '#dddfeb',
                        borderWidth: 1,
                        padding: 15,
                        displayColors: false,
                        intersect: false,
                        mode: 'index',
                        caretPadding: 10,
                        callbacks: {
                            label: function (context) {
                                var label = context.dataset.label || '';
                                if (label) label += ': ';
                                label += '$' + number_format(context.parsed.y);
                                return label;
                            }
                        }
                    }
                }
            }
        });
    }

    // 2. Orders Pie Chart
    var ctxOrders = document.getElementById("ordersChart");
    if (ctxOrders) {
        window.ordersChart = new Chart(ctxOrders, {
            type: 'doughnut',
            data: {
                labels: ["Completed", "Pending", "Cancelled"],
                datasets: [{
                    data: window.dashboardData.ordersData,
                    backgroundColor: ['#10b981', '#f59e0b', '#ef4444'],
                    hoverBackgroundColor: ['#059669', '#d97706', '#dc2626'],
                    hoverBorderColor: "rgba(234, 236, 244, 1)",
                }],
            },
            options: {
                maintainAspectRatio: false,
                cutout: '75%',
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: "rgb(255,255,255)",
                        bodyColor: "#858796",
                        borderColor: '#dddfeb',
                        borderWidth: 1,
                        padding: 15,
                        displayColors: false,
                        caretPadding: 10
                    }
                }
            }
        });
    }

    function updateChartColors() {
        const isDark = document.documentElement.getAttribute('data-bs-theme') === 'dark';
        const gridColor = isDark ? "rgba(255, 255, 255, 0.1)" : "rgb(234, 236, 244)";
        const textColor = isDark ? "#cbd5e1" : "#858796";
        const tooltipBg = isDark ? "#1e293b" : "rgb(255, 255, 255)";
        const tooltipBorder = isDark ? "#334155" : "#dddfeb";

        Chart.defaults.color = textColor;

        if (window.salesChart) {
            window.salesChart.options.scales.x.grid.color = gridColor;
            window.salesChart.options.scales.y.grid.color = gridColor;
            window.salesChart.options.plugins.tooltip.backgroundColor = tooltipBg;
            window.salesChart.options.plugins.tooltip.borderColor = tooltipBorder;
            window.salesChart.update();
        }

        if (window.ordersChart) {
            window.ordersChart.options.plugins.tooltip.backgroundColor = tooltipBg;
            window.ordersChart.options.plugins.tooltip.borderColor = tooltipBorder;
            window.ordersChart.update();
        }
    }
});
