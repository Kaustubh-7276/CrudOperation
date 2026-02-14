(function () {
    if (typeof Chart === 'undefined') return;

    var byAccountChart, monthlyChart, pieChart;

    function buildCharts(data) {
        byAccountChart = new Chart(document.getElementById('byAccountChart').getContext('2d'), {
            type: 'bar',
            data: {
                labels: data.accountLabels, datasets: [
                    { label: 'Credit', data: data.accountCredits, borderWidth: 1 },
                    { label: 'Debit', data: data.accountDebits, borderWidth: 1 }
                ]
            }
        });

        monthlyChart = new Chart(document.getElementById('monthlyChart').getContext('2d'), {
            type: 'line',
            data: {
                labels: data.monthLabels, datasets: [
                    { label: 'Credit', data: data.monthCredits, borderWidth: 2 },
                    { label: 'Debit', data: data.monthDebits, borderWidth: 2 }
                ]
            }
        });

        pieChart = new Chart(document.getElementById('pieChart').getContext('2d'), {
            type: 'pie',
            data: { labels: ['Credit', 'Debit'], datasets: [{ data: [data.totalCredit, data.totalDebit] }] }
        });
    }

    function updateCharts(data) {
        byAccountChart.data.labels = data.accountLabels;
        byAccountChart.data.datasets[0].data = data.accountCredits;
        byAccountChart.data.datasets[1].data = data.accountDebits;
        byAccountChart.update();

        monthlyChart.data.labels = data.monthLabels;
        monthlyChart.data.datasets[0].data = data.monthCredits;
        monthlyChart.data.datasets[1].data = data.monthDebits;
        monthlyChart.update();

        pieChart.data.datasets[0].data = [data.totalCredit, data.totalDebit];
        pieChart.update();
    }

    function getParams() {
        var f = document.querySelector('input[name="fromDate"]');
        var t = document.querySelector('input[name="toDate"]');
        return { fromDate: f ? f.value : '', toDate: t ? t.value : '' };
    }

    function fetchData(init) {
        var p = getParams();
        fetch('/Dashboard/Data?fromDate=' + encodeURIComponent(p.fromDate) + '&toDate=' + encodeURIComponent(p.toDate),
            { credentials: 'same-origin' })
            .then(r => r.json())
            .then(d => { if (!d.error) init ? buildCharts(d) : updateCharts(d); });
    }

    fetchData(true);
    setInterval(function () { fetchData(false); }, 60000);
})();
