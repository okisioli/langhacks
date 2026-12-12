(() => {
    const video = document.getElementById('reel-video');
    const source = video.querySelector('source');
    const track = video.querySelector('track');
    const error = document.getElementById('player-error');

    const showError = message => {
        error.textContent = message;
        error.hidden = false;
    };
    const showVideoError = () => showError('The video could not be loaded. It may no longer be available.');
    const showSubtitleError = () => showError('Subtitles could not be loaded. Please try again later.');

    source.addEventListener('error', showVideoError);
    video.addEventListener('error', showVideoError);
    track.addEventListener('error', showSubtitleError);

    if (video.error) {
        showVideoError();
    } else if (track.readyState === HTMLTrackElement.ERROR) {
        showSubtitleError();
    }
})();
