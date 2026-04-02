var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
var __generator = (this && this.__generator) || function (thisArg, body) {
    var _ = { label: 0, sent: function() { if (t[0] & 1) throw t[1]; return t[1]; }, trys: [], ops: [] }, f, y, t, g = Object.create((typeof Iterator === "function" ? Iterator : Object).prototype);
    return g.next = verb(0), g["throw"] = verb(1), g["return"] = verb(2), typeof Symbol === "function" && (g[Symbol.iterator] = function() { return this; }), g;
    function verb(n) { return function (v) { return step([n, v]); }; }
    function step(op) {
        if (f) throw new TypeError("Generator is already executing.");
        while (g && (g = 0, op[0] && (_ = 0)), _) try {
            if (f = 1, y && (t = op[0] & 2 ? y["return"] : op[0] ? y["throw"] || ((t = y["return"]) && t.call(y), 0) : y.next) && !(t = t.call(y, op[1])).done) return t;
            if (y = 0, t) op = [op[0] & 2, t.value];
            switch (op[0]) {
                case 0: case 1: t = op; break;
                case 4: _.label++; return { value: op[1], done: false };
                case 5: _.label++; y = op[1]; op = [0]; continue;
                case 7: op = _.ops.pop(); _.trys.pop(); continue;
                default:
                    if (!(t = _.trys, t = t.length > 0 && t[t.length - 1]) && (op[0] === 6 || op[0] === 2)) { _ = 0; continue; }
                    if (op[0] === 3 && (!t || (op[1] > t[0] && op[1] < t[3]))) { _.label = op[1]; break; }
                    if (op[0] === 6 && _.label < t[1]) { _.label = t[1]; t = op; break; }
                    if (t && _.label < t[2]) { _.label = t[2]; _.ops.push(op); break; }
                    if (t[2]) _.ops.pop();
                    _.trys.pop(); continue;
            }
            op = body.call(thisArg, _);
        } catch (e) { op = [6, e]; y = 0; } finally { f = t = 0; }
        if (op[0] & 5) throw op[1]; return { value: op[0] ? op[1] : void 0, done: true };
    }
};
function login() {
    return __awaiter(this, void 0, void 0, function () {
        var usernameField, passwordField, username, password, res, invalid;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    usernameField = document.getElementById("username");
                    passwordField = document.getElementById("password");
                    username = usernameField.value;
                    password = passwordField.value;
                    return [4 /*yield*/, fetch("/login", {
                            method: "POST",
                            headers: {
                                "Content-Type": "application/json"
                            },
                            credentials: "include",
                            body: JSON.stringify({
                                username: username,
                                password: password
                            })
                        })];
                case 1:
                    res = _a.sent();
                    if (res.ok) {
                        checkLogin();
                    }
                    else {
                        invalid = document.getElementById("invalid");
                        invalid.textContent = "Błędny login lub hasło!";
                        invalid.style.display = "block";
                        invalid.style.color = "red";
                    }
                    return [2 /*return*/];
            }
        });
    });
}
function SignUp() {
    return __awaiter(this, void 0, void 0, function () {
        var usernameField, passwordField, username, password, res, invalid, invalid;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    usernameField = document.getElementById("username");
                    passwordField = document.getElementById("password");
                    username = usernameField.value;
                    password = passwordField.value;
                    return [4 /*yield*/, fetch("/signup", {
                            method: "POST",
                            headers: {
                                "Content-Type": "application/json"
                            },
                            credentials: "include",
                            body: JSON.stringify({
                                username: username,
                                password: password
                            })
                        })];
                case 1:
                    res = _a.sent();
                    if (res.ok) {
                        invalid = document.getElementById("invalid");
                        invalid.textContent = "Utworzono konto! Możesz się teraz zalogować.";
                        invalid.style.display = "block";
                        invalid.style.color = "green";
                    }
                    else {
                        invalid = document.getElementById("invalid");
                        invalid.textContent = "Taki użytkownik już istnieje!";
                        invalid.style.display = "block";
                        invalid.style.color = "red";
                    }
                    return [2 /*return*/];
            }
        });
    });
}
function logout() {
    return __awaiter(this, void 0, void 0, function () {
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0: return [4 /*yield*/, fetch("/logout", {
                        method: "POST",
                        credentials: "include"
                    })];
                case 1:
                    _a.sent();
                    showLogin();
                    return [2 /*return*/];
            }
        });
    });
}
function checkLogin() {
    return __awaiter(this, void 0, void 0, function () {
        var res, data, _a, _b, hasAdmin, pageContent;
        return __generator(this, function (_c) {
            switch (_c.label) {
                case 0: return [4 /*yield*/, fetch("/secure", {
                        credentials: "include"
                    })];
                case 1:
                    res = _c.sent();
                    if (!res.ok) return [3 /*break*/, 3];
                    _b = (_a = JSON).parse;
                    return [4 /*yield*/, res.text()];
                case 2:
                    data = _b.apply(_a, [_c.sent()]);
                    hasAdmin = data.hasAdmin;
                    pageContent = data.htmlContent;
                    //alert("c")
                    showLoggedIn(hasAdmin, pageContent);
                    return [3 /*break*/, 4];
                case 3:
                    showLogin();
                    _c.label = 4;
                case 4: return [2 /*return*/];
            }
        });
    });
}
function SetZadania() {
    return __awaiter(this, void 0, void 0, function () {
        var response;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0: return [4 /*yield*/, fetch("/setZadania", {
                        credentials: "include"
                    })];
                case 1:
                    response = _a.sent();
                    console.log(response);
                    return [2 /*return*/];
            }
        });
    });
}
function onSubmit(e) {
    return __awaiter(this, void 0, void 0, function () {
        var outputDiv, tematField, poziomField, calkowiteField, iloscField, temat, poziom, calkowite, ilosc, respose, data, numerZadania;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    e.preventDefault();
                    outputDiv = document.getElementById("result");
                    outputDiv.innerHTML = "";
                    tematField = document.getElementById("sel");
                    poziomField = document.getElementById("level");
                    calkowiteField = document.getElementById("calkowite");
                    iloscField = document.getElementById("ilosc");
                    temat = tematField.value;
                    poziom = poziomField.value;
                    calkowite = calkowiteField.checked;
                    ilosc = iloscField.value;
                    console.log("t ".concat(temat, ", p ").concat(poziom, ", c ").concat(calkowite, ", i ").concat(ilosc));
                    return [4 /*yield*/, fetch("/getMath?temat=".concat(temat, "&poziom=").concat(poziom, "&calkowite=").concat(calkowite, "&ilosc=").concat(ilosc))];
                case 1:
                    respose = _a.sent();
                    return [4 /*yield*/, respose.json()];
                case 2:
                    data = _a.sent();
                    console.log(data.z);
                    numerZadania = 1;
                    if (Array.isArray(data.z)) {
                        data.z.forEach(function (zadanie) {
                            var polecenie = zadanie.polecenie;
                            var podpowiedz = zadanie.podpowiedz;
                            var rozwiazanie = zadanie.rozwiazanie;
                            var sciezkaZdjecia = zadanie.sciezkaZdjecia;
                            var poziom = zadanie.poziomTrudnosci;
                            var zadanieDiv = document.createElement("div");
                            zadanieDiv.className = "zadanie";
                            zadanieDiv.innerHTML = "\n                <form>\n                    <h3>Zadanie ".concat(numerZadania, " - Poziom trudno\u015Bci: ").concat(poziom, "</h3>\n                    <p>").concat(polecenie, "</p>\n                    \n                    ").concat(sciezkaZdjecia != "" ? "<img src=\"/image?name=".concat(sciezkaZdjecia, "\">") : "", "\n\n                    <label>\n                        Poka\u017C podpowied\u017A:\n                        <input type=\"checkbox\" class=\"toggleHint\">\n                    </label>\n                    <p class=\"hint\" style=\"display:none;\">\n                        Podpowied\u017A: ").concat(podpowiedz, "\n                    </p>\n\n                    <label>\n                        Poka\u017C rozwi\u0105zanie:\n                        <input type=\"checkbox\" class=\"toggleSolution\">\n                    </label>\n                    <p class=\"solution\" style=\"display:none;\">\n                        Rozwi\u0105zanie: ").concat(rozwiazanie, "\n                    </p>\n                </form>\n            ");
                            outputDiv.appendChild(zadanieDiv);
                            numerZadania += 1;
                        });
                    }
                    return [2 /*return*/];
            }
        });
    });
}
function showLoggedIn(hasAdmin, pageContent) {
    return __awaiter(this, void 0, void 0, function () {
        var data, selectize, adminDiv, dodajButton;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0: return [4 /*yield*/, fetch("/getTopics")];
                case 1: return [4 /*yield*/, (_a.sent()).json()];
                case 2:
                    data = _a.sent();
                    console.log(data);
                    document.getElementById("loginBox").style.display = "none";
                    document.getElementById("loggedInBox").style.display = "block";
                    document.getElementById("logout").style.display = "block";
                    selectize = $('#sel')[0].selectize;
                    selectize.clearOptions();
                    data.t.forEach(function (temat) {
                        selectize.addOption({
                            value: temat,
                            text: temat
                        });
                    });
                    selectize.refreshOptions(false);
                    adminDiv = document.getElementById("admin");
                    adminDiv.style.display = "none";
                    dodajButton = document.getElementById("dodajBtn");
                    console.log("hasAdmin: ".concat(hasAdmin));
                    console.log("hasAdmin === true: ".concat(hasAdmin === true));
                    if (hasAdmin === true) {
                        dodajButton.style.display = "block";
                        //alert("a")
                        dodajButton.onclick = function () {
                            adminDiv.style.display = adminDiv.style.display === "block" ? "none" : "block";
                            //adminDiv.innerHTML = pageContent;
                        };
                    }
                    else {
                        dodajButton.style.display = "none";
                    }
                    return [2 /*return*/];
            }
        });
    });
}
function showLogin() {
    document.getElementById("admin").style.display = "block";
    document.getElementById("logout").style.display = "none";
    document.getElementById("loginBox").style.display = "block";
    document.getElementById("loggedInBox").style.display = "none";
    document.getElementById("invalid").style.display = "none";
    document.getElementById("dodajBtn").style.display = "none";
}
function createZadanie(e) {
    return __awaiter(this, void 0, void 0, function () {
        var temat, poziom, iloscImion, pattern, podpowiedz, zasady, wzor, res, status;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    e.preventDefault();
                    temat = document.getElementById("tematAdmin").value;
                    poziom = document.getElementById("poziomAdmin").value;
                    iloscImion = document.getElementById("iloscImionAdmin").value;
                    pattern = document.getElementById("patternAdmin").value;
                    podpowiedz = document.getElementById("podpowiedzAdmin").value;
                    zasady = document.getElementById("zasadyAdmin").value;
                    wzor = document.getElementById("wzorAdmin").value;
                    return [4 /*yield*/, fetch("/create?temat=".concat(temat, "&poziom=").concat(poziom, "&iloscImion=").concat(iloscImion, "&pattern=").concat(pattern, "&podpowiedz=").concat(podpowiedz, "&zasady=").concat(zasady, "&wzor=").concat(wzor), {
                            method: "POST",
                            credentials: "include"
                        })];
                case 1:
                    res = _a.sent();
                    status = document.getElementById("createStatus");
                    if (res.ok) {
                        status.textContent = "Zadanie dodane!";
                        status.style.color = "green";
                    }
                    else {
                        status.textContent = "Błąd podczas dodawania.";
                        status.style.color = "red";
                    }
                    return [2 /*return*/];
            }
        });
    });
}
document.addEventListener("DOMContentLoaded", function () {
    showLogin();
    checkLogin();
    document.getElementById("createForm").addEventListener("submit", createZadanie);
    document
        .getElementById("searchForm")
        .addEventListener("submit", onSubmit);
    document
        .getElementById("result")
        .addEventListener("change", function (e) {
        var target = e.target;
        if (!target)
            return;
        if (target.classList.contains("toggleHint")) {
            var zadanie = target.closest(".zadanie");
            var hint = zadanie.querySelector(".hint");
            hint.style.display = target.checked ? "block" : "none";
        }
        if (target.classList.contains("toggleSolution")) {
            var zadanie = target.closest(".zadanie");
            var solution = zadanie.querySelector(".solution");
            solution.style.display = target.checked ? "block" : "none";
        }
    });
});
$(document).ready(function () {
    $('select').selectize({
        sortField: 'text'
    });
});
