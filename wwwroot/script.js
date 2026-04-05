"use strict";
async function login() {
    const usernameField = document.getElementById("username");
    const passwordField = document.getElementById("password");
    const username = usernameField.value;
    const password = passwordField.value;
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
    }
    else {
        let invalid = document.getElementById("invalid");
        invalid.textContent = "Błędny login lub hasło!";
        invalid.style.display = "block";
        invalid.style.color = "red";
    }
}
async function SignUp() {
    const usernameField = document.getElementById("username");
    const passwordField = document.getElementById("password");
    const username = usernameField.value;
    const password = passwordField.value;
    const res = await fetch("/signup", {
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
        let invalid = document.getElementById("invalid");
        invalid.textContent = "Utworzono konto! Możesz się teraz zalogować.";
        invalid.style.display = "block";
        invalid.style.color = "green";
    }
    else {
        let invalid = document.getElementById("invalid");
        invalid.textContent = "Taki użytkownik już istnieje!";
        invalid.style.display = "block";
        invalid.style.color = "red";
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
    //alert("d")
    if (res.ok) {
        const data = JSON.parse(await res.text());
        const hasAdmin = data.hasAdmin;
        let pageContent = data.htmlContent;
        //alert("c")
        showLoggedIn(hasAdmin, pageContent);
    }
    else {
        showLogin();
    }
}
async function SetZadania() {
    let response = await fetch("/setZadania", {
        credentials: "include"
    });
    console.log(response);
}
async function onSubmit(e) {
    e.preventDefault();
    const outputDiv = document.getElementById("result");
    outputDiv.innerHTML = "";
    let tematField = document.getElementById("sel");
    let poziomField = document.getElementById("level");
    let calkowiteField = document.getElementById("calkowite");
    let iloscField = document.getElementById("ilosc");
    let temat = tematField.value;
    let poziom = poziomField.value;
    let calkowite = calkowiteField.checked;
    let ilosc = iloscField.value;
    console.log(`t ${temat}, p ${poziom}, c ${calkowite}, i ${ilosc}`);
    let respose = await fetch(`/getMath?temat=${temat}&poziom=${poziom}&calkowite=${calkowite}&ilosc=${ilosc}`);
    let data = await respose.json();
    console.log(data.z);
    let numerZadania = 1;
    if (Array.isArray(data.z)) {
        data.z.forEach(zadanie => {
            const polecenie = zadanie.polecenie;
            const podpowiedz = zadanie.podpowiedz;
            const rozwiazanie = zadanie.rozwiazanie;
            const sciezkaZdjecia = zadanie.sciezkaZdjecia;
            const poziom = zadanie.poziomTrudnosci;
            const zadanieDiv = document.createElement("div");
            zadanieDiv.className = "zadanie";
            zadanieDiv.innerHTML = `
                <form>
                    <h3>Zadanie ${numerZadania} - Poziom trudności: ${poziom}</h3>
                    <p>${polecenie}</p>
                    
                    ${sciezkaZdjecia != "" ? `<img src="/image?name=${sciezkaZdjecia}">` : ""}

                    <label>
                        Pokaż podpowiedź:
                        <input type="checkbox" class="toggleHint">
                    </label>
                    <p class="hint" style="display:none;">
                        Podpowiedź: ${podpowiedz}
                    </p>

                    <label>
                        Pokaż rozwiązanie:
                        <input type="checkbox" class="toggleSolution">
                    </label>
                    <p class="solution" style="display:none;">
                        Rozwiązanie: ${rozwiazanie}
                    </p>
                </form>
            `;
            outputDiv.appendChild(zadanieDiv);
            numerZadania += 1;
        });
    }
}
async function showLoggedIn(hasAdmin, pageContent) {
    const data = await (await fetch("/getTopics")).json();
    console.log(data);
    document.getElementById("loginBox").style.display = "none";
    document.getElementById("loggedInBox").style.display = "block";
    document.getElementById("logout").style.display = "block";
    //const tematy = document.getElementById("sel")!;
    const selectize = $('#sel')[0].selectize;
    selectize.clearOptions();
    data.t.forEach((temat) => {
        selectize.addOption({
            value: temat,
            text: temat
        });
    });
    selectize.refreshOptions(false);
    const adminDiv = document.getElementById("admin");
    adminDiv.style.display = "none";
    const dodajButton = document.getElementById("dodajBtn");
    console.log(`hasAdmin: ${hasAdmin}`);
    console.log(`hasAdmin === true: ${hasAdmin === true}`);
    if (hasAdmin === true) {
        dodajButton.style.display = "block";
        //alert("a")
        dodajButton.onclick = () => {
            adminDiv.style.display = adminDiv.style.display === "block" ? "none" : "block";
            //adminDiv.innerHTML = pageContent;
        };
    }
    else {
        dodajButton.style.display = "none";
    }
}
function showLogin() {
    document.getElementById("admin").style.display = "block";
    document.getElementById("logout").style.display = "none";
    document.getElementById("loginBox").style.display = "block";
    document.getElementById("loggedInBox").style.display = "none";
    document.getElementById("invalid").style.display = "none";
    document.getElementById("dodajBtn").style.display = "none";
}
// async function createZadanie(e: SubmitEvent) {
//     e.preventDefault();
//     const temat = (document.getElementById("tematAdmin") as HTMLInputElement).value;
//     const poziom =( document.getElementById("poziomAdmin") as HTMLInputElement).value;
//     const iloscImion = (document.getElementById("iloscImionAdmin") as HTMLInputElement).value;
//     const pattern = (document.getElementById("patternAdmin") as HTMLInputElement).value;
//     const podpowiedz = (document.getElementById("podpowiedzAdmin") as HTMLInputElement).value;
//     const zasady = (document.getElementById("zasadyAdmin") as HTMLInputElement).value;
//     const wzor = (document.getElementById("wzorAdmin") as HTMLInputElement).value;
//     const res = await fetch(`/create?temat=${temat}&poziom=${poziom}&iloscImion=${iloscImion}&pattern=${pattern}&podpowiedz=${podpowiedz}&zasady=${zasady}&wzor=${wzor}`, {
//         method: "POST",
//         credentials: "include"
//     });
//     const status = document.getElementById("createStatus")!;
//     if (res.ok) {
//         status.textContent = "Zadanie dodane!";
//         status.style.color = "green";
//     } else {
//         status.textContent = "Błąd podczas dodawania.";
//         status.style.color = "red";
//     }
// }
document.addEventListener("DOMContentLoaded", () => {
    showLogin();
    checkLogin();
    document
        .getElementById("searchForm")
        .addEventListener("submit", onSubmit);
    document
        .getElementById("result")
        .addEventListener("change", function (e) {
        const target = e.target;
        if (!target)
            return;
        if (target.classList.contains("toggleHint")) {
            const zadanie = target.closest(".zadanie");
            const hint = zadanie.querySelector(".hint");
            hint.style.display = target.checked ? "block" : "none";
        }
        if (target.classList.contains("toggleSolution")) {
            const zadanie = target.closest(".zadanie");
            const solution = zadanie.querySelector(".solution");
            solution.style.display = target.checked ? "block" : "none";
        }
    });
});
$(document).ready(function () {
    $('select').selectize({
        sortField: 'text'
    });
});
