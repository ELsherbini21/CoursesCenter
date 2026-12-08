'use strict';

// Bar charts show one measure, so they use one colour and no legend (the title names it).
// Pass and fail are states, so they use the status colours, with text labels in the legend.
const charts = [];

function draw() {
    charts.splice(0).forEach(chart => chart.destroy());

    const style = getComputedStyle(document.documentElement);
    const isDark = document.documentElement.getAttribute('data-bs-theme') === 'dark';
    const text = style.getPropertyValue('--bs-secondary-color').trim();
    const grid = style.getPropertyValue('--bs-border-color').trim();
    const surface = style.getPropertyValue('--app-surface').trim();
    const series = isDark ? '#3987e5' : '#2a78d6';
    const status = ['#0ca30c', '#d03b3b'];

    document.querySelectorAll('canvas[data-chart]').forEach(canvas => {
        const data = JSON.parse(canvas.dataset.chart);
        const isBar = data.Type === 'bar';

        charts.push(new Chart(canvas, {
            type: data.Type,
            data: {
                labels: data.Labels,
                datasets: [{
                    label: data.Title,
                    data: data.Values,
                    backgroundColor: isBar ? series : status,
                    borderRadius: isBar ? 4 : 0,
                    borderColor: surface,
                    borderWidth: isBar ? 0 : 2,
                    maxBarThickness: 36
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: { legend: { display: !isBar, position: 'bottom', labels: { color: text } } },
                scales: isBar ? {
                    x: { grid: { display: false }, ticks: { color: text } },
                    y: { beginAtZero: true, grid: { color: grid }, ticks: { color: text, precision: 0 } }
                } : {}
            }
        }));
    });
}

draw();
document.addEventListener('themechange', draw);
