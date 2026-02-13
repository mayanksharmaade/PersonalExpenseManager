// Store chart instances to prevent memory leaks and "canvas in use" errors
window.chartInstances = window.chartInstances || {};

window.createIncomeExpenseChart = (income, expense) => {
    const canvas = document.getElementById('incomeExpenseChart');
    if (!canvas) return; // Exit if element isn't in DOM yet

    // Destroy existing instance if it exists
    if (window.chartInstances['incomeExpenseChart']) {
        window.chartInstances['incomeExpenseChart'].destroy();
    }

    const ctx = canvas.getContext('2d');
    window.chartInstances['incomeExpenseChart'] = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Income', 'Expenses'],
            datasets: [{
                label: 'Amount ($)',
                data: [income, expense],
                backgroundColor: ['#28a745', '#dc3545']
            }]
        },
        options: {
            responsive: true,
            scales: { y: { beginAtZero: true } }
        }
    });
};

window.createExpenseCategoryChart = (categoryData) => {
    const canvas = document.getElementById('expenseCategoryChart');
    if (!canvas) return;

    // Destroy existing instance if it exists
    if (window.chartInstances['expenseCategoryChart']) {
        window.chartInstances['expenseCategoryChart'].destroy();
    }

    const ctx = canvas.getContext('2d');
    window.chartInstances['expenseCategoryChart'] = new Chart(ctx, {
        type: 'pie',
        data: {
            labels: categoryData.map(c => c.category || c.Category), // Handles casing variations
            datasets: [{
                data: categoryData.map(c => c.amount || c.Amount),
                backgroundColor: [
                    '#FF6384', '#36A2EB', '#FFCE56', '#4BC0C0',
                    '#9966FF', '#FF9F40', '#FF6384', '#C9CBCF'
                ]
            }]
        },
        options: {
            responsive: true
        }
    });
};
