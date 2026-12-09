window.Game = window.Game || {};

(function (Game) {
  const chkSfx = document.getElementById('chk-sfx');
  const audioCtx = new (window.AudioContext || window.webkitAudioContext)();

  Game.playTone = function (freq, type = 'sine', duration = 0.08, vol = 0.08) {
    if (!chkSfx || !chkSfx.checked) return;
    if (audioCtx.state === 'suspended') audioCtx.resume();

    const osc = audioCtx.createOscillator();
    const gain = audioCtx.createGain();
    osc.type = type;
    osc.frequency.setValueAtTime(freq, audioCtx.currentTime);
    osc.frequency.exponentialRampToValueAtTime(
      Math.max(40, freq * 0.4),
      audioCtx.currentTime + duration
    );
    gain.gain.setValueAtTime(vol, audioCtx.currentTime);
    gain.gain.exponentialRampToValueAtTime(0.001, audioCtx.currentTime + duration);

    osc.connect(gain);
    gain.connect(audioCtx.destination);
    osc.start();
    osc.stop(audioCtx.currentTime + duration);
  };
})(window.Game);
