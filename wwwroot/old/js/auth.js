const loginForm = document.getElementById('loginForm');
if (loginForm) {
    loginForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        const username = document.getElementById('username').value;
        const password = document.getElementById('password').value;

        const response = await fetch('/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ username, password }),
            credentials: 'include'
        });

        if (response.ok) {
            localStorage.setItem('lastPage', 'panel');
            window.location.href = 'panel.html';
        } else {
            document.getElementById('loginMsg').textContent = 'Login failed!';
        }
    });
}

// Logout function
async function logout() {
    await fetch('/logout', { method: 'POST', credentials: 'include' });
    localStorage.setItem('lastPage', 'login');
    window.location.href = 'login.html';
}

// Show welcome message on panel
window.addEventListener('DOMContentLoaded', async () => {
    if (window.location.pathname.endsWith('panel.html')) {
        try {
            const response = await fetch('/secure', { credentials: 'include' });
            if (response.ok) {
                const data = await response.json();
                document.getElementById('welcomeMsg').textContent = data.message;
            } else {
                logout();
            }
        } catch {
            logout();
        }
    }
});