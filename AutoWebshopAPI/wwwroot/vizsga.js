function betoltes() {
    let body = document.getElementById("tb_adatok");
    body.innerHTML = "";
    fetch("api/alkatresz")
        .then(r => r.json())
        .then(adatok => {
            adatok.forEach(elem => {
                let sor = document.createElement("tr");
                sor.innerHTML = `
                <td>${elem.alkatreszId}</td>
                <td>${elem.cikkszam}</td>
                <td>${elem.nev}</td>
                <td>${elem.gyarto}</td>
                <td>${elem.ar} Ft</td>
                <td>${elem.kategoriaFk}</td>
            `;
                body.appendChild(sor);
            });
        });
    fetch("api/alkatresz/kategoria")
        .then(r => r.json())
        .then(adatok => {
            let body2 = document.getElementById("tb_adatok2");
            body2.innerHTML = "";
            adatok.forEach(elem => {
                let sor = document.createElement("tr");
                sor.innerHTML = `
                    <td>${elem.kategoriaId}</td>
                    <td>${elem.nev}</td>
                `;
                body2.appendChild(sor);
            });
        });
};
function hozzaad() {
    fetch("api/alkatresz", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            cikkszam: document.getElementById("txtCikkszam").value,
            nev: document.getElementById("txtNev").value,
            gyarto: document.getElementById("txtGyarto").value,
            ar: parseInt(document.getElementById("txtAr").value),
            kategoriaFk: parseInt(document.getElementById("txtKat").value)
        })
    }).then(x => {
        if (x.ok) {
            alert("Sikeres hozzáadás!");
            betoltes();
        }
        else {
            alert("Sikertelen hozzáadás!")
        }
    });
};
       
function torles() {
    fetch(`api/alkatresz/${document.getElementById("txtDeleteId").value}`, {
        method: "DELETE"
    })
        .then(x => {
            if (x.ok) {
                alert("Sikeres törlés!");
                betoltes();
            }
            else {
                alert("Sikertelen törlés!");
            }
        });
};
function kulsoApik() {
    fetch("https://open.er-api.com/v6/latest/EUR").then(r => r.json()).then(adatok => {
        document.getElementById("kulsoApi1").innerHTML = `1 EUR = ${adatok.rates.HUF} HUF`;
    });
    fetch("https://api.open-meteo.com/v1/forecast?latitude=47.4979&longitude=19.0402&current_weather=true").then(r => r.json()).then(adatok => {
        document.getElementById("kulsoApi2").innerHTML = `Hőmérséklet: ${adatok.current_weather.temperature} °C`;
    });
}
document.getElementById("addButton").addEventListener("click", hozzaad);
document.getElementById("delButton").addEventListener("click", torles);
kulsoApik();
betoltes();