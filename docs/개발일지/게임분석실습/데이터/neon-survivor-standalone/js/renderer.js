window.Game = window.Game || {};

(function (Game) {
  const state = Game.state;
  const player = Game.player;
  const entities = Game.entities;
  const chkShake = document.getElementById('chk-shake');

  function drawGrid(ctx, width, height) {
    const gridSize = 48;
    ctx.strokeStyle = 'rgba(0, 243, 255, 0.07)';
    ctx.lineWidth = 1;

    for (let x = 0; x < width; x += gridSize) {
      ctx.beginPath();
      ctx.moveTo(x, 0);
      ctx.lineTo(x, height);
      ctx.stroke();
    }
    for (let y = 0; y < height; y += gridSize) {
      ctx.beginPath();
      ctx.moveTo(0, y);
      ctx.lineTo(width, y);
      ctx.stroke();
    }
  }

  Game.renderScene = function (ctx, width, height) {
    ctx.save();
    ctx.fillStyle = '#070913';
    ctx.fillRect(0, 0, width, height);

    if (state.shakeTime > 0 && chkShake && chkShake.checked) {
      const sx = (Math.random() - 0.5) * state.shakeIntensity * 2;
      const sy = (Math.random() - 0.5) * state.shakeIntensity * 2;
      ctx.translate(sx, sy);
    }

    drawGrid(ctx, width, height);

    // Gems
    for (const g of entities.gems) {
      ctx.save();
      ctx.fillStyle = '#ffd166';
      ctx.shadowColor = '#ffd166';
      ctx.shadowBlur = 10;
      ctx.beginPath();
      ctx.arc(g.x, g.y, g.radius, 0, Math.PI * 2);
      ctx.fill();
      ctx.restore();
    }

    // Bullets
    for (const b of entities.bullets) {
      ctx.save();
      ctx.fillStyle = '#00f3ff';
      ctx.shadowColor = '#00f3ff';
      ctx.shadowBlur = 12;
      ctx.beginPath();
      ctx.arc(b.x, b.y, b.radius, 0, Math.PI * 2);
      ctx.fill();
      ctx.restore();
    }

    // Enemies
    for (const e of entities.enemies) {
      ctx.fillStyle = 'rgba(0, 0, 0, 0.45)';
      ctx.beginPath();
      ctx.ellipse(e.x, e.y + e.radius * 0.85, e.radius * 0.95, e.radius * 0.45, 0, 0, Math.PI * 2);
      ctx.fill();

      ctx.save();
      ctx.fillStyle = e.color;
      ctx.shadowColor = e.color;
      ctx.shadowBlur = 12;
      ctx.beginPath();
      ctx.arc(e.x, e.y, e.radius, 0, Math.PI * 2);
      ctx.fill();
      ctx.restore();

      if (e.hp < e.maxHp) {
        const bw = e.radius * 2;
        const bh = 4;
        ctx.fillStyle = 'rgba(0,0,0,0.6)';
        ctx.fillRect(e.x - bw / 2, e.y - e.radius - 10, bw, bh);
        ctx.fillStyle = '#ff4d6d';
        ctx.fillRect(e.x - bw / 2, e.y - e.radius - 10, bw * (e.hp / e.maxHp), bh);
      }

      if (state.debugCollision) {
        ctx.strokeStyle = '#00ff00';
        ctx.strokeRect(e.x - e.radius, e.y - e.radius, e.radius * 2, e.radius * 2);
      }
    }

    // Player
    ctx.fillStyle = 'rgba(0, 0, 0, 0.5)';
    ctx.beginPath();
    ctx.ellipse(player.x, player.y + player.radius * 0.9, player.radius, player.radius * 0.48, 0, 0, Math.PI * 2);
    ctx.fill();

    ctx.save();
    ctx.fillStyle = '#00f3ff';
    ctx.shadowColor = '#00f3ff';
    ctx.shadowBlur = 16;
    ctx.beginPath();
    ctx.arc(player.x, player.y, player.radius, 0, Math.PI * 2);
    ctx.fill();

    const aimAngle = Game.getAimAngle();
    ctx.strokeStyle = '#ffffff';
    ctx.lineWidth = 4;
    ctx.beginPath();
    ctx.moveTo(player.x, player.y);
    ctx.lineTo(
      player.x + Math.cos(aimAngle) * (player.radius + 8),
      player.y + Math.sin(aimAngle) * (player.radius + 8)
    );
    ctx.stroke();
    ctx.restore();

    if (state.debugCollision) {
      ctx.strokeStyle = '#ffff00';
      ctx.beginPath();
      ctx.arc(player.x, player.y, player.radius, 0, Math.PI * 2);
      ctx.stroke();
    }

    // Particles
    for (const p of entities.particles) {
      ctx.globalAlpha = Math.max(0, p.life / p.maxLife);
      ctx.fillStyle = p.color;
      ctx.beginPath();
      ctx.arc(p.x, p.y, p.size, 0, Math.PI * 2);
      ctx.fill();
    }
    ctx.globalAlpha = 1;

    // Floating Texts
    ctx.font = 'bold 13px sans-serif';
    ctx.textAlign = 'center';
    for (const ft of entities.floatingTexts) {
      ctx.fillStyle = ft.color;
      ctx.fillText(ft.text, ft.x, ft.y);
    }

    // Stage Banner
    if (state.bannerTimer > 0) {
      ctx.save();
      ctx.globalAlpha = Math.min(1, state.bannerTimer / 30);
      ctx.font = 'bold 26px sans-serif';
      ctx.fillStyle = '#00f3ff';
      ctx.shadowColor = '#00f3ff';
      ctx.shadowBlur = 15;
      ctx.textAlign = 'center';
      ctx.fillText(state.bannerText, width / 2, 145);
      ctx.restore();
    }

    ctx.restore();
  };
})(window.Game);
