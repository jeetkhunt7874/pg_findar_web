// PG Finder - Main JavaScript File

document.addEventListener('DOMContentLoaded', function() {
    console.log('PG Finder application loaded');

    // Initialize event listeners
    initializeButtons();
    initializeSearch();
});

// Initialize button click handlers
function initializeButtons() {
    const loginBtn = document.querySelector('.btn-login');
    const signupBtn = document.querySelector('.btn-signup');
    const viewBtns = document.querySelectorAll('.btn-view');

    if (loginBtn) {
        loginBtn.addEventListener('click', function() {
            window.location.href = 'Pages/Login.aspx';
        });
    }

    if (signupBtn) {
        signupBtn.addEventListener('click', function() {
            window.location.href = 'Pages/Register.aspx';
        });
    }

    viewBtns.forEach(btn => {
        btn.addEventListener('click', function(e) {
            e.preventDefault();
            alert('PG details page coming soon!');
        });
    });
}

// Initialize search functionality
function initializeSearch() {
    const searchBtn = document.querySelector('.search-btn');
    if (searchBtn) {
        searchBtn.addEventListener('click', function() {
            const location = document.querySelectorAll('.search-input')[0].value;
            const date = document.querySelectorAll('.search-input')[1].value;
            const type = document.querySelectorAll('.search-input')[2].value;

            console.log('Search:', { location, date, type });
            alert(`Searching for PGs in ${location}...`);
        });
    }
}

// Utility function for API calls
function apiCall(endpoint, method = 'GET', data = null) {
    const options = {
        method: method,
        headers: {
            'Content-Type': 'application/json'
        }
    };

    if (data) {
        options.body = JSON.stringify(data);
    }

    return fetch(endpoint, options)
        .then(response => response.json())
        .catch(error => console.error('API Error:', error));
}
