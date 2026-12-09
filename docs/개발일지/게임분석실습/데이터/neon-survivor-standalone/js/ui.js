window.Game = window.Game || {};

(function (Game) {
  const state = Game.state;
  const player = Game.player;

  const stageValEl = document.getElementById('stage-val');
  const goldValEl = document.getElementById('gold-val');
  const killValEl = document.getElementById('kill-val');
  const hpBarFillEl = document.getElementById('hp-bar-fill');
  const hpTextEl = document.getElementById('hp-text');
  const stageProgFillEl = document.getElementById('stage-progress-fill');
  const stageProgTextEl = document.getElementById('stage-progress-text');

  const btnShop = document.getElementById('btn-shop');
  const shopModal = document.getElementById('shop-modal');
  const shopGoldEl = document.getElementById('shop-gold');
  const shopItemsEl = document.getElementById('shop-items');
  const btnCloseShop = document.getElementById('btn-close-shop');

  const overlayModal = document.getElementById('overlay-modal');
  const overlayTitle = document.getElementById('overlay-title');
  const overlayDesc = document.getElementById('overlay-desc');
  const btnOverlayAction = document.getElementById('btn-overlay-action');

  Game.updateHUD = function () {
    stageValEl.textContent = state.stage;
    goldValEl.textContent = state.gold;
    killValEl.textContent = state.totalKills;

    const hpPct = Math.max(0, (player.hp / player.maxHp) * 100);
    hpBarFillEl.style.width = `${hpPct}%`;
    hpTextEl.textContent = `${Math.ceil(player.hp)} / ${player.maxHp}`;

    const progPct = Math.min(100, (state.stageKills / state.stageTargetKills) * 100);
    stageProgFillEl.style.width = `${progPct}%`;
    stageProgTextEl.textContent = `STAGE ${state.stage} · 다음 스테이지까지 ${state.stageKills} / ${state.stageTargetKills}`;
  };

  Game.renderShop = function () {
    shopGoldEl.textContent = state.gold;
    shopItemsEl.innerHTML = '';

    Game.upgrades.forEach((item) => {
      const cost = Game.getUpgradeCost(item);
      const isMax = !item.isConsumable && item.level >= item.maxLevel;
      const canBuy = !isMax && state.gold >= cost;

      const card = document.createElement('div');
      card.className = 'shop-item';
      card.innerHTML = `
        <div>
          <div class="shop-item-header">
            <span class="shop-item-title">${item.name}</span>
            <span class="shop-item-lv">${item.isConsumable ? '소모품' : `Lv.${item.level}/${item.maxLevel}`}</span>
          </div>
          <p class="shop-item-desc" style="margin-top:6px;">${item.desc}</p>
        </div>
        <button class="buy-btn" ${canBuy ? '' : 'disabled'}>
          ${isMax ? 'MAX LEVEL' : `구매 (${cost} CR)`}
        </button>
      `;

      const btn = card.querySelector('button');
      btn.addEventListener('click', () => {
        if (state.gold >= cost && !isMax) {
          state.gold -= cost;
          item.level += 1;
          item.apply();
          Game.playTone(620, 'triangle', 0.14, 0.12);
          Game.updateHUD();
          Game.renderShop();
        }
      });

      shopItemsEl.appendChild(card);
    });
  };

  Game.toggleShop = function (forceState) {
    if (state.gameOver) return;
    state.shopOpen = typeof forceState === 'boolean' ? forceState : !state.shopOpen;
    if (state.shopOpen) {
      state.paused = true;
      overlayModal.classList.add('hidden');
      Game.renderShop();
      shopModal.classList.remove('hidden');
    } else {
      shopModal.classList.add('hidden');
      state.paused = false;
    }
  };

  Game.togglePause = function (forceState) {
    if (state.gameOver || state.shopOpen) return;
    state.paused = typeof forceState === 'boolean' ? forceState : !state.paused;
    if (state.paused) {
      overlayTitle.textContent = 'PAUSED';
      overlayDesc.textContent = '게임이 일시정지되었습니다.';
      btnOverlayAction.textContent = '계속하기';
      overlayModal.classList.remove('hidden');
    } else {
      overlayModal.classList.add('hidden');
    }
  };

  Game.showGameOverModal = function () {
    overlayTitle.textContent = 'SYSTEM OFFLINE';
    overlayDesc.textContent = `도달 스테이지: ${state.stage} · 총 처치 수: ${state.totalKills}`;
    btnOverlayAction.textContent = '다시 시작';
    overlayModal.classList.remove('hidden');
  };

  Game.hideOverlayModal = function () {
    overlayModal.classList.add('hidden');
  };

  Game.initUIListeners = function (onResetGame) {
    btnShop.addEventListener('click', () => Game.toggleShop());
    btnCloseShop.addEventListener('click', () => Game.toggleShop(false));
    btnOverlayAction.addEventListener('click', () => {
      if (state.gameOver) {
        onResetGame();
      } else {
        Game.togglePause(false);
      }
    });
  };
})(window.Game);
