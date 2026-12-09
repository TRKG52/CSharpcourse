window.Game = window.Game || {};

(function (Game) {
  const state = Game.state;
  const player = Game.player;
  const entities = Game.entities;

  const canvas = document.getElementById('gameCanvas');
  const ctx = canvas.getContext('2d');

  let width = (canvas.width = window.innerWidth);
  let height = (canvas.height = window.innerHeight);

  window.addEventListener('resize', () => {
    width = canvas.width = window.innerWidth;
    height = canvas.height = window.innerHeight;
  });

  function triggerGameOver() {
    state.gameOver = true;
    state.paused = true;
    Game.playTone(140, 'sawtooth', 0.4, 0.15);
    Game.showGameOverModal();
  }

  function resetGame() {
    state.paused = false;
    state.shopOpen = false;
    state.gameOver = false;
    state.stage = 1;
    state.stageKills = 0;
    state.stageTargetKills = 15;
    state.totalKills = 0;
    state.gold = 50;
    state.bannerTimer = 120;
    state.bannerText = 'STAGE 1 START';

    player.x = width / 2;
    player.y = height / 2;
    player.speed = 4.2;
    player.hp = 100;
    player.maxHp = 100;
    player.fireRate = 22;
    player.damage = 20;
    player.multishot = 1;
    player.magnetRange = 80;      // 기본 자석 감지 거리 (기존 state/player 정의값에 맞춤)
    player.explosionRadius = 0;   // 초기 폭발 범위는 0 (업그레이드 시 활성화)

    Game.resetUpgrades();
    Game.resetEntities();
    Game.hideOverlayModal();
    Game.updateHUD();
  }

  function updatePlayerMovement() {
    let dx = 0;
    let dy = 0;
    if (Game.keys['KeyW'] || Game.keys['ArrowUp']) dy -= 1;
    if (Game.keys['KeyS'] || Game.keys['ArrowDown']) dy += 1;
    if (Game.keys['KeyA'] || Game.keys['ArrowLeft']) dx -= 1;
    if (Game.keys['KeyD'] || Game.keys['ArrowRight']) dx += 1;

    if (dx !== 0 || dy !== 0) {
      const len = Math.hypot(dx, dy);
      player.x += (dx / len) * player.speed;
      player.y += (dy / len) * player.speed;
    }

    player.x = Math.max(player.radius + 10, Math.min(width - player.radius - 10, player.x));
    player.y = Math.max(player.radius + 75, Math.min(height - player.radius - 35, player.y));
  }

  function updateEnemiesAndCollisions() {
    for (let i = entities.enemies.length - 1; i >= 0; i--) {
      const e = entities.enemies[i];
      const angle = Math.atan2(player.y - e.y, player.x - e.x);
      e.x += Math.cos(angle) * e.speed;
      e.y += Math.sin(angle) * e.speed;

      let killed = false;
      for (let j = entities.bullets.length - 1; j >= 0; j--) {
        const b = entities.bullets[j];
        const dist = Math.hypot(e.x - b.x, e.y - b.y);
        if (dist < e.radius + b.radius) {
          e.hp -= b.damage;
          // 범위 공격(스플래시) 적용
if (player.explosionRadius > 0) {
  Game.spawnParticles(b.x, b.y, '#ff9e00', 8); // 폭발 이펙트
  const splashDamage = Math.ceil(b.damage * 0.5);

  for (let k = entities.enemies.length - 1; k >= 0; k--) {
    if (k === i) continue; // 직격당한 적은 제외
    const other = entities.enemies[k];
    const splashDist = Math.hypot(other.x - b.x, other.y - b.y);

    if (splashDist <= player.explosionRadius + other.radius) {
      other.hp -= splashDamage;
      Game.addFloatingText(other.x, other.y - 10, `-${splashDamage}`, '#ff9e00');
    }
  }
}

          entities.bullets.splice(j, 1);
          Game.spawnParticles(b.x, b.y, e.color, 4);
          Game.addFloatingText(e.x, e.y - 10, `-${b.damage}`, '#00f3ff');

          if (e.hp <= 0) {
            killed = true;
            break;
          }
        }
      }

      if (killed) {
        Game.spawnParticles(e.x, e.y, e.color, 14);
        Game.addShake(3, 5);
        Game.playTone(220, 'sawtooth', 0.09, 0.06);

        entities.gems.push({
          x: e.x,
          y: e.y,
          value: e.gold,
          radius: 6
        });

        entities.enemies.splice(i, 1);
        state.totalKills += 1;
        state.stageKills += 1;

        if (state.stageKills >= state.stageTargetKills) {
          Game.advanceStage();
        }
        continue;
      }

      const pDist = Math.hypot(e.x - player.x, e.y - player.y);
      if (pDist < e.radius + player.radius) {
        player.hp -= e.damage * 0.06;
        Game.addShake(4, 4);
        if (player.hp <= 0) {
          player.hp = 0;
          Game.updateHUD();
          triggerGameOver();
          return;
        }
      }
    }
  }

  function updateGems() {
    for (let i = entities.gems.length - 1; i >= 0; i--) {
      const g = entities.gems[i];
      const dist = Math.hypot(player.x - g.x, player.y - g.y);
      if (dist < player.magnetRange) {
        const angle = Math.atan2(player.y - g.y, player.x - g.x);
        g.x += Math.cos(angle) * 6.5;
        g.y += Math.sin(angle) * 6.5;
      }
      if (dist < player.radius + g.radius + 4) {
        state.gold += g.value;
        Game.addFloatingText(player.x, player.y - 20, `+${g.value} CR`, '#ffd166');
        Game.playTone(880, 'sine', 0.06, 0.05);
        entities.gems.splice(i, 1);
      }
    }
  }

  function update() {
    if (state.paused) return;

    Game.updateEffects();
    updatePlayerMovement();

    if (player.fireCooldown > 0) player.fireCooldown--;
    if (player.fireCooldown <= 0) {
      Game.shoot();
      player.fireCooldown = player.fireRate;
    }

    Game.updateSpawning(width, height);
    Game.updateBullets(width, height);
    updateEnemiesAndCollisions();
    if (state.gameOver) return;
    updateGems();
    Game.updateHUD();
  }

  function loop() {
    update();
    Game.renderScene(ctx, width, height);
    requestAnimationFrame(loop);
  }

  // Initialize
  Game.initInput({
    onToggleShop: Game.toggleShop,
    onTogglePause: Game.togglePause,
    onToggleDebug: () => { state.debugCollision = !state.debugCollision; },
    isGameOver: () => state.gameOver,
    isShopOpen: () => state.shopOpen
  });

  Game.initUIListeners(resetGame);
  Game.updateHUD();
  loop();
})(window.Game);
