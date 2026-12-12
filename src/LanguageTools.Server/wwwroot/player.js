(() => {
    const video = document.getElementById('reel-video');
    const error = document.getElementById('player-error');
    const showError = message => {
        error.textContent = message;
        error.hidden = false;
    };
    const query = new URLSearchParams(window.location.search);
    const id = query.get('v');
    if (!/^[a-f0-9]{32}$/.test(id || '')) {
        showError('This reel link is invalid.');
        return;
    }
    try {
        const source = document.createElement('source');
        source.src = `./public/${id}.mp4`;
        source.type = 'video/mp4';
        source.addEventListener('error', () => showError('The video could not be loaded. It may no longer be available.'));
        const track = document.createElement('track');
        track.src = `./public/${id}.translated.vtt`;
        track.kind = 'subtitles';
        track.srclang = 'und';
        track.label = query.get('label') || 'Translated';
        track.default = true;
        track.addEventListener('error', () => showError('Subtitles could not be loaded. Please try again later.'));
        video.append(source, track);
        video.hidden = false;
        video.load();
    } catch {
        showError('The player could not be initialized.');
    }
})();
