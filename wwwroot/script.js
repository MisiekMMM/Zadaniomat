async function login() {
    const username = document.getElementById("username").value;
    const password = document.getElementById("password").value;

    const res = await fetch("/login", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include",
        body: JSON.stringify({
            username,
            password
        })
    });

    if (res.ok) {
        checkLogin();
    } else {
        document.getElementById("invalid").style.display = "block"
    }
}

async function logout() {
    await fetch("/logout", {
        method: "POST",
        credentials: "include"
    });

    showLogin();
}

async function checkLogin() {
    const res = await fetch("/secure", {
        credentials: "include"
    });

    if (res.ok) {
        const data = await res.json();
        showLoggedIn(data.message);
    } else {
        showLogin();
    }
}

async function onSubmit(e) {
    e.preventDefault();

    alert("abcdef");

    const outputDiv = document.getElementById("result");
    //outputDiv.innerHTML = ""; // clear previous results

    let data = fetch(`/getMath`)

    if (Array.isArray(data)) {
        data.forEach(book => {
            const zadanieDiv = document.createElement("div");
            zadanieDiv.className = "zadanie";

            zadanieDiv.innerHTML = `
                <form>
                    <h3>Zadanie</h3>
                    <p>Tutaj będzie zadanie</p>

                    <label>
                        Pokaż podpowiedź:
                        <input type="checkbox" class="toggleHint">
                    </label>
                    <p class="hint" style="display:none;">
                        Podpowiedź: Tutaj będzie podpowiedz
                    </p>

                    <label>
                        Pokaż rozwiązanie:
                        <input type="checkbox" class="toggleSolution">
                    </label>
                    <p class="solution" style="display:none;">
                        Rozwiązanie
                    </p>
                </form>
            `;

            outputDiv.appendChild(zadanieDiv);

            zadanieDiv.addEventListener("click", () => {
                togglePopup(true, book.Id, book.Client, book.autor, book.tytul);
            });
        });
    }
}

function showLoggedIn(message) {
    document.getElementById("loginBox").style.display = "none";
    document.getElementById("loggedInBox").style.display = "block";
    document.getElementById("logout").style.display = "block";
}

function showLogin() {
    document.getElementById("logout").style.display = "none";
    document.getElementById("loginBox").style.display = "block";
    document.getElementById("loggedInBox").style.display = "none";
    document.getElementById("invalid").style.display = "none"
}

document.addEventListener("DOMContentLoaded", () => {

    // check login status
    checkLogin();

    // form submit (works with ENTER and button)
    document
        .getElementById("searchForm")
        .addEventListener("submit", onSubmit);

    // hint / solution toggles (event delegation)
    document
        .getElementById("result")
        .addEventListener("change", function (e) {

            if (e.target.classList.contains("toggleHint")) {
                const zadanie = e.target.closest(".zadanie");
                const hint = zadanie.querySelector(".hint");
                hint.style.display = e.target.checked ? "block" : "none";
            }

            if (e.target.classList.contains("toggleSolution")) {
                const zadanie = e.target.closest(".zadanie");
                const solution = zadanie.querySelector(".solution");
                solution.style.display = e.target.checked ? "block" : "none";
            }

        });

});



$(document).ready(function() {
  $('select').selectize({
    sortField: 'text'
  });
});