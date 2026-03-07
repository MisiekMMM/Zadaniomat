async function login() {
    const username = document.getElementById("username").value
    const password = document.getElementById("password").value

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
    })

    if (res.ok) {
        checkLogin()
    } else {
        alert("Login failed")
    }
}

async function logout() {
    await fetch("/logout", {
        method: "POST",
        credentials: "include"
    })

    showLogin()
}

async function checkLogin() {
    const res = await fetch("/secure", {
        credentials: "include"
    })

    if (res.ok) {
        const data = await res.json()
        showLoggedIn(data.message)
    } else {
        showLogin()
    }
}

async function onSubmit(e) {
    e.preventDefault()
    alert("Bad")
}

function showLoggedIn(message) {
    document.getElementById("loginBox").style.display = "none"
    document.getElementById("loggedInBox").style.display = "block"
    document.getElementById("logout").style.display = "block"

    document.getElementById("searchForm").addEventListener("submit", onSubmit)
}

function showLogin() {
    document.getElementById("logout").style.display = "none"
    document.getElementById("loginBox").style.display = "block"
    document.getElementById("loggedInBox").style.display = "none"
    document.getElementById("searchForm").removeEventListener("submit", onSubmit)
}

checkLogin()