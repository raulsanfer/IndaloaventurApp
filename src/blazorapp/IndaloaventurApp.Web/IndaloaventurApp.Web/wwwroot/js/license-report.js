window.indaloLicenseReport = {
    download: function (bytes) {
        const url = URL.createObjectURL(new Blob([bytes], { type: "application/pdf" }));
        let anchor;
        let started = false;
        try {
            anchor = document.createElement("a");
            anchor.href = url;
            anchor.download = "solicitudes-licencias-federativas.pdf";
            document.body.appendChild(anchor);
            anchor.click();
            started = true;
        } finally {
            anchor?.remove();
            if (started) setTimeout(() => URL.revokeObjectURL(url), 1000);
            else URL.revokeObjectURL(url);
        }
    }
};
