// Remember section in localStorage
function navigate(page) {
    localStorage.setItem('lastPage', page);
    switch(page) {
        case 'main':
            window.location.href = 'index.html';
            break;
        case 'login':
            window.location.href = 'login.html';
            break;
        case 'panel':
            window.location.href = 'panel.html';
            break;
    }
}

// Auto-redirect to last section
window.addEventListener('DOMContentLoaded', () => {
    const lastPage = localStorage.getItem('lastPage');
    if (lastPage && window.location.pathname.endsWith('index.html')) {
        navigate(lastPage);
    }
});

// Fetch math tasks
async function getMath() {
    const response = await fetch('/api/getMath?temat=Ułamki%20zwykłe&poziom=1&calkowite=false&ilosc=5', {
        credentials: 'include'
    });
    const data = await response.json();
    document.getElementById('mathOutput').textContent = JSON.stringify(data, null, 2);
}