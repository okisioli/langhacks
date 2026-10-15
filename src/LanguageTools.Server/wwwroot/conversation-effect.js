(() => {
    const messages = [
        { "from-user": true, type: "text", text: "/to en" },
        { "from-user": false, type: "emoji", text: "👍" },
        { "from-user": true, type: "text", text: "ako sa máš" },
        { "from-user": false, type: "text", text: "how are you" },
        { "from-user": true, type: "text", text: "speak" },
        { "from-user": false, type: "voice" }
    ];

    const stage = document.querySelector(".conversation-stage");
    if (!stage || messages.length === 0) return;

    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
    const maxMessages = 4;
    const messageDelay = 2000;
    let nextMessage = 0;
    let timer;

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
            // Decorative SVG: this previews a voice message without playing audio.
            bubble.innerHTML = `<svg class="conversation-voice" viewBox="0 0 168 28" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
                <circle cx="14" cy="14" r="14" fill="currentColor" fill-opacity="0.2" />
                <path d="M11 8.5 20 14l-9 5.5Z" fill="currentColor" />
                <path d="M39 12v4m5-8v12m5-16v20m5-13v6m5-9v12m5-17v22m5-16v10m5-13v16m5-11v6m5-14v22m5-18v14m5-11v8m5-6v4m5-10v16m5-20v24m5-16v8m5-11v14m5-9v4m5-12v20m5-14v8m5-10v12m5-8v4m5-6v8m5-5v2" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" />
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

        if (activeMessages.length === maxMessages) {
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

        if (reducedMotion.matches) {
            messages.slice(-maxMessages).forEach((message) => stage.append(createMessage(message)));
            positionMessages();
            return;
        }

        appendNextMessage();
    }

    new ResizeObserver(positionMessages).observe(stage);
    reducedMotion.addEventListener("change", startConversation);
    startConversation();
})();
