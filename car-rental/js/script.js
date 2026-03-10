// Handle Booking Calculation
function initBooking() {
    const daysInput = document.getElementById('rental-days');
    const priceDisplay = document.getElementById('total-amount');

    if (daysInput && priceDisplay) {
        // Get price per day from URL or set default
        const urlParams = new URLSearchParams(window.location.search);
        let pricePerDay = urlParams.get('price') || 2500;
        let carName = urlParams.get('car') || 'Hyundai Creta';

        // Setup initial display
        const carNameDisplay = document.getElementById('display-car-name');
        const pricePerDayDisplay = document.getElementById('display-price-day');

        if (carNameDisplay) carNameDisplay.textContent = carName;
        if (pricePerDayDisplay) pricePerDayDisplay.textContent = '₹' + pricePerDay;

        // Calculate on input change
        daysInput.addEventListener('input', function () {
            const days = parseInt(this.value) || 0;
            const total = days * parseInt(pricePerDay);
            priceDisplay.textContent = '₹' + total;
            document.getElementById('hidden-total-input').value = total;
        });

        // Initial Trigger
        daysInput.dispatchEvent(new Event('input'));
    }
}

// Handle Form Submissions
function initForms() {
    const signupForm = document.getElementById('signup-form');
    if (signupForm) {
        signupForm.addEventListener('submit', function (e) {
            e.preventDefault();
            const pass = document.getElementById('password').value;
            const confirm = document.getElementById('confirm-password').value;

            if (pass !== confirm) {
                alert('Passwords do not match!');
                return;
            }
            // Mock success
            window.location.href = 'login.html?registered=true';
        });
    }

    const loginForm = document.getElementById('login-form');
    if (loginForm) {
        loginForm.addEventListener('submit', function (e) {
            e.preventDefault();
            window.location.href = 'index.html';
        });
    }

    const bookingForm = document.getElementById('booking-form');
    if (bookingForm) {
        bookingForm.addEventListener('submit', function (e) {
            e.preventDefault();
            const carName = document.getElementById('display-car-name').textContent;
            const days = document.getElementById('rental-days').value;
            const total = document.getElementById('hidden-total-input').value;

            window.location.href = `payment.html?car=${encodeURIComponent(carName)}&days=${days}&total=${total}`;
        });
    }

    const paymentForms = document.querySelectorAll('.payment-form');
    paymentForms.forEach(form => {
        form.addEventListener('submit', function (e) {
            e.preventDefault();
            alert('Your booking has been confirmed! We will contact you shortly.');
            window.setTimeout(() => {
                window.location.href = 'index.html';
            }, 1000);
        });
    });
}

// Populate Payment Info
function initPayment() {
    const paymentPage = document.getElementById('payment-page-wrapper');
    if (paymentPage) {
        const urlParams = new URLSearchParams(window.location.search);
        document.getElementById('pay-car-name').textContent = urlParams.get('car') || 'Unknown Car';
        document.getElementById('pay-days').textContent = urlParams.get('days') || '0';
        document.getElementById('pay-total').textContent = '₹' + (urlParams.get('total') || '0');
    }
}

// Initialize when DOM loaded
document.addEventListener('DOMContentLoaded', () => {
    initBooking();
    initForms();
    initPayment();
});
