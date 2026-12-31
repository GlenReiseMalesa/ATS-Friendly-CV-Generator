window.cvStudio = (() => {
    let pdfMakeLoading;

    // pdfmake is about 900 KB, so it is only fetched when the first PDF is made.
    function loadPdfMake() {
        pdfMakeLoading ??= new Promise((resolve, reject) => {
            const script = document.createElement('script');
            script.src = 'lib/pdfmake/pdfmake.min.js';
            script.onload = () => {
                const font = name => new URL(`fonts/LiberationSans-${name}.ttf`, document.baseURI).href;
                pdfMake.setFonts({ LiberationSans: { normal: font('Regular'), bold: font('Bold') } });
                resolve();
            };
            script.onerror = () => {
                script.remove();
                pdfMakeLoading = undefined; // allow another try
                reject(new Error('Could not load pdfmake'));
            };
            document.head.append(script);
        });
        return pdfMakeLoading;
    }

    return {
        async downloadPdf(definition, fileName) {
            await loadPdfMake();
            await pdfMake.createPdf(definition).download(fileName);
        },

        downloadText(text, fileName) {
            const url = URL.createObjectURL(new Blob([text], { type: 'application/json' }));
            const link = Object.assign(document.createElement('a'), { href: url, download: fileName });
            link.click();
            setTimeout(() => URL.revokeObjectURL(url), 10000);
        },
    };
})();
