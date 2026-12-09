window.Game = window.Game || {};

(function (Game) {
  const player = Game.player;
  const entities = Game.entities;

  Game.getAimAngle = function () {
    if (Game.mouse.down || entities.enemies.length === 0) {
      return Math.atan2(Game.mouse.y - player.y, Game.mouse.x - player.x);
    }
    let nearest = entities.enemies[0];
    let minDist = Infinity;
    for (const e of entities.enemies) {
      const d = Math.hypot(e.x - player.x, e.y - player.y);
      if (d < minDist) {
        minDist = d;
        nearest = e;
      }
    }
    return Math.atan2(nearest.y - player.y, nearest.x - player.x);
  };

  Game.shoot = function () {
    if (!Game.mouse.down && entities.enemies.length === 0) return;
    const baseAngle = Game.getAimAngle();
    const count = player.multishot;
    const spread = 0.12;

    for (let i = 0; i < count; i++) {
      const offset = (i - (count - 1) / 2) * spread;
      const angle = baseAngle + offset;
      entities.bullets.push({
        x: player.x + Math.cos(angle) * (player.radius + 6),
        y: player.y + Math.sin(angle) * (player.radius + 6),
        vx: Math.cos(angle) * player.bulletSpeed,
        vy: Math.sin(angle) * player.bulletSpeed,
        radius: 4.5,
        damage: player.damage,
        life: 90
      });
    }
    Game.playTone(760, 'square', 0.05, 0.04);
  };

  Game.updateBullets = function (width, height) {
    for (let i = entities.bullets.length - 1; i >= 0; i--) {
      const b = entities.bullets[i];
      b.x += b.vx;
      b.y += b.vy;
      b.life--;
      if (b.life <= 0 || b.x < -50 || b.x > width + 50 || b.y < -50 || b.y > height + 50) {
        entities.bullets.splice(i, 1);
      }
    }
  };
})(window.Game);
