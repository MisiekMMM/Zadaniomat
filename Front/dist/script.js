"use strict";
const responseLabel = document.getElementById("response");
const btnCall = document.getElementById("btnCall");
document.addEventListener("DOMContentLoaded", () => {
    init();
});
async function init() {
    if (!responseLabel || !btnCall) {
        console.error("Missing required DOM elements");
        return;
    }
    await login();
    btnCall.addEventListener("click", async () => {
        await getMath();
    });
}
async function login() {
    try {
        const response = await fetch("http://localhost:5005/login", {
            method: "POST",
            credentials: "include", // required for cookies
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                username: "admin",
                password: "1234"
            })
        });
        if (!response.ok) {
            throw new Error("Login failed");
        }
        const data = await response.json();
        console.log("Logged in successfully:", data);
    }
    catch (err) {
        console.error("Login error:", err);
    }
}
async function getMath() {
    const tematInput = document.getElementById("temat");
    const poziomInput = document.getElementById("poziom");
    const calkowiteInput = document.getElementById("calkowite");
    const iloscInput = document.getElementById("ilosc");
    if (!tematInput || !poziomInput || !calkowiteInput || !iloscInput || !responseLabel) {
        console.error("Missing required DOM elements");
        return;
    }
    const temat = tematInput.value;
    const poziom = poziomInput.value;
    const calkowite = calkowiteInput.checked;
    const ilosc = iloscInput.value;
    try {
        const response = await fetch(`http://localhost:5005/api/getMath?temat=${encodeURIComponent(temat)}&poziom=${encodeURIComponent(poziom)}&calkowite=${calkowite}&ilosc=${encodeURIComponent(ilosc)}`, {
            credentials: "include"
        });
        if (!response.ok) {
            throw new Error("Request failed");
        }
        const data = await response.json();
        responseLabel.textContent = JSON.stringify(data, null, 2);
    }
    catch (err) {
        console.error("Fetch error:", err);
        responseLabel.textContent = "Error fetching data";
    }
}
