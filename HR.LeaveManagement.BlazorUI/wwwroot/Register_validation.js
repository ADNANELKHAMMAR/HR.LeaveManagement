// Add this to your page or a separate JS file (e.g., wwwroot/js/registerValidation.js)
window.registerValidation = {
    validateForm: function () {
        const firstName = document.getElementById('FirstName').value.trim();
        const lastName = document.getElementById('LastName').value.trim();
        const username = document.getElementById('UserName').value.trim();
        const email = document.getElementById('Email').value.trim();
        const password = document.getElementById('Password').value;
        const confirm = document.getElementById('ConfirmPassword').value;
        const confirmInput = document.getElementById('ConfirmPassword');
        const errorDiv = document.getElementById('confirmError');

        // Reset previous errors
        confirmInput.classList.remove('is-invalid-custom');
        if (errorDiv) errorDiv.style.display = 'none';

        // Validation rules
        if (!firstName || !lastName || !username || !email || !password || !confirm) {
            alert('Please fill in all fields.');
            return false;
        }
        if (username.length < 3) {
            alert('Username must be at least 3 characters long.');
            return false;
        }
        const emailPattern = /^[^\s@]+@([^\s@.,]+\.)+[^\s@.,]{2,}$/;
        if (!emailPattern.test(email)) {
            alert('Please enter a valid email address.');
            return false;
        }
        if (password.length < 4) {
            alert('Password must be at least 4 characters long.');
            return false;
        }
        if (password !== confirm) {
            confirmInput.classList.add('is-invalid-custom');
            if (errorDiv) errorDiv.style.display = 'block';
            confirmInput.focus();
            return false;
        }
        return true;
    }
};