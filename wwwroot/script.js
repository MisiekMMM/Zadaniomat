let responseLabel = document.getElementById("response");

document.getElementById("btnCall").addEventListener("click", () => {
    GetGet();
});

async function GetGet() {
    const temat = document.getElementById("temat").value;
    const poziom = document.getElementById("poziom").value;
    const calkowite = document.getElementById("calkowite").checked;
    const ilosc = document.getElementById("ilosc").value;

    const response = await fetch(
        `/api/getMath?temat=${encodeURIComponent(temat)}&poziom=${encodeURIComponent(poziom)}&calkowite=${calkowite}&ilosc=${ilosc}`, {
            method: "GET",
            credentials: "include"
        }
    );

    const text = await response.text();
    responseLabel.textContent = text;
}