const API_URL = "https://localhost:7058";


async function generarLectura() {
    const parcela =
        document.getElementById(
            "parcelaIndividual").value;

    const tipo =
        document.getElementById(
            "tipoIndividual").value;

    const escenario =
        document.getElementById(
            "escenarioIndividual").value;

    let url =
        `${API_URL}/api/generador/lectura`;

    const parametros = [];

    if (parcela) {
        parametros.push(
            `parcelaId=${encodeURIComponent(parcela)}`
        );
    }

    if (tipo) {
        parametros.push(
            `tipoMedicion=${encodeURIComponent(tipo)}`
        );
    }

    parametros.push(
        `escenario=${encodeURIComponent(escenario)}`
    );

    url += "?" + parametros.join("&");


    try {
        const inicio =
            performance.now();

        const response =
            await fetch(url);

        if (!response.ok) {
            throw new Error(
                `HTTP ${response.status}`
            );
        }

        const data =
            await response.json();

        const fin =
            performance.now();

        const tiempo =
            (fin - inicio) / 1000;

        data.tiempoWeb =
            tiempo.toFixed(3);

        document.getElementById(
            "resultado"
        ).textContent =
            JSON.stringify(
                data,
                null,
                2);
    }
    catch (error) {
        document.getElementById(
            "resultado"
        ).textContent =
            "Error conectando con el API: "
            + error;
    }
}


async function generarLote() {
    const cantidad =
        document.getElementById(
            "cantidad").value;

    const parcela =
        document.getElementById(
            "parcelaLote").value;

    const tipo =
        document.getElementById(
            "tipoLote").value;

    const escenario =
        document.getElementById(
            "escenarioLote").value;


    let url =
        `${API_URL}/api/generador/lote`
        + `?cantidad=${cantidad}`
        + `&escenario=${encodeURIComponent(escenario)}`;


    if (parcela) {
        url +=
            `&parcelaId=${encodeURIComponent(parcela)}`;
    }


    if (tipo) {
        url +=
            `&tipoMedicion=${encodeURIComponent(tipo)}`;
    }


    const resultado =
        document.getElementById(
            "resultado");

    resultado.textContent =
        "Generando " +
        cantidad +
        " lecturas...";


    try {
        const inicio =
            performance.now();

        const response =
            await fetch(url);

        if (!response.ok) {
            const error =
                await response.json();

            throw new Error(
                error.error ||
                `HTTP ${response.status}`
            );
        }

        const data =
            await response.json();

        const fin =
            performance.now();

        const tiempoWeb =
            (fin - inicio) / 1000;


        resultado.textContent =
            `RESULTADO DEL LOTE\n\n` +

            `Lecturas generadas: ${data.cantidadGenerada
            }\n` +

            `Anomalías: ${data.anomalias
            }\n` +

            `Lecturas normales: ${data.lecturasNormales
            }\n\n` +

            `Tiempo API: ${data.tiempoSegundos
            } segundos\n` +

            `Throughput API: ${data.lecturasPorSegundo
            } lecturas/segundo\n\n` +

            `Tiempo total Web: ${tiempoWeb.toFixed(3)
            } segundos`;
    }
    catch (error) {
        resultado.textContent =
            "Error generando lote: "
            + error;
    }
}