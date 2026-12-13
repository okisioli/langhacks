(() => {
    const dialog = document.getElementById('reel-overlay');
    const form = document.getElementById('reel-form');
    const urlInput = document.getElementById('reel-url');
    const languageInput = document.getElementById('reel-language');
    const languageToggle = document.getElementById('reel-language-toggle');
    const languageFlag = document.getElementById('reel-language-flag');
    const languageList = document.getElementById('reel-languages');
    const progress = document.getElementById('reel-progress');
    const progressMessage = document.getElementById('reel-progress-message');
    const error = document.getElementById('reel-error');
    const result = document.getElementById('reel-result');
    const player = document.getElementById('reel-player');
    const pendingJobKey = 'langhacks.reel-status-url';
    let busy = false;
    let activeIndex = -1;
    let filteredLanguages = [];

    // Local SVG flags: no font-dependent emoji or third-party image requests.
    const horizontal = (...colors) => colors.map((color, index) =>
        `<rect y="${index * 16 / colors.length}" width="24" height="${16 / colors.length}" fill="${color}"/>`).join('');
    const vertical = (...colors) => colors.map((color, index) =>
        `<rect x="${index * 24 / colors.length}" width="${24 / colors.length}" height="16" fill="${color}"/>`).join('');
    const cross = (background, color) => horizontal(background)
        + `<path d="M8 0v16M0 8h24" stroke="${color}" stroke-width="4"/>`;
    const flags = {
        en: horizontal('#012169') + '<path d="m0 0 24 16M24 0 0 16" stroke="white" stroke-width="3"/><path d="m0 0 24 16M24 0 0 16" stroke="#c8102e"/><path d="M12 0v16M0 8h24" stroke="white" stroke-width="5"/><path d="M12 0v16M0 8h24" stroke="#c8102e" stroke-width="3"/>',
        uk: horizontal('#0057b7', '#ffdd00'),
        cs: horizontal('white', '#d7141a') + '<path d="M0 0 12 8 0 16Z" fill="#11457e"/>',
        fr: vertical('#002395', 'white', '#ed2939'),
        de: horizontal('#000', '#d00', '#ffce00'),
        es: horizontal('#aa151b') + '<rect y="4" width="24" height="8" fill="#f1bf00"/>',
        it: vertical('#009246', 'white', '#ce2b37'),
        nl: horizontal('#ae1c28', 'white', '#21468b'),
        pl: horizontal('white', '#dc143c'),
        ru: horizontal('white', '#0039a6', '#d52b1e'),
        hu: horizontal('#ce2939', 'white', '#477050'),
        ro: vertical('#002b7f', '#fcd116', '#ce1126'),
        bg: horizontal('white', '#00966e', '#d62612'),
        et: horizontal('#4891d9', '#000', 'white'),
        lv: horizontal('#9e1b34') + '<rect y="6.4" width="24" height="3.2" fill="white"/>',
        lt: horizontal('#fdb913', '#006a44', '#c1272d'),
        id: horizontal('#ff0000', 'white'),
        ga: vertical('#169b62', 'white', '#ff883e'),
        ja: horizontal('white') + '<circle cx="12" cy="8" r="4.5" fill="#bc002d"/>',
        bn: horizontal('#006a4e') + '<circle cx="11" cy="8" r="4.5" fill="#f42a41"/>',
        vi: horizontal('#da251d') + '<path d="m12 3 1.2 3.7h4l-3.2 2.4 1.2 3.8-3.2-2.3-3.2 2.3L10 9.1 6.8 6.7h4Z" fill="#ff0"/>',
        zh: horizontal('#de2910') + '<path d="m5 2 .8 2.5h2.6L6.3 6l.8 2.5L5 7 2.9 8.5 3.7 6 1.6 4.5h2.6Z" fill="#ffde00"/><g fill="#ffde00"><circle cx="10" cy="2" r=".7"/><circle cx="12" cy="4" r=".7"/><circle cx="12" cy="7" r=".7"/><circle cx="10" cy="9" r=".7"/></g>',
        da: cross('#c8102e', 'white'),
        sv: cross('#006aa7', '#fecc00'),
        fi: cross('white', '#003580'),
        is: cross('#02529c', 'white') + '<path d="M8 0v16M0 8h24" stroke="#dc1e35" stroke-width="2"/>',
        no: cross('#ba0c2f', 'white') + '<path d="M8 0v16M0 8h24" stroke="#00205b" stroke-width="2"/>',
        th: horizontal('#a51931', 'white', '#2d2a4a', '#2d2a4a', 'white', '#a51931'),
        he: horizontal('white') + '<path d="M0 2h24M0 14h24" stroke="#0038b8" stroke-width="2"/><path d="m12 4 3.5 6h-7Zm0 8-3.5-6h7Z" fill="none" stroke="#0038b8" stroke-width=".7"/>'
    };
    const globe = '<circle cx="12" cy="8" r="7" fill="none" stroke="currentColor"/><ellipse cx="12" cy="8" rx="3" ry="7" fill="none" stroke="currentColor"/><path d="M5 8h14M6 4h12M6 12h12" stroke="currentColor"/>';
    const flagSvg = code => `<svg class="reel-flag" viewBox="0 0 24 16" aria-hidden="true">${flags[code] || globe}</svg>`;

    // ISO 639-1 names are suggestions, not a claim of guaranteed model coverage.
    const codes = 'aa ab ae af ak am an ar as av ay az ba be bg bh bi bm bn bo br bs ca ce ch co cr cs cu cv cy da de dv dz ee el en eo es et eu fa ff fi fj fo fr fy ga gd gl gn gu gv ha he hi ho hr ht hu hy hz ia id ie ig ii ik io is it iu ja jv ka kg ki kj kk kl km kn ko kr ks ku kv kw ky la lb lg li ln lo lt lu lv mg mh mi mk ml mn mr ms mt my na nb nd ne ng nl nn no nr nv ny oc oj om or os pa pi pl ps pt qu rm rn ro ru rw sa sc sd se sg si sk sl sm sn so sq sr ss st su sv sw ta te tg th ti tk tl tn to tr ts tt tw ty ug uk ur uz ve vi vo wa wo xh yi yo za zh zu'.split(' ');
    const names = new Intl.DisplayNames(['en'], { type: 'language' });
    const languages = codes.map(code => ({ code, name: names.of(code) }))
        .sort((left, right) => left.name.localeCompare(right.name, 'en'));

    function updateFlag() {
        const language = languages.find(item => item.name.toLowerCase() === languageInput.value.trim().toLowerCase());
        languageFlag.innerHTML = flagSvg(language?.code);
    }

    function closeLanguages() {
        languageList.hidden = true;
        languageInput.setAttribute('aria-expanded', 'false');
        languageInput.removeAttribute('aria-activedescendant');
        activeIndex = -1;
    }

    function selectLanguage(index) {
        const language = filteredLanguages[index];
        if (!language) return;
        languageInput.value = language.name;
        updateFlag();
        closeLanguages();
        languageInput.focus();
    }

    function showLanguages(filter = '') {
        filteredLanguages = languages.filter(language => language.name.toLowerCase().includes(filter.toLowerCase()));
        languageList.replaceChildren();
        activeIndex = -1;
        languageInput.removeAttribute('aria-activedescendant');
        filteredLanguages.forEach((language, index) => {
            const option = document.createElement('li');
            option.id = `reel-language-${index}`;
            option.setAttribute('role', 'option');
            option.setAttribute('aria-selected', 'false');
            option.innerHTML = flagSvg(language.code);
            option.append(document.createTextNode(language.name));
            option.addEventListener('pointerdown', event => event.preventDefault());
            option.addEventListener('click', () => selectLanguage(index));
            languageList.append(option);
        });
        if (!filteredLanguages.length) {
            const hint = document.createElement('li');
            hint.className = 'reel-language-empty';
            hint.textContent = 'Use your typed language name';
            languageList.append(hint);
        }
        languageList.hidden = false;
        languageInput.setAttribute('aria-expanded', 'true');
    }

    languageInput.addEventListener('focus', () => {
        languageInput.select();
        showLanguages();
    });
    languageInput.addEventListener('input', () => {
        updateFlag();
        showLanguages(languageInput.value.trim());
    });
    languageInput.addEventListener('blur', closeLanguages);
    languageToggle.addEventListener('pointerdown', event => event.preventDefault());
    languageToggle.addEventListener('click', () => {
        if (languageList.hidden) {
            languageInput.focus();
            showLanguages();
        } else closeLanguages();
    });
    languageInput.addEventListener('keydown', event => {
        if (event.key === 'Escape' && !languageList.hidden) {
            event.preventDefault();
            event.stopPropagation();
            closeLanguages();
        } else if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
            event.preventDefault();
            if (languageList.hidden) showLanguages();
            if (!filteredLanguages.length) return;
            activeIndex = (activeIndex + (event.key === 'ArrowDown' ? 1 : -1) + filteredLanguages.length) % filteredLanguages.length;
            Array.from(languageList.children).forEach((option, index) => option.setAttribute('aria-selected', String(index === activeIndex)));
            const active = languageList.children[activeIndex];
            languageInput.setAttribute('aria-activedescendant', active.id);
            active.scrollIntoView({ block: 'nearest' });
        } else if (event.key === 'Enter' && !languageList.hidden && activeIndex >= 0) {
            event.preventDefault();
            selectLanguage(activeIndex);
        }
    });

    document.getElementById('translate-reel').addEventListener('click', () => dialog.showModal());
    dialog.querySelector('.reel-close').addEventListener('click', () => dialog.close());
    dialog.addEventListener('close', () => {
        closeLanguages();
        // Unload a playing video when dismissed; retain its URL for reopening.
        if (!result.hidden) player.removeAttribute('src');
    });
    document.getElementById('translate-reel').addEventListener('click', () => {
        if (!result.hidden && player.dataset.url) player.src = player.dataset.url;
    });
    document.getElementById('reel-another').addEventListener('click', () => {
        player.removeAttribute('src');
        delete player.dataset.url;
        result.hidden = true;
        error.hidden = true;
        form.hidden = false;
        urlInput.value = '';
        urlInput.focus();
    });

    function savePendingJob(statusUrl) {
        try {
            if (statusUrl) sessionStorage.setItem(pendingJobKey, statusUrl);
            else sessionStorage.removeItem(pendingJobKey);
        } catch {
            // Progress still works if browser storage is disabled.
        }
    }

    async function readResponse(response) {
        const data = response.headers.get('content-type')?.includes('application/json')
            ? await response.json() : null;
        if (!response.ok || !data) {
            throw new Error(data?.error || 'The server could not complete this request. Please try again.');
        }
        return data;
    }

    async function waitForResult(statusUrl) {
        while (true) {
            let response;
            try {
                response = await fetch(statusUrl, { headers: { Accept: 'application/json' } });
            } catch (exception) {
                if (!(exception instanceof TypeError)) throw exception;
            }

            if (!response || response.status >= 500) {
                progressMessage.textContent = 'Reconnecting to reel processing…';
            } else {
                const status = await readResponse(response);
                if (status.error) throw new Error(status.error);
                if (status.result?.playerUrl) return status.result;
                if (status.message && progressMessage.textContent !== status.message)
                    progressMessage.textContent = status.message;
            }

            await new Promise(resolve => setTimeout(resolve, 2000));
        }
    }

    async function trackJob(statusUrl) {
        busy = true;
        closeLanguages();
        error.hidden = true;
        result.hidden = true;
        form.hidden = true;
        progress.hidden = false;
        progressMessage.textContent = statusUrl ? 'Checking reel progress' : 'Submitting reel';
        try {
            if (!statusUrl) {
                const response = await fetch('/api/reels/jobs', {
                    method: 'POST',
                    body: JSON.stringify({ url: urlInput.value, language: languageInput.value }),
                    headers: { Accept: 'application/json', 'Content-Type': 'application/json' }
                });
                ({ statusUrl } = await readResponse(response));
                savePendingJob(statusUrl);
            }
            const data = await waitForResult(statusUrl);
            player.dataset.url = data.playerUrl;
            if (dialog.open) player.src = data.playerUrl;
            result.hidden = false;
            if (dialog.open) document.getElementById('reel-another').focus();
        } catch (exception) {
            form.hidden = false;
            error.textContent = exception instanceof TypeError
                ? 'The connection was interrupted. Check your connection and try again.'
                : exception.message;
            error.hidden = false;
            if (dialog.open) urlInput.focus();
        } finally {
            savePendingJob(null);
            busy = false;
            progress.hidden = true;
        }
    }

    form.addEventListener('submit', event => {
        event.preventDefault();
        if (!busy && form.reportValidity()) void trackJob();
    });

    updateFlag();
    let pendingStatusUrl;
    try {
        pendingStatusUrl = sessionStorage.getItem(pendingJobKey);
    } catch {
        // A stored job is optional.
    }
    if (pendingStatusUrl) {
        dialog.showModal();
        void trackJob(pendingStatusUrl);
    }
})();
