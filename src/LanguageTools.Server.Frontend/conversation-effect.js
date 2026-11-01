(() => {
    const messages = [
        { id: 0, "from-user": true, type: "text", text: "/to ua", file: "" },
        { id: 1, "from-user": false, type: "emoji", text: "👍", file: "" },
        { id: 2, "from-user": true, type: "text", text: "how much for the pepperoni pizza?", file: "" },
        { id: 3, "from-user": false, type: "text", text: "Скільки коштує піца пепероні?", file: "" },
        { id: 4, "from-user": true, type: "text", text: "/speak", file: "" },
        { id: 5, "from-user": false, type: "voice", duration: 2.6, file: "./voice1.mp4" },
        { id: 6, "from-user": true, type: "text", text: "/alt", file: "" },
        {
            id: 7,
            "from-user": false,
            type: "text",
            file: "",
            text: [
                "- Скільки коштує піца пепероні?",
                "- Яка ціна піци пепероні?",
                "- Скільки треба заплатити за піцу пепероні?",
                "- Скільки з мене за піцу пепероні?",
                "- У скільки обійдеться піца пепероні?"
            ].join("\n")
        },
        { id: 8, "from-user": true, type: "text", text: "/speak", file: "" },
        { id: 9, "from-user": false, type: "voice", size: "long", duration: 15, file: "./voice2.mp4" },
        { id: 10, "from-user": true, type: "voice", duration: 2.15, file: "./voice3.mp4" },
        { id: 11, "from-user": false, type: "text", text: "Коли закривається метро?", file: "" }
    ];

    const stage = document.querySelector(".conversation-stage");
    if (!stage || messages.length === 0) return;

    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
    const sideBySide = window.matchMedia("(min-width: 64rem)");
    const messageDelay = 2000;
    const maxRetainedMessages = 50;
    const voiceFiles = new Map(messages.filter((message) => message.type === "voice")
        .map((message, index) => [message.id, `./voice${index + 1}.mp4`]));
    const pageStartTime = Date.now();
    const timestamps = new Map();
    let nextMessage = 0;
    let activeAudio;
    let timer;
    let mobileTrack;
    let mobileOffset = 0;
    let mobileTargetOffset = 0;
    let mobileStageHeight = 0;
    let mobileSpeed = 300;
    let mobileFadeDuration = 450;
    let mobileFadeDistance = 135;
    let animationFrame;
    let previousFrameTime;

    function randomSeconds(min, max) {
        return min + Math.floor(Math.random() * (max - min + 1));
    }

    function getTimestamp(index) {
        if (!timestamps.has(index)) {
            const message = messages[index % messages.length];
            const previous = messages[(index - 1 + messages.length) % messages.length];
            let seconds = message.type === "voice"
                ? (message["from-user"] ? message.duration : randomSeconds(10, 30))
                : randomSeconds(1, 3);
            // The user listens to a bot voice message before composing or recording a reply.
            if (message["from-user"] && previous.type === "voice" && !previous["from-user"]) {
                seconds += previous.duration;
            }
            timestamps.set(index, index === 0 ? pageStartTime : timestamps.get(index - 1) + seconds * 1000);
            if (timestamps.size > maxRetainedMessages) timestamps.delete(timestamps.keys().next().value);
        }
        return new Date(timestamps.get(index));
    }

    function formatDuration(seconds) {
        const wholeSeconds = Math.max(0, Math.floor(seconds));
        return `${Math.floor(wholeSeconds / 60).toString().padStart(2, "0")}:${(wholeSeconds % 60).toString().padStart(2, "0")}`;
    }

    function createVoice(message, bubble) {
        bubble.classList.add("conversation-message--voice");
        if (message.size === "long") bubble.classList.add("conversation-message--voice-long");
        const barHeights = [4, 12, 18, 6, 12, 20, 10, 16, 6, 20, 14, 8, 4, 16, 18, 8, 14, 4, 20, 8, 12, 4, 8, 2];
        const width = barHeights.length * 5;
        const waveformId = `conversation-waveform-${message.id}-${nextMessage}`;
        const waveform = barHeights.map((_, index) => {
            const height = barHeights[(index + message.id) % barHeights.length];
            return `M${2.5 + index * 5} ${11 - height / 2}v${height}`;
        }).join("");

        bubble.innerHTML = `<button class="conversation-play" type="button" aria-label="Play voice message" aria-pressed="false">
                <svg viewBox="0 0 24 24" aria-hidden="true">
                    <path class="conversation-play-icon" d="M8 5 19 12 8 19Z" fill="currentColor" />
                    <path class="conversation-pause-icon" d="M7 5h4v14H7zM14 5h4v14h-4z" fill="currentColor" />
                </svg>
            </button>
            <div class="conversation-voice-details">
                <div class="conversation-waveform" aria-hidden="true">
                    <svg xmlns="http://www.w3.org/2000/svg">
                        <defs>
                            <pattern id="${waveformId}" width="${width}" height="100%" patternUnits="userSpaceOnUse"
                                viewBox="0 0 ${width} 22" preserveAspectRatio="none">
                                <path d="${waveform}" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" vector-effect="non-scaling-stroke" />
                            </pattern>
                        </defs>
                        <rect width="100%" height="100%" fill="url(#${waveformId})" />
                    </svg>
                    <svg class="conversation-waveform-progress" xmlns="http://www.w3.org/2000/svg">
                        <rect width="100%" height="100%" fill="url(#${waveformId})" />
                    </svg>
                </div>
                <span class="conversation-voice-duration">${formatDuration(message.duration)}</span>
            </div>`;

        const audio = document.createElement("audio");
        audio.preload = "none";
        audio.src = message.file || voiceFiles.get(message.id);
        bubble.append(audio);
        const button = bubble.querySelector(".conversation-play");
        const updatePlayback = () => {
            const playing = !audio.paused && !audio.ended;
            bubble.classList.toggle("is-playing", playing);
            bubble.classList.toggle("has-playback", playing || audio.currentTime > 0);
            button.setAttribute("aria-label", playing ? "Pause voice message" : "Play voice message");
            button.setAttribute("aria-pressed", String(playing));
        };
        const updateProgress = () => {
            const duration = Number.isFinite(audio.duration) && audio.duration > 0 ? audio.duration : message.duration;
            bubble.style.setProperty("--voice-progress", `${Math.min(100, audio.currentTime / duration * 100)}%`);
        };
        button.addEventListener("click", async () => {
            if (!audio.paused) {
                audio.pause();
                return;
            }
            if (activeAudio && activeAudio !== audio) activeAudio.pause();
            activeAudio = audio;
            button.removeAttribute("title");
            try {
                if (audio.error) audio.load();
                if (audio.ended) audio.currentTime = 0;
                await audio.play();
            } catch {
                button.title = "Audio unavailable. Try again once the voice file is added.";
                updatePlayback();
            }
        });
        audio.addEventListener("play", updatePlayback);
        audio.addEventListener("pause", updatePlayback);
        audio.addEventListener("ended", updatePlayback);
        audio.addEventListener("timeupdate", updateProgress);
        audio.addEventListener("loadedmetadata", updateProgress);
        audio.addEventListener("error", () => {
            audio.pause();
            button.title = "Audio unavailable. Try again once the voice file is added.";
            updatePlayback();
        });
    }

    function getMaxMessages() {
        return sideBySide.matches ? 8 : 4;
    }

    function positionMessages() {
        if (mobileTrack) {
            const styles = getComputedStyle(stage);
            mobileOffset += stage.clientHeight - mobileStageHeight;
            mobileStageHeight = stage.clientHeight;
            mobileSpeed = parseFloat(styles.getPropertyValue("--mobile-conversation-speed")) || 300;
            const fadeDuration = styles.getPropertyValue("--conversation-duration").trim();
            mobileFadeDuration = parseFloat(fadeDuration) * (fadeDuration.endsWith("ms") ? 1 : 1000);
            mobileFadeDistance = mobileSpeed * mobileFadeDuration / 1000;
            mobileTargetOffset = mobileStageHeight - parseFloat(styles.paddingBottom) - mobileTrack.offsetHeight;
            if (mobileTrack.children.length && (reducedMotion.matches || animationFrame === undefined)) {
                mobileOffset = mobileTargetOffset;
            }
            mobileTrack.style.transform = `translateY(${mobileOffset}px)`;
            return;
        }

        const horizontal = sideBySide.matches;
        const bubbles = Array.from(stage.children);
        if (horizontal) bubbles.reverse();

        let offset = 0;
        if (!horizontal) {
            const contentHeight = Math.max(0, bubbles
                .filter((message) => !message.classList.contains("is-leaving"))
                .reduce((height, message) => height + message.offsetHeight + 12, 0) - 12);
            const stageStyle = getComputedStyle(stage);
            // Anchor the newest message above the bottom fade while older messages slide behind the hero.
            const bottomClearance = parseFloat(stageStyle.paddingBottom);
            offset = stage.clientHeight - bottomClearance - contentHeight;
        }

        bubbles.forEach((message) => {
            const height = message.offsetHeight + 12;
            if (message.classList.contains("is-leaving")) {
                const exitOffset = horizontal ? -stage.clientHeight : -height;
                message.style.setProperty("--message-offset", `${exitOffset}px`);
                return;
            }
            message.style.setProperty("--message-offset", `${horizontal ? -offset : offset}px`);
            offset += height;
        });
    }

    function createMessage(message, timestamp) {
        const bubble = document.createElement("div");
        const sender = message["from-user"] ? "user" : "telegram";
        bubble.className = `conversation-message conversation-message--${sender}`;
        bubble.dataset.messageId = message.id;

        if (message.type === "voice") {
            createVoice(message, bubble);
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

        const time = document.createElement("time");
        time.className = "conversation-timestamp";
        time.dateTime = timestamp.toISOString();
        time.textContent = `${timestamp.getHours().toString().padStart(2, "0")}:${timestamp.getMinutes().toString().padStart(2, "0")}`;
        bubble.append(time);
        return bubble;
    }

    function appendMobileMessage(animate = true) {
        const bubble = createMessage(messages[nextMessage % messages.length], getTimestamp(nextMessage));
        if (animate && !reducedMotion.matches) bubble.classList.add("is-entering");
        mobileTrack.append(bubble);
        nextMessage++;
        document.dispatchEvent(new Event("conversation:message-added"));
        return bubble;
    }

    function purgeMobileMessages() {
        let oldest = mobileTrack.firstElementChild;
        while (oldest && oldest.offsetTop + oldest.offsetHeight + mobileOffset <= 0) {
            if (oldest.classList.contains("is-playing") && mobileTrack.children.length < maxRetainedMessages) break;
            // Compensate for the removed row so every remaining bubble keeps its position.
            const removedHeight = oldest.nextElementSibling?.offsetTop ?? oldest.offsetHeight + 12;
            oldest.querySelector("audio")?.pause();
            oldest.remove();
            mobileOffset += removedHeight;
            mobileTargetOffset += removedHeight;
            oldest = mobileTrack.firstElementChild;
        }
        mobileTrack.style.transform = `translateY(${mobileOffset}px)`;
    }

    function animateMobileArrival(frameTime) {
        const elapsed = previousFrameTime === undefined ? 0 : Math.min(frameTime - previousFrameTime, 50);
        previousFrameTime = frameTime;
        mobileOffset = Math.max(mobileTargetOffset, mobileOffset - mobileSpeed * elapsed / 1000);

        for (const bubble of mobileTrack.children) {
            const top = bubble.offsetTop + mobileOffset;
            const bottom = top + bubble.offsetHeight;
            if (top < stage.clientHeight) bubble.classList.remove("is-entering");
            const leaving = bubble.offsetTop + bubble.offsetHeight + mobileTargetOffset <= 0;
            bubble.classList.toggle("is-leaving", leaving && bottom <= mobileFadeDistance);
        }
        mobileTrack.style.transform = `translateY(${mobileOffset}px)`;
        if (mobileOffset > mobileTargetOffset) {
            animationFrame = window.requestAnimationFrame(animateMobileArrival);
            return;
        }

        animationFrame = undefined;
        purgeMobileMessages();
        timer = window.setTimeout(queueMobileMessage, messageDelay);
    }

    function queueMobileMessage() {
        const bubble = appendMobileMessage();
        const bottomClearance = parseFloat(getComputedStyle(stage).paddingBottom);
        mobileTargetOffset = mobileStageHeight - bottomClearance - mobileTrack.offsetHeight;
        const slideDuration = (mobileOffset - mobileTargetOffset) / mobileSpeed * 1000;
        bubble.style.setProperty("--conversation-duration", `${Math.min(mobileFadeDuration, slideDuration)}ms`);
        previousFrameTime = undefined;
        animationFrame = window.requestAnimationFrame(animateMobileArrival);
    }

    function startMobileConversation() {
        mobileTrack = document.createElement("div");
        mobileTrack.className = "conversation-track";
        stage.append(mobileTrack);
        mobileStageHeight = stage.clientHeight;
        mobileOffset = mobileStageHeight;
        const initialMessageCount = reducedMotion.matches ? getMaxMessages() : 4;
        for (let index = 0; index < initialMessageCount; index++) appendMobileMessage(false);
        positionMessages();
        if (!reducedMotion.matches) timer = window.setTimeout(queueMobileMessage, messageDelay);
    }

    function appendNextMessage() {
        const bubble = createMessage(messages[nextMessage % messages.length], getTimestamp(nextMessage));
        bubble.classList.add("is-entering");
        stage.append(bubble);
        document.dispatchEvent(new Event("conversation:message-added"));
        nextMessage++;
        const entryClearance = sideBySide.matches ? 12 : parseFloat(getComputedStyle(stage).paddingBottom);
        bubble.style.setProperty("--message-travel", `${bubble.offsetHeight + entryClearance}px`);
        positionMessages();

        // Commit the starting position before triggering the slide through the edge mask.
        void bubble.offsetHeight;
        bubble.classList.remove("is-entering");
        timer = window.setTimeout(queueMessage, messageDelay);
    }

    function queueMessage() {
        const activeMessages = Array.from(stage.children)
            .filter((message) => !message.classList.contains("is-leaving"));

        if (activeMessages.length >= getMaxMessages()) {
            // Let an actively playing voice finish while new messages keep arriving.
            const oldest = activeMessages.find((message) => !message.classList.contains("is-playing"));
            const audio = oldest.querySelector("audio");
            if (audio) audio.pause();
            const removeMessage = (event) => {
                if (event.target !== oldest || event.propertyName !== "transform") return;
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
        window.cancelAnimationFrame(animationFrame);
        animationFrame = undefined;
        previousFrameTime = undefined;
        mobileTrack = undefined;
        if (activeAudio) activeAudio.pause();
        stage.replaceChildren();
        nextMessage = 0;

        if (!sideBySide.matches) {
            startMobileConversation();
            return;
        }

        if (reducedMotion.matches) {
            for (let index = 0; index < getMaxMessages(); index++) {
                stage.append(createMessage(messages[index % messages.length], getTimestamp(index)));
                document.dispatchEvent(new Event("conversation:message-added"));
            }
            positionMessages();
            return;
        }

        appendNextMessage();
    }

    new ResizeObserver(() => window.requestAnimationFrame(positionMessages)).observe(stage);
    reducedMotion.addEventListener("change", startConversation);
    sideBySide.addEventListener("change", startConversation);
    startConversation();
})();
