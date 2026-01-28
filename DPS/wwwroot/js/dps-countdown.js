// DPS Deadline Countdown Timer

function formatTimeRemaining(dueDate) {
    const now = new Date();
    const deadline = new Date(dueDate);
    const diff = deadline - now;

    if (diff <= 0) {
        return "Quá hạn!";
    }

    const days = Math.floor(diff / (1000 * 60 * 60 * 24));
    const hours = Math.floor((diff % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
    const minutes = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60));

    if (days > 0) {
        return `${days} ngày ${hours} giờ`;
    } else if (hours > 0) {
        return `${hours} giờ ${minutes} phút`;
    } else {
        return `${minutes} phút`;
    }
}

function updateCountdown() {
    const countdownElements = document.querySelectorAll('[data-due-date]');
    countdownElements.forEach(element => {
        const dueDate = element.getAttribute('data-due-date');
        element.textContent = formatTimeRemaining(dueDate);

        // Highlight nếu còn dưới 24 giờ
        const deadline = new Date(dueDate);
        const now = new Date();
        const hoursRemaining = (deadline - now) / (1000 * 60 * 60);

        const row = element.closest('tr');
        if (row) {
            row.classList.remove('deadline-row-urgent', 'deadline-row-overdue');
            
            if (hoursRemaining < 0) {
                row.classList.add('deadline-row-overdue');
            } else if (hoursRemaining < 24) {
                row.classList.add('deadline-row-urgent');
            }
        }
    });
}

// Update countdown mỗi phút
document.addEventListener('DOMContentLoaded', function () {
    updateCountdown();
    setInterval(updateCountdown, 60000); // Update mỗi 60 giây
});
