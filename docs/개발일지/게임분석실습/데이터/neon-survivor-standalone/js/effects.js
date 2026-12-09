window.Game = window.Game || {};

(function (Game) {
  const chkShake = document.getElementById('chk-shake');
  const chkSfx = document.getElementById('chk-sfx');

  Game.addShake = function (intensity, frames = 8) {
    if (!chkShake || !chkShake.checked) return;
    Game.state.shakeIntensity = Math.max(Game.state.shakeIntensity, intensity);
    Game.state.shakeTime = Math.max(Game.state.shakeTime, frames);
  };

  Game.spawnParticles = function (x, y, color, count = 8) {
    if (!chkSfx || !chkSfx.checked) return;
    for (let i = 0; i < count; i++) {
      const angle = Math.random() * Math.PI * 2;
      const spd = 1.5 + Math.random() * 4;
      Game.entities.particles.push({
        x,
        y,
        vx: Math.cos(angle) * spd,
        vy: Math.sin(angle) * spd,
        life: 20 + Math.random() * 15,
        maxLife: 35,
        color,
        size: 2 + Math.random() * 2.5
      });
    }
  };

  Game.addFloatingText = function (x, y, text, color = '#fff') {
    Game.entities.floatingTexts.push({ x, y, text, color, life: 36 });
  };

  Game.updateEffects = function () {
    if (Game.state.bannerTimer > 0) Game.state.bannerTimer--;
    if (Game.state.shakeTime > 0) Game.state.shakeTime--;

    const particles = Game.entities.particles;
    for (let i = particles.length - 1; i >= 0; i--) {
      const p = particles[i];
      p.x += p.vx;
      p.y += p.vy;
      p.vx *= 0.94;
      p.vy *= 0.94;
      p.life--;
      if (p.life <= 0) particles.splice(i, 1);
    }

    const floatingTexts = Game.entities.floatingTexts;
    for (let i = floatingTexts.length - 1; i >= 0; i--) {
      const ft = floatingTexts[i];
      ft.y -= 0.9;
      ft.life--;
      if (ft.life <= 0) floatingTexts.splice(i, 1);
    }
  };
})(window.Game);
