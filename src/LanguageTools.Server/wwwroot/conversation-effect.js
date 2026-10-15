(() => {
    const messages = [
        { "from-user": true, type: "text", text: "/to ua" },
        { "from-user": false, type: "emoji", text: "👍" },
        { "from-user": true, type: "text", text: "how much for the pepperoni pizza?" },
        { "from-user": false, type: "text", text: "Скільки коштує піца пепероні?" },
        { "from-user": true, type: "text", text: "/speak" },
        { "from-user": false, type: "voice" },
        { "from-user": true, type: "text", text: "/alt" },
        {
            "from-user": false,
            type: "text",
            text: [
                "1. Скільки коштує піца пепероні?",
                "2. Яка ціна піци пепероні?",
                "3. Скільки треба заплатити за піцу пепероні?",
                "4. Скільки з мене за піцу пепероні?",
                "5. У скільки обійдеться піца пепероні?"
            ].join("\n")
        },
        { "from-user": true, type: "text", text: "/speak" },
        { "from-user": false, type: "voice" },
        { "from-user": true, type: "voice" },
        { "from-user": false, type: "text", text: "Коли закривається метро?" }
    ];

    const stage = document.querySelector(".conversation-stage");
    if (!stage || messages.length === 0) return;

    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
    const sideBySide = window.matchMedia("(min-width: 64rem)");
    const messageDelay = 2000;
    let nextMessage = 0;
    let nextVoice = 0;
    let timer;

    function getMaxMessages() {
        return sideBySide.matches ? 6 : 4;
    }

    function positionMessages() {
        let offset = 0;
        Array.from(stage.children).reverse().forEach((message) => {
            message.style.setProperty("--message-offset", `${-offset}px`);
            offset += message.offsetHeight + 12;
        });
    }

    function createMessage(message) {
        const bubble = document.createElement("div");
        const sender = message["from-user"] ? "user" : "telegram";
        bubble.className = `conversation-message conversation-message--${sender}`;

        if (message.type === "voice") {
            const barCounts = [14, 26, 20, 30];
            const barHeights = [4, 12, 20, 6, 12, 22, 10, 16, 6, 22, 14, 8, 4, 16, 24, 8, 14, 4, 20, 8, 12, 4, 8, 2];
            const barCount = barCounts[nextVoice++ % barCounts.length];
            const width = 43 + (barCount - 1) * 5;
            const waveform = Array.from({ length: barCount }, (_, index) => {
                const height = barHeights[index % barHeights.length];
                return `M${39 + index * 5} ${14 - height / 2}v${height}`;
            }).join("");
            bubble.style.setProperty("--voice-width", `${width / 16}rem`);

            // Decorative SVG: this previews a voice message without playing audio.
            bubble.innerHTML = `<svg class="conversation-voice" viewBox="0 0 ${width} 28" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
                <circle cx="14" cy="14" r="14" fill="currentColor" fill-opacity="0.2" />
                <path d="M11 8.5 20 14l-9 5.5Z" fill="currentColor" />
                <path d="${waveform}" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" />
            </svg>`;
        } else if (message.type === "emoji") {
            bubble.classList.add("conversation-message--emoji");
            const emoji = document.createElement("span");
            emoji.className = "conversation-emoji";
            emoji.textContent = message.text;
            bubble.append(emoji);
        } else {
            const command = message.text.match(/^\/[a-z0-9_]+(?:@[a-z0-9_]+)?(?=\s|$)/i);
            if (command) {
                const commandText = document.createElement("span");
                commandText.className = "conversation-command";
                commandText.textContent = command[0];
                bubble.append(commandText, document.createTextNode(message.text.slice(command[0].length)));
            } else {
                bubble.textContent = message.text;
            }
        }

        return bubble;
    }

    function appendNextMessage() {
        const bubble = createMessage(messages[nextMessage]);
        bubble.classList.add("is-entering");
        stage.append(bubble);
        nextMessage = (nextMessage + 1) % messages.length;
        bubble.style.setProperty("--message-travel", `${bubble.offsetHeight + 12}px`);
        positionMessages();

        // Commit the transparent starting state before triggering the transition.
        void bubble.offsetHeight;
        bubble.classList.remove("is-entering");
        timer = window.setTimeout(queueMessage, messageDelay);
    }

    function queueMessage() {
        const activeMessages = Array.from(stage.children)
            .filter((message) => !message.classList.contains("is-leaving"));

        if (activeMessages.length >= getMaxMessages()) {
            const oldest = activeMessages[0];
            const removeMessage = (event) => {
                if (event.propertyName !== "opacity") return;
                oldest.removeEventListener("transitionend", removeMessage);
                oldest.remove();
            };

            oldest.addEventListener("transitionend", removeMessage);
            oldest.classList.add("is-leaving");
        }

        // The departing bubble stays only for the overlap with its replacement.
        appendNextMessage();
    }

    function startConversation() {
        window.clearTimeout(timer);
        stage.replaceChildren();
        nextMessage = 0;
        nextVoice = 0;

        if (reducedMotion.matches) {
            for (let index = 0; index < getMaxMessages(); index++) {
                stage.append(createMessage(messages[index % messages.length]));
            }
            positionMessages();
            return;
        }

        appendNextMessage();
    }

    new ResizeObserver(positionMessages).observe(stage);
    reducedMotion.addEventListener("change", startConversation);
    sideBySide.addEventListener("change", startConversation);
    startConversation();
})();
