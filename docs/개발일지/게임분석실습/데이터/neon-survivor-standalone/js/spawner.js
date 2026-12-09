window.Game = window.Game || {};

(function (Game) {
  const state = Game.state;
  const entities = Game.entities;

  Game.getStageSpawnConfig = function (stage) {
    const spawnInterval = Math.max(14, Math.floor(68 - (stage - 1) * 5.5));
    const batchCount = 1 + Math.floor((stage - 1) / 2);
    const maxActiveEnemies = 25 + stage * 12;
    return { spawnInterval, batchCount, maxActiveEnemies };
  };

  Game.spawnEnemySingle = function (width, height) {
    const margin = 40;
    const side = Math.floor(Math.random() * 4);
    let x, y;
    if (side === 0) { x = Math.random() * width; y = -margin; }
    else if (side === 1) { x = width + margin; y = Math.random() * height; }
    else if (side === 2) { x = Math.random() * width; y = height + margin; }
    else { x = -margin; y = Math.random() * height; }

    const stageScale = 1 + (state.stage - 1) * 0.22;
    const roll = Math.random();

    if (state.stage >= 3 && roll < 0.22) {
      entities.enemies.push({
        x, y,
        radius: 22,
        speed: (1.2 + Math.random() * 0.4) * (1 + (state.stage - 1) * 0.03),
        hp: Math.round(90 * stageScale),
        maxHp: Math.round(90 * stageScale),
        damage: 18 + state.stage * 2,
        gold: 18 + state.stage * 3,
        color: '#ff9f1c'
      });
    } else if (state.stage >= 2 && roll < 0.5) {
      entities.enemies.push({
        x, y,
        radius: 12,
        speed: (2.7 + Math.random() * 0.7) * (1 + (state.stage - 1) * 0.04),
        hp: Math.round(24 * stageScale),
        maxHp: Math.round(24 * stageScale),
        damage: 10 + state.stage,
        gold: 10 + state.stage * 2,
        color: '#b5179e'
      });
    } else {
      entities.enemies.push({
        x, y,
        radius: 15,
        speed: (1.8 + Math.random() * 0.6) * (1 + (state.stage - 1) * 0.04),
        hp: Math.round(38 * stageScale),
        maxHp: Math.round(38 * stageScale),
        damage: 12 + state.stage,
        gold: 8 + state.stage * 2,
        color: '#ff2a6d'
      });
    }
  };

  Game.updateSpawning = function (width, height) {
    const cfg = Game.getStageSpawnConfig(state.stage);
    state.spawnTimer++;
    if (state.spawnTimer >= cfg.spawnInterval) {
      state.spawnTimer = 0;
      for (let i = 0; i < cfg.batchCount; i++) {
        if (entities.enemies.length < cfg.maxActiveEnemies) {
          Game.spawnEnemySingle(width, height);
        }
      }
    }
  };

  Game.advanceStage = function () {
    state.stage += 1;
    state.stageKills = 0;
    state.stageTargetKills = Math.round(15 + (state.stage - 1) * 8);
    const clearBonus = 30 + state.stage * 15;
    state.gold += clearBonus;
    state.bannerTimer = 150;
    state.bannerText = `STAGE ${state.stage} · 적 출현량 증가! (+${clearBonus} CR)`;
    Game.playTone(520, 'sine', 0.25, 0.14);
    Game.addShake(6, 12);
  };
})(window.Game);
